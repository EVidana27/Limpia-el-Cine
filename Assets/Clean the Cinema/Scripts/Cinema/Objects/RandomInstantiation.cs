using System.Collections.Generic;
using UnityEngine;

public class RandomInstantiation : MonoBehaviour
{
    [Header("Surfaces")]
    [Tooltip("Optional original floor. Existing scenes can keep this reference.")]
    [SerializeField] private Collider floorCollider;
    [Tooltip("Colliders that can support items: floors, stair treads or platforms.")]
    [SerializeField] private Collider[] spawnSurfaces;
    [Tooltip("Restrict litter to the playable room, excluding backstage and exterior areas.")]
    [SerializeField] private bool restrictSpawnArea;
    [Tooltip("Allowed region in the floor collider's local space.")]
    [SerializeField] private Bounds localSpawnArea = new Bounds(Vector3.zero, Vector3.one);

    [Header("Prefabs")]
    [Min(0)] [SerializeField] private int totalItemAmount;
    [SerializeField] private GameObject[] cleaningPrefabs;
    public int TotalItemAmount => hasGenerated ? availableItemAmount : totalItemAmount;

    [Header("Placement")]
    [Tooltip("Position attempts on EACH surface before trying another surface. Different prefab sizes are tried too.")]
    [Min(1)] [SerializeField] private int maxAttemptsPerItem = 100;
    [Min(0.001f)] [SerializeField] private float surfaceOffset = 0.02f;
    [Min(0f)] [SerializeField] private float itemSpacing = 0.05f;
    [Tooltip("Minimum free space above a surface. Higher spawn surfaces also block placement beneath them.")]
    [Min(0f)] [SerializeField] private float overheadClearance = 2f;
    [Range(0f, 60f)] [SerializeField] private float maxSurfaceAngle = 45f;
    [Tooltip("Maximum difference in support height across the bottom of an item.")]
    [Min(0.001f)] [SerializeField] private float supportTolerance = 0.03f;

    private readonly List<Collider> surfaces = new List<Collider>();
    private readonly Dictionary<Collider, int> surfaceItemCounts = new Dictionary<Collider, int>();
    private int availableItemAmount;
    private bool hasGenerated;
    private int roundItemAmount;
    public bool HasGenerated => hasGenerated;

    private sealed class SpawnPrefab
    {
        public GameObject prefab;
        public Bounds bounds;
    }

    private void Start()
    {
        if (!hasGenerated)
            GenerateRound();
    }

    public int GenerateRound()
    {
        // Preserve the first round's requested total, including authored litter.
        int existingItems = FindObjectsByType<PickupItem>(FindObjectsSortMode.None).Length;
        if (!hasGenerated)
            roundItemAmount = Mathf.Max(0, totalItemAmount) + existingItems;

        availableItemAmount = existingItems;
        int itemsToSpawn = Mathf.Max(0, roundItemAmount - existingItems);
        hasGenerated = true;
        surfaces.Clear();
        surfaceItemCounts.Clear();
        Physics.SyncTransforms();
        AddSurface(floorCollider);
        if (spawnSurfaces != null)
        {
            foreach (Collider surface in spawnSurfaces)
                AddSurface(surface);
        }

        if (itemsToSpawn <= 0)
            return availableItemAmount;

        if (surfaces.Count == 0)
        {
            Debug.LogWarning("RandomInstantiation needs an active surface collider.", this);
            return availableItemAmount;
        }

        List<SpawnPrefab> prefabs = MeasurePrefabs();
        if (prefabs.Count == 0)
        {
            Debug.LogWarning("RandomInstantiation needs an active cleaning prefab with a collider or renderer.", this);
            return availableItemAmount;
        }

        int spawned = 0;
        var orderedSurfaces = new List<Collider>(surfaces);
        for (int i = 0; i < itemsToSpawn; i++)
        {
            OrderSurfaces(orderedSurfaces);
            bool placed = false;
            foreach (Collider surface in orderedSurfaces)
            {
                // Keep trying this surface before falling back to an easier one.
                if (!TryFindPlacement(surface, prefabs, out SpawnPrefab selected,
                    out Vector3 position, out Quaternion alignment))
                    continue;

                if (selected.prefab.name == "Tapa")
                    position += Vector3.up * 0.33f;
                else if (selected.prefab.name == "Caramelo")
                    position += Vector3.up * 2f;
                else if (selected.prefab.name.StartsWith("Palomita", System.StringComparison.Ordinal))
                    position += Vector3.up;

                Instantiate(selected.prefab, position, alignment * selected.prefab.transform.rotation);
                Physics.SyncTransforms();
                surfaceItemCounts[surface]++;
                spawned++;
                availableItemAmount++;
                placed = true;
                break;
            }

            // All surfaces and all prefab sizes have exhausted their placement attempts.
            if (!placed)
                break;
        }

        if (spawned < itemsToSpawn)
        {
            Debug.LogWarning($"RandomInstantiation placed {spawned} of {itemsToSpawn} items. " +
                "There was not enough unobstructed, supported space for the remaining items.", this);
        }
        return availableItemAmount;
    }

    private List<SpawnPrefab> MeasurePrefabs()
    {
        var prefabs = new List<SpawnPrefab>();
        if (cleaningPrefabs == null)
            return prefabs;

        foreach (GameObject prefab in cleaningPrefabs)
        {
            if (prefab == null || !prefab.activeSelf)
                continue;

            GameObject measurement = Instantiate(prefab, Vector3.zero, prefab.transform.rotation);
            Physics.SyncTransforms();
            if (TryGetItemBounds(measurement, out Bounds bounds))
                prefabs.Add(new SpawnPrefab { prefab = prefab, bounds = bounds });

            // Only accepted placements remain active in the scene.
            measurement.SetActive(false);
            Destroy(measurement);
        }

        Physics.SyncTransforms();
        return prefabs;
    }

    private void AddSurface(Collider surface)
    {
        if (surface == null || !surface.enabled || !surface.gameObject.activeInHierarchy ||
            surface.isTrigger || surfaces.Contains(surface))
            return;

        float area = surface.bounds.size.x * surface.bounds.size.z;
        if (area <= Mathf.Epsilon)
            return;

        surfaces.Add(surface);
        surfaceItemCounts.Add(surface, 0);
    }

    private void OrderSurfaces(List<Collider> orderedSurfaces)
    {
        // Randomize ties, then favor surfaces with fewer items instead of larger floors.
        for (int i = orderedSurfaces.Count - 1; i > 0; i--)
        {
            int other = Random.Range(0, i + 1);
            Collider swap = orderedSurfaces[i];
            orderedSurfaces[i] = orderedSurfaces[other];
            orderedSurfaces[other] = swap;
        }

        orderedSurfaces.Sort((left, right) => surfaceItemCounts[left].CompareTo(surfaceItemCounts[right]));
    }

    private bool TryFindPlacement(Collider surface, List<SpawnPrefab> prefabs, out SpawnPrefab selected,
        out Vector3 position, out Quaternion alignment)
    {
        selected = null;
        position = Vector3.zero;
        alignment = Quaternion.identity;
        float minUpDot = Mathf.Cos(maxSurfaceAngle * Mathf.Deg2Rad);
        float offset = Mathf.Max(0.001f, surfaceOffset);
        Bounds area = surface.bounds;
        int firstPrefab = Random.Range(0, prefabs.Count);
        int attempts = Mathf.Max(maxAttemptsPerItem, prefabs.Count);

        for (int attempt = 0; attempt < attempts; attempt++)
        {
            // A large napkin failing to fit must not prevent smaller litter using this step.
            SpawnPrefab candidate = prefabs[(firstPrefab + attempt) % prefabs.Count];
            Bounds itemBounds = candidate.bounds;
            Vector3 origin = new Vector3(Random.Range(area.min.x, area.max.x),
                area.max.y + 0.1f, Random.Range(area.min.z, area.max.z));

            if (!surface.Raycast(new Ray(origin, Vector3.down), out RaycastHit hit, area.size.y + 0.2f) ||
                Vector3.Dot(hit.normal, Vector3.up) < minUpDot)
                continue;

            Quaternion surfaceRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            Vector3 bottom = hit.point + hit.normal * offset;
            Vector3 halfSize = itemBounds.extents;
            halfSize.x = Mathf.Max(0.001f, halfSize.x) + Mathf.Max(0f, itemSpacing);
            halfSize.z = Mathf.Max(0.001f, halfSize.z) + Mathf.Max(0f, itemSpacing);
            halfSize.y = Mathf.Max(itemBounds.size.y, overheadClearance, 0.002f) * 0.5f;
            Vector3 clearanceCenter = bottom + hit.normal * halfSize.y;

            if (Physics.CheckBox(clearanceCenter, halfSize, surfaceRotation,
                Physics.AllLayers, QueryTriggerInteraction.Ignore))
                continue;

            // Litter uses trigger colliders, which the solid-obstacle query ignores.
            if (HasPickupOverlap(clearanceCenter, halfSize, surfaceRotation))
                continue;

            if (HasSurfaceAbove(surface, bottom, surfaceRotation, itemBounds.extents))
                continue;

            if (!HasSupport(hit.point, surfaceRotation, itemBounds.extents))
                continue;

            Vector3 center = bottom + hit.normal * itemBounds.extents.y;
            if (!IsInsideSpawnArea(center, itemBounds.extents, surfaceRotation))
                continue;

            position = center - surfaceRotation * itemBounds.center;
            alignment = surfaceRotation;
            selected = candidate;
            return true;
        }

        return false;
    }

    private bool IsInsideSpawnArea(Vector3 center, Vector3 extents, Quaternion rotation)
    {
        if (!restrictSpawnArea)
            return true;
        if (floorCollider == null)
            return false;

        // Keep the entire object inside the room, not just its pivot.
        for (int x = -1; x <= 1; x += 2)
        for (int y = -1; y <= 1; y += 2)
        for (int z = -1; z <= 1; z += 2)
        {
            Vector3 corner = center + rotation * Vector3.Scale(extents, new Vector3(x, y, z));
            if (!localSpawnArea.Contains(floorCollider.transform.InverseTransformPoint(corner)))
                return false;
        }
        return true;
    }

    private static bool HasPickupOverlap(Vector3 center, Vector3 halfSize, Quaternion rotation)
    {
        foreach (Collider overlap in Physics.OverlapBox(center, halfSize, rotation,
            Physics.AllLayers, QueryTriggerInteraction.Collide))
        {
            if (overlap.GetComponentInParent<PickupItem>() != null)
                return true;
        }
        return false;
    }

    private bool HasSurfaceAbove(Collider supportingSurface, Vector3 bottom, Quaternion rotation, Vector3 extents)
    {
        // Check the entire vertical column against other spawn surfaces, even when they are
        // farther away than overheadClearance. Do not populate the floor hidden under the stands.
        Vector3 right = rotation * new Vector3(extents.x + Mathf.Max(0f, itemSpacing), 0f, 0f);
        Vector3 forward = rotation * new Vector3(0f, 0f, extents.z + Mathf.Max(0f, itemSpacing));
        float minX = bottom.x - Mathf.Abs(right.x) - Mathf.Abs(forward.x);
        float maxX = bottom.x + Mathf.Abs(right.x) + Mathf.Abs(forward.x);
        float minZ = bottom.z - Mathf.Abs(right.z) - Mathf.Abs(forward.z);
        float maxZ = bottom.z + Mathf.Abs(right.z) + Mathf.Abs(forward.z);
        float highestBottom = bottom.y + Mathf.Abs(right.y) + Mathf.Abs(forward.y);

        foreach (Collider other in surfaces)
        {
            if (other == supportingSurface)
                continue;

            Bounds otherBounds = other.bounds;
            if (otherBounds.max.y <= highestBottom ||
                otherBounds.max.x <= minX || otherBounds.min.x >= maxX ||
                otherBounds.max.z <= minZ || otherBounds.min.z >= maxZ)
                continue;

            // Bounds are only a broad phase; use the collider shape for the final decision.
            float height = otherBounds.max.y - highestBottom + 0.01f;
            Vector3 center = new Vector3((minX + maxX) * 0.5f,
                highestBottom + height * 0.5f, (minZ + maxZ) * 0.5f);
            Vector3 halfSize = new Vector3(Mathf.Max(0.001f, (maxX - minX) * 0.5f),
                height * 0.5f, Mathf.Max(0.001f, (maxZ - minZ) * 0.5f));

            foreach (Collider overlap in Physics.OverlapBox(center, halfSize, Quaternion.identity,
                Physics.AllLayers, QueryTriggerInteraction.Ignore))
            {
                if (overlap == other)
                    return true;
            }
        }

        return false;
    }

    private bool HasSupport(Vector3 point, Quaternion rotation, Vector3 extents)
    {
        Vector3 normal = rotation * Vector3.up;
        float tolerance = Mathf.Max(0.001f, supportTolerance);
        // Check the four bottom corners as well as the center hit, avoiding edges and stair gaps.
        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2)
            {
                Vector3 corner = point + rotation * new Vector3(x * extents.x, 0f, z * extents.z);
                if (!Physics.Raycast(corner + normal * tolerance, -normal, out RaycastHit hit,
                    tolerance * 2f, Physics.AllLayers, QueryTriggerInteraction.Ignore) ||
                    !surfaces.Contains(hit.collider) || Vector3.Dot(hit.normal, normal) < 0.99f)
                    return false;
            }
        }

        return true;
    }

    private static bool TryGetItemBounds(GameObject item, out Bounds bounds)
    {
        bounds = default;
        bool found = false;
        foreach (Collider itemCollider in item.GetComponentsInChildren<Collider>())
        {
            if (!itemCollider.enabled)
                continue;

            Encapsulate(itemCollider.bounds, ref bounds, ref found);
        }

        // Include the visible geometry too, in case the pickup collider is smaller than the mesh.
        foreach (Renderer itemRenderer in item.GetComponentsInChildren<Renderer>())
        {
            if (itemRenderer.enabled)
                Encapsulate(itemRenderer.bounds, ref bounds, ref found);
        }

        return found && bounds.size.sqrMagnitude > Mathf.Epsilon;
    }

    private static void Encapsulate(Bounds next, ref Bounds bounds, ref bool found)
    {
        if (found)
            bounds.Encapsulate(next);
        else
        {
            bounds = next;
            found = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (restrictSpawnArea && floorCollider != null)
        {
            Matrix4x4 previousMatrix = Gizmos.matrix;
            Gizmos.matrix = floorCollider.transform.localToWorldMatrix;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(localSpawnArea.center, localSpawnArea.size);
            Gizmos.matrix = previousMatrix;
        }
        Gizmos.color = Color.cyan;
        if (floorCollider != null)
            Gizmos.DrawWireCube(floorCollider.bounds.center, floorCollider.bounds.size);
        if (spawnSurfaces == null)
            return;
        foreach (Collider surface in spawnSurfaces)
        {
            if (surface != null)
                Gizmos.DrawWireCube(surface.bounds.center, surface.bounds.size);
        }
    }
}
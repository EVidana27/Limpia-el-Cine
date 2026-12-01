using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CinemaRoundEvents : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private CinemaAmbience ambience;
    [SerializeField] private Camera playerCamera;

    [Header("Apparition")]
    [Min(1f)] [SerializeField] private float apparitionDuration = 12f;
    [Min(1)] [SerializeField] private int apparitionPlacementAttempts = 40;
    [SerializeField] private LayerMask apparitionGroundLayers = 1 << 6;
    [SerializeField] private Shader apparitionShader;

    public string CurrentEventName { get; private set; } = "";

    private struct LightState
    {
        public Light light;
        public Color color;
        public float intensity;
    }

    private readonly List<LightState> originalLights = new List<LightState>();
    private bool capturedLights;
    private bool changedLighting;
    private bool changedMusic;
    private int previousEvent = -1;
    private Light eventLight;
    private GameObject apparition;
    private Material bodyMaterial;
    private Material eyeMaterial;
    private Coroutine apparitionRoutine;
    private Vector3 apparitionPosition;
    private float apparitionScale = 1f;

    public void PlayRandomEvent(int roundNumber)
    {
        ClearEvent();
        if (roundNumber < 2)
            return;

        if (ambience == null)
            ambience = FindAnyObjectByType<CinemaAmbience>();
        if (playerCamera == null)
            playerCamera = Camera.main;
        CaptureLights();

        int[] choices = { 0, 1, 2 };
        for (int i = choices.Length - 1; i > 0; i--)
        {
            int other = Random.Range(0, i + 1);
            int swap = choices[i];
            choices[i] = choices[other];
            choices[other] = swap;
        }

        // Try another event if a music clip or a visible, free apparition position is unavailable.
        foreach (int choice in choices)
        {
            if (choice != previousEvent && TryPlayEvent(choice))
            {
                previousEvent = choice;
                return;
            }
        }

        if (previousEvent >= 0 && TryPlayEvent(previousEvent))
            return;

        ApplyLightingEvent();
        previousEvent = 0;
    }

    public void ClearEvent()
    {
        if (apparitionRoutine != null)
        {
            StopCoroutine(apparitionRoutine);
            apparitionRoutine = null;
        }
        RemoveApparition();

        if (eventLight != null)
        {
            eventLight.enabled = false;
            Destroy(eventLight.gameObject);
            eventLight = null;
        }
        if (changedLighting)
        {
            foreach (LightState state in originalLights)
            {
                if (state.light == null)
                    continue;
                state.light.color = state.color;
                state.light.intensity = state.intensity;
            }
            changedLighting = false;
        }
        if (changedMusic && ambience != null)
            ambience.RestoreDefaultMusic();

        changedMusic = false;
        CurrentEventName = "";
    }

    private void CaptureLights()
    {
        if (capturedLights)
            return;

        foreach (Light sceneLight in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (sceneLight.enabled)
            {
                originalLights.Add(new LightState
                {
                    light = sceneLight,
                    color = sceneLight.color,
                    intensity = sceneLight.intensity
                });
            }
        }
        capturedLights = true;
    }

    private bool TryPlayEvent(int choice)
    {
        switch (choice)
        {
            case 0:
                ApplyLightingEvent();
                return true;
            case 1:
                if (ambience == null || !ambience.TryPlayRandomTrack())
                    return false;
                changedMusic = true;
                CurrentEventName = "The music has changed";
                return true;
            case 2:
                return TryCreateApparition();
            default:
                return false;
        }
    }

    private void ApplyLightingEvent()
    {
        Color tint = Color.HSVToRGB(Random.value, 0.75f, 1f);
        foreach (LightState state in originalLights)
        {
            if (state.light == null)
                continue;
            state.light.color = tint;
            state.light.intensity = state.intensity * 0.6f;
        }

        // Realtime fill remains visible with the cinema's existing baked lighting.
        GameObject lightObject = new GameObject("Round Event Light");
        eventLight = lightObject.AddComponent<Light>();
        eventLight.type = LightType.Directional;
        eventLight.color = tint;
        eventLight.intensity = 0.9f;
        eventLight.shadows = LightShadows.None;
        eventLight.transform.rotation = Quaternion.Euler(40f, Random.Range(0f, 360f), 0f);
        changedLighting = true;
        CurrentEventName = "Strange lights";
    }

    private bool TryCreateApparition()
    {
        if (playerCamera == null)
            return false;

        PlayerBag player = FindAnyObjectByType<PlayerBag>();
        Collider playerCollider = player != null ? player.GetComponent<Collider>() : null;
        apparitionScale = playerCollider != null ? Mathf.Max(1f, playerCollider.bounds.size.y / 2f) : 1f;
        int blockers = Physics.AllLayers;
        if (playerCollider != null)
            blockers &= ~(1 << playerCollider.gameObject.layer);

        if (!TryFindApparitionPosition(blockers, out Vector3 position) || !CreateMaterials())
            return false;

        apparition = new GameObject("Round Apparition");
        apparitionPosition = position;
        apparition.transform.position = position;
        apparition.transform.localScale = Vector3.one * apparitionScale;
        FacePlayer();

        CreatePart("Body", PrimitiveType.Capsule,
            new Vector3(0f, 1.15f, 0f), new Vector3(0.65f, 0.95f, 0.45f), bodyMaterial);
        CreatePart("Head", PrimitiveType.Sphere,
            new Vector3(0f, 2.25f, 0f), new Vector3(0.75f, 0.7f, 0.6f), bodyMaterial);
        CreatePart("Left Arm", PrimitiveType.Capsule,
            new Vector3(-0.55f, 1.15f, 0f), new Vector3(0.16f, 0.7f, 0.18f), bodyMaterial);
        CreatePart("Right Arm", PrimitiveType.Capsule,
            new Vector3(0.55f, 1.15f, 0f), new Vector3(0.16f, 0.7f, 0.18f), bodyMaterial);
        CreatePart("Left Eye", PrimitiveType.Sphere,
            new Vector3(-0.14f, 2.3f, 0.28f), new Vector3(0.1f, 0.08f, 0.08f), eyeMaterial);
        CreatePart("Right Eye", PrimitiveType.Sphere,
            new Vector3(0.14f, 2.3f, 0.28f), new Vector3(0.1f, 0.08f, 0.08f), eyeMaterial);

        CurrentEventName = "A presence in the theater";
        apparitionRoutine = StartCoroutine(RemoveApparitionAfterDelay());
        return true;
    }

    private bool TryFindApparitionPosition(int blockers, out Vector3 position)
    {
        position = default;
        Vector3 forward = Vector3.ProjectOnPlane(playerCamera.transform.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.forward;
        forward.Normalize();
        int groundMask = apparitionGroundLayers.value != 0 ? apparitionGroundLayers.value : Physics.AllLayers;

        for (int attempt = 0; attempt < Mathf.Max(1, apparitionPlacementAttempts); attempt++)
        {
            Vector3 direction = Quaternion.Euler(0f, Random.Range(-40f, 40f), 0f) * forward;
            Vector3 candidate = playerCamera.transform.position + direction * Random.Range(4f, 7f) * apparitionScale;
            Vector3 origin = candidate + Vector3.up * 5f * apparitionScale;
            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                12f * apparitionScale, groundMask, QueryTriggerInteraction.Ignore) ||
                Vector3.Dot(hit.normal, Vector3.up) < 0.9f ||
                Mathf.Abs(hit.point.y - playerCamera.transform.position.y) > 4f * apparitionScale)
                continue;

            Vector3 floor = hit.point + Vector3.up * 0.05f;
            float radius = 0.65f * apparitionScale;
            if (Physics.CheckCapsule(floor + Vector3.up * radius,
                floor + Vector3.up * 2.1f * apparitionScale, radius, blockers, QueryTriggerInteraction.Ignore))
                continue;

            Vector3 head = floor + Vector3.up * 2.3f * apparitionScale;
            Vector3 viewport = playerCamera.WorldToViewportPoint(head);
            if (viewport.z <= 0f || viewport.x < 0.1f || viewport.x > 0.9f ||
                viewport.y < 0.1f || viewport.y > 0.9f ||
                Physics.Linecast(playerCamera.transform.position, head, blockers, QueryTriggerInteraction.Ignore))
                continue;

            position = floor;
            return true;
        }
        return false;
    }

    private bool CreateMaterials()
    {
        if (bodyMaterial != null && eyeMaterial != null)
            return true;

        Shader shader = apparitionShader;
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
            shader = Shader.Find("Unlit/Color");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            return false;

        bodyMaterial = new Material(shader);
        eyeMaterial = new Material(shader);
        SetMaterialColor(bodyMaterial, new Color(0.018f, 0.022f, 0.035f, 1f));
        SetMaterialColor(eyeMaterial, new Color(3f, 0.08f, 0.15f, 1f));
        return true;
    }

    private static void SetMaterialColor(Material material, Color color)
    {
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_EmissionColor"))
        {
            material.SetColor("_EmissionColor", color);
            material.EnableKeyword("_EMISSION");
        }
    }

    private void CreatePart(string partName, PrimitiveType primitive, Vector3 position, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = partName;
        part.transform.SetParent(apparition.transform, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Collider partCollider = part.GetComponent<Collider>();
        if (partCollider != null)
        {
            partCollider.enabled = false;
            Destroy(partCollider);
        }
        Renderer partRenderer = part.GetComponent<Renderer>();
        partRenderer.sharedMaterial = material;
        partRenderer.shadowCastingMode = ShadowCastingMode.Off;
        partRenderer.receiveShadows = false;
    }

    private void Update()
    {
        if (apparition == null)
            return;
        apparition.transform.position = apparitionPosition +
            Vector3.up * Mathf.Sin(Time.time * 1.7f) * 0.07f * apparitionScale;
        FacePlayer();
    }

    private void FacePlayer()
    {
        if (apparition == null || playerCamera == null)
            return;
        Vector3 direction = playerCamera.transform.position - apparition.transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
            apparition.transform.rotation = Quaternion.LookRotation(direction);
    }

    private IEnumerator RemoveApparitionAfterDelay()
    {
        yield return new WaitForSecondsRealtime(Mathf.Max(1f, apparitionDuration));
        RemoveApparition();
        apparitionRoutine = null;
    }

    private void RemoveApparition()
    {
        if (apparition == null)
            return;
        apparition.SetActive(false);
        Destroy(apparition);
        apparition = null;
    }

    private void OnDisable()
    {
        ClearEvent();
    }

    private void OnDestroy()
    {
        if (bodyMaterial != null)
            Destroy(bodyMaterial);
        if (eyeMaterial != null)
            Destroy(eyeMaterial);
    }
}

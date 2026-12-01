using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerBag playerBag;
    [SerializeField] private PlayerAbilities playerAbilities;
    [SerializeField] private LayerMask pickupMask;
    [SerializeField] private int itemValue;

    public int ItemValue => itemValue;
    public bool IsCollected => isCollected;
    private bool isCollected;

    private void Awake()
    {
        playerBag = FindAnyObjectByType<PlayerBag>();
        playerAbilities = FindAnyObjectByType<PlayerAbilities>();
    }

    public void Interact()
    {
        Vector3 pickupPosition = transform.position;
        if (!TryCollect())
            return;
        if (playerAbilities == null || playerAbilities.PickupAmount <= 1 ||
            playerAbilities.CheckRadius <= 0f)
            return;

        int collectedCount = 1;
        Collider[] hits = Physics.OverlapSphere(pickupPosition, playerAbilities.CheckRadius,
            pickupMask, QueryTriggerInteraction.Collide);
        foreach (Collider hit in hits)
        {
            if (collectedCount >= playerAbilities.PickupAmount ||
                playerBag.CurrentBagAmount >= playerBag.BagCapacity)
                break;
            PickupItem item = hit.GetComponentInParent<PickupItem>();
            if (item != null && item.TryCollect())
                collectedCount++;
        }
    }

    public bool TryCollect()
    {
        if (isCollected || !isActiveAndEnabled || playerBag == null ||
            GameManager.instance == null || MoneyManager.instance == null ||
            GameManager.instance.currentState != GameState.Playing ||
            playerBag.CurrentBagAmount >= playerBag.BagCapacity)
            return false;

        // Clic and magnet share this flag, including objects with multiple colliders.
        isCollected = true;
        MoneyManager.instance.AccumulateMoney(itemValue);
        playerBag.PickupItem(1, gameObject);
        return true;
    }
}

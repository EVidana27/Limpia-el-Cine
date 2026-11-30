using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerBag playerBag;
    [SerializeField] private PlayerAbilities playerAbilities;
    [SerializeField] private LayerMask pickupMask;

    [SerializeField] private int itemValue;
    public int ItemValue => itemValue;
    private bool isCollected;

    private float debugTimer; 

    void Awake()
    {
        playerBag = FindAnyObjectByType<PlayerBag>();
        playerAbilities = FindAnyObjectByType<PlayerAbilities>();
    }

    void Update()
    {
        if(debugTimer > 0f)
        {
            debugTimer-= Time.deltaTime;
        }
    }



    public void Interact()
    {
        debugTimer = 1f;
        if(isCollected || playerBag == null) return;

        int collectedCount =0;

        if (TryToCollect(this))
        {
            collectedCount++;
        }
        else
        {
            return;
        }

        if (collectedCount >= playerAbilities.PickupAmount || playerAbilities.CheckRadius <= 0f)
            return;

        Collider[] hits = Physics.OverlapSphere(transform.position, playerAbilities.CheckRadius,pickupMask);

        foreach(Collider hit in hits)
        {
            if(collectedCount >= playerAbilities.PickupAmount) break;
            if(gameObject == hit.gameObject) continue;

            if(hit.TryGetComponent(out PickupItem item))
            {
                if(item == null  || item.isCollected) continue;
                if (TryToCollect(item))
                {
                    collectedCount++;
                } else
                {
                    break;
                }

        
            }
            
        }
        
    }


    private bool TryToCollect(PickupItem item)
    {
        if(item == null || item.isCollected) return false;
        if(playerBag.CurrentBagAmount + 1 > playerBag.BagCapacity) return false;
        item.isCollected = true;
        MoneyManager.instance.AccumulateMoney(item.itemValue);
        playerBag.PickupItem(1, item.gameObject);
        return true;

        
    }


     private void OnDrawGizmos()
    {
        if(debugTimer > 0f)
        {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position,playerAbilities.CheckRadius);
        }
    }





}

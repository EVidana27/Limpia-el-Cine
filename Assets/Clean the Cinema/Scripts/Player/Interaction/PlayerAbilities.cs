using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAbilities : MonoBehaviour
{
    [Header ("Pickup ")]
    [SerializeField] private int pickupAmount;
    public int PickupAmount => pickupAmount;


    [Header ("Pickup Sphere")]
    [SerializeField] private float checkRadius;
    public float CheckRadius=>checkRadius;

    [Header("Deposit")]
    [SerializeField] private int depositAmount;
    [SerializeField] private bool hasDepositAbility;

    [Header("Magnet")]
    [SerializeField] private int magnetAmount;
    [SerializeField] private float magnetRadius;
    [SerializeField] private bool hasMagnetAbility;

    [Header("Player Input")]
    [SerializeField] private PlayerInput playerInput;
    private InputAction abilityOneAction;
    private InputAction abilityTwoAction;

    [SerializeField] private DepositStation station;
    private PlayerBag bag;

    [SerializeField] private float debugTimer; 
    [SerializeField] private LayerMask objectsMask;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        bag = GetComponent<PlayerBag>();
    }

    void Start()
    {
        abilityOneAction = playerInput.actions["Ability_1"];
        abilityTwoAction = playerInput.actions["Ability_2"];
    }

    // Update is called once per frame
    void Update()
    {
        if(debugTimer > 0f)
        {
            debugTimer-= Time.deltaTime;
        }

        if (abilityOneAction.WasPressedThisFrame())
        {
            debugTimer = 1f;
            MagnetAbility();
        }

        if (abilityTwoAction.WasPressedThisFrame())
        {
            DepositAbility();
        }
    }

    private void MagnetAbility()
    {
        if (!hasMagnetAbility) return;

        Collider[] hits = Physics.OverlapSphere(transform.position,magnetRadius,objectsMask);
        int collectedCount =0;
        foreach(Collider hit in hits)
        {
            if (collectedCount >= magnetAmount) break;
            if(gameObject == hit.gameObject) continue;

            if(hit.TryGetComponent(out PickupItem item))
            {
                if (item == null || item.gameObject == null) continue;
                
                if(bag.CurrentBagAmount + 1 > bag.BagCapacity) break;

                MoneyManager.instance.AccumulateMoney(item.ItemValue);
                bag.PickupItem(1, item.gameObject);
                collectedCount++;
                
            }
            Debug.Log("Hit: " + hit.name);
        }
         
    }

    private void OnDrawGizmos()
    {
        if(debugTimer > 0f)
        {
        Gizmos.color = Color.purple;
        Gizmos.DrawWireSphere(transform.position,magnetRadius);
        }
    }


    private void DepositAbility()
    {
        if(!hasDepositAbility) return;
        if(GameManager.instance.PickedItemProgress <=0) return;
        station.DepositAbility(depositAmount);


    }


    public void UpgradeMagnet(int itemAmount, float range)
    {
        magnetAmount+=itemAmount;
        magnetRadius+=range;
    }

    public void UpgradeDeposit(int depositAmount)
    {
        this.depositAmount+=depositAmount;
    }

    public void UpgradePickup(int pickupAmount)
    {
        this.pickupAmount+=pickupAmount;
    }

    public void UpgradePickupRange(float pickupRange)
    {
        checkRadius+=pickupRange;
    }

    public void UnlockMagnet()
    {
        hasMagnetAbility =true;
    }

    public void UnlockDeposit()
    {
        hasDepositAbility = true;
    }
    

   

    
}

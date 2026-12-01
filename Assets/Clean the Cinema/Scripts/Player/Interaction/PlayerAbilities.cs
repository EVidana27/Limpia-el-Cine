using System.Collections.Generic;
using TMPro;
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

    [Header("Cooldowns")]
    [SerializeField] private float magnetCooldown;
    [SerializeField] private float depositCooldown;

    public float reduceMagnetCooldown;
    public float reduceDepositCooldown;

    private float magnetCooldownDuration;
    private float depositCooldownDuration;
    private float magnetCooldownTimer;
    private float depositCooldownTimer;

    [SerializeField] private TMP_Text magnetCooldownText;
    [SerializeField] private TMP_Text depositCooldownText;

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
        UpdateCooldownUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance == null || GameManager.instance.currentState != GameState.Playing)
            return;

        if(debugTimer > 0f)
        {
            debugTimer-= Time.deltaTime;
        }

         if (magnetCooldownTimer > 0f)
        magnetCooldownTimer -= Time.deltaTime;
        else
            magnetCooldownTimer = 0f;

        if (depositCooldownTimer > 0f)
            depositCooldownTimer -= Time.deltaTime;
        else
            depositCooldownTimer = 0f;

        UpdateCooldownUI();

        if (abilityOneAction.WasPressedThisFrame() && magnetCooldownTimer <= 0)
        {
                MagnetAbility();
        }

        if (abilityTwoAction.WasPressedThisFrame() && depositCooldownTimer <= 0f)
        {
                DepositAbility();
        }
    }

   public void SetMagnetCooldown(float newCooldown)
    {
        if (newCooldown > 0f)
            magnetCooldown = newCooldown;
    }

    public void SetDepositCooldown(float newCooldown)
    {
        if (newCooldown > 0f)
            depositCooldown = newCooldown;
    }

  private void UpdateCooldownUI()
    {
        if (magnetCooldownText != null)
            magnetCooldownText.text = Mathf.Max(0f, magnetCooldownTimer).ToString("F0");

        if (depositCooldownText != null)
            depositCooldownText.text = Mathf.Max(0f, depositCooldownTimer).ToString("F0");
    }
    private void MagnetAbility()
    {
        if (!hasMagnetAbility || bag == null || magnetAmount <= 0 || magnetRadius <= 0f)
            return;

        Collider[] hits = Physics.OverlapSphere(transform.position, magnetRadius,
            objectsMask, QueryTriggerInteraction.Collide);
        int collectedCount = 0;
        foreach (Collider hit in hits)
        {
            if (collectedCount >= magnetAmount || bag.CurrentBagAmount >= bag.BagCapacity)
                break;
            PickupItem item = hit.GetComponentInParent<PickupItem>();
            if (item != null && item.TryCollect())
                collectedCount++;
        }

            if (collectedCount > 0)
            {
                debugTimer = 1f;
                magnetCooldownTimer = magnetCooldown;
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
    if (!hasDepositAbility) return;
    if (GameManager.instance == null || GameManager.instance.PickedItemProgress <= 0) return;
    if (station == null || depositAmount <= 0) return;

    int beforeDeposit = GameManager.instance.PickedItemProgress;
    station.DepositAbility(depositAmount);
    int afterDeposit = GameManager.instance.PickedItemProgress;

    
   if (afterDeposit < beforeDeposit)
    {
        depositCooldownTimer = depositCooldown;
    }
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

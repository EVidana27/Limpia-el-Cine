using System;
using TMPro;
using UnityEngine;

public class PlayerBag : MonoBehaviour
{
    [Header ("Bag Settings")]
    [SerializeField] private int bagCapacity;
    public int BagCapacity => bagCapacity;


    [SerializeField] private int currentBagAmount;
    public int CurrentBagAmount => currentBagAmount;


    [SerializeField] private TMP_Text capacityTest;
    [SerializeField] private UpgradeMenu upgradeMenu;

    private AudioSource audioSource;
    [SerializeField] private AudioClip pickupClip;


    void Awake()
    {
        if(audioSource == null) audioSource = GetComponent<AudioSource>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     
        capacityTest.gameObject.SetActive(!upgradeMenu.IsMenuOpen);
        if (capacityTest.gameObject.activeSelf)
        {
            capacityTest.text = currentBagAmount.ToString() + " / " + bagCapacity.ToString();
        }
    }

    public void SetNewBagCapacity(int newCapacity)
    {
        if(newCapacity < 0) return;
        if(newCapacity < bagCapacity) throw new ArgumentOutOfRangeException(nameof(bagCapacity), "New Bag Capacity should be over the old one");

        bagCapacity = newCapacity;
    }

    public void PickupItem(int amount, GameObject item)
    {
        if(currentBagAmount+amount> bagCapacity)
        {
            return;
        }
        GameManager.instance.AddToProgress(amount);
        currentBagAmount+=amount;
        if (audioSource != null && pickupClip != null)
        {
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(pickupClip);
        }
        

        // Stop participating in physics before deferred destruction.
        item.SetActive(false);
        Destroy(item);
    }

    public void DepositObjects(int amount)
    {
        currentBagAmount = Mathf.Max(0, currentBagAmount - Mathf.Max(0, amount));
    }

    public void ResetForNewRound()
    {
        // Capacity upgrades survive; only the contents are cleared.
        currentBagAmount = 0;
    }
}

using UnityEngine;

public class DepositStation : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerBag playerBag;
    [SerializeField] private AudioSource playerSource;
    [SerializeField] private AudioClip depositClip;

    public void Interact()
    {
        int amountToDeposit = GameManager.instance.PickedItemProgress;
        if (amountToDeposit <= 0) return;
        playerBag.DepositObjects(GameManager.instance.PickedItemProgress);
        MoneyManager.instance.AddMoney();
        GameManager.instance.UpdateProgress();
        PlayDepositSound();
        Debug.Log("Deposited");
    }


    public void DepositAbility(int deposit)
    {
        if(deposit<=0 || GameManager.instance == null || playerBag == null || MoneyManager.instance == null) return;

        int availableItems =GameManager.instance.PickedItemProgress;

        if(availableItems <= 0) return;

        int soldAmount = GameManager.instance.ConsumeProgress(deposit);
        if (soldAmount <= 0) return;

        PlayDepositSound();
        playerBag.DepositObjects(soldAmount);
        MoneyManager.instance.AddMoneyByAbility(soldAmount);
        Debug.Log("Deposited Through Ability");
    }

    private void PlayDepositSound()
{
    if (playerSource != null && depositClip != null)
    {
        playerSource.PlayOneShot(depositClip);
    }
}
    
}

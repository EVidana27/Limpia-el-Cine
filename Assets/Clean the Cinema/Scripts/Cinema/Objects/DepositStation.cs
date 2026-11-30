using UnityEngine;

public class DepositStation : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerBag playerBag;

    public void Interact()
    {
        playerBag.DepositObjects(GameManager.instance.PickedItemProgress);
        MoneyManager.instance.AddMoney();
        GameManager.instance.UpdateProgress();
        Debug.Log("Deposited");
    }


    public void DepositAbility(int deposit)
    {
        if(deposit<=0) return;

        int availableItems =GameManager.instance.PickedItemProgress;

        if(availableItems <= 0) return;

        int soldAmount = GameManager.instance.ConsumeProgress(deposit);
        if (soldAmount <= 0) return;

        playerBag.DepositObjects(soldAmount);
        MoneyManager.instance.AddMoneyByAbility(soldAmount);
        Debug.Log("Deposited Through Ability");
    }
    
}

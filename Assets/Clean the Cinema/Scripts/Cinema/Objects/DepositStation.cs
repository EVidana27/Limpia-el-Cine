using UnityEngine;

public class DepositStation : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerBag playerBag;

    public void Interact()
    {
        if (playerBag != null)
            DepositItems(playerBag.CurrentBagAmount);
    }

    public void DepositAbility(int deposit)
    {
        DepositItems(deposit);
    }

    private void DepositItems(int requestedAmount)
    {
        if (requestedAmount <= 0 || playerBag == null ||
            GameManager.instance == null || MoneyManager.instance == null ||
            GameManager.instance.currentState != GameState.Playing)
            return;

        int amount = Mathf.Min(requestedAmount, playerBag.CurrentBagAmount);
        int depositedAmount = GameManager.instance.ConsumeProgress(amount);
        if (depositedAmount <= 0)
            return;

        playerBag.DepositObjects(depositedAmount);
        MoneyManager.instance.AddMoneyByAbility(depositedAmount);
    }
}

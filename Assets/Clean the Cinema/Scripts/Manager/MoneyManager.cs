using System.Collections.Generic;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance;
    [SerializeField] private int currentMoney;
    public int CurrentMoney => currentMoney;
    [SerializeField] private int accumulatedMoney;
    [SerializeField] private SkillManager skillManager;

    // Individual values let partial deposits pay exactly the items removed from the bag.
    private readonly Queue<int> pendingItemValues = new Queue<int>();

    private void Awake()
    {
        instance = this;
        ResetPendingMoney();
    }

    public void AccumulateMoney(int amount)
    {
        int value = Mathf.Max(0, amount);
        pendingItemValues.Enqueue(value);
        accumulatedMoney += value;
    }

    public void AddMoneyByAbility(int amount)
    {
        if (amount <= 0)
            return;

        int earnedMoney = 0;
        for (int i = 0; i < amount && pendingItemValues.Count > 0; i++)
            earnedMoney += pendingItemValues.Dequeue();

        accumulatedMoney = Mathf.Max(0, accumulatedMoney - earnedMoney);
        currentMoney += earnedMoney;
        skillManager?.NotifyMoneyChanged();
    }

    public void AddMoney()
    {
        AddMoneyByAbility(pendingItemValues.Count);
    }

    public void ResetPendingMoney()
    {
        // Already earned money survives the transition to the next round.
        pendingItemValues.Clear();
        accumulatedMoney = 0;
    }

    public void SpendMoney(int amount)
    {
        if (amount <= 0 || currentMoney - amount < 0)
            return;
        currentMoney -= amount;
        skillManager?.NotifyMoneyChanged();
    }
}

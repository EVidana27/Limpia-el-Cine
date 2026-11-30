using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance;
    [SerializeField] private int currentMoney;
    public int CurrentMoney => currentMoney;
    [SerializeField] private int accumulatedMoney;

    [SerializeField] private SkillManager skillManager;


    private void Awake()
    {
        instance = this;
    }


    public void AccumulateMoney(int amount)
    {
        accumulatedMoney += amount;
    }

    public void AddMoneyByAbility(int amount)
    {
        if(amount <=0) return;
        currentMoney += amount;
        skillManager?.NotifyMoneyChanged();
    }

    public void AddMoney()
    {
        currentMoney += accumulatedMoney; 
        accumulatedMoney = 0;
          skillManager?.NotifyMoneyChanged();
    }

    public void SpendMoney(int amount)
    {
        if(amount <=0 || currentMoney - amount < 0) return;
        currentMoney-=amount;
          skillManager?.NotifyMoneyChanged();

        
    }
}

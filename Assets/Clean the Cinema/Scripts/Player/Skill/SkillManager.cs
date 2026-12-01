using UnityEngine;
using System;
using System.Collections.Generic;

public class SkillManager : MonoBehaviour
{
    [SerializeField] private PlayerBag bag;
    [SerializeField] private PlayerAbilities abilities;
    [SerializeField] private List<SkillTree> allSkills = new();
    private HashSet<SkillTree> unlockedSkills = new();
    public event Action OnSkillChanged;
    public event Action OnSkillTreeCompleted;
    private bool hasTriggeredCompletion;
    
    
    private void Awake()
{
    if (bag == null)
        bag = FindAnyObjectByType<PlayerBag>();

    if (abilities == null)
        abilities = FindAnyObjectByType<PlayerAbilities>();
}

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool isTreeCompleted()
    {
        if(allSkills == null || allSkills.Count ==0) return false;

        foreach(var skill in allSkills)
        {
            if(skill==null) continue;
            if(!unlockedSkills.Contains(skill)) return false;
        }
        return true;
    }

    public bool isUnlocked(SkillTree skill)
    {
        return skill != null && unlockedSkills.Contains(skill);
    }

    public bool HasMetPrerequisites(SkillTree skill)
    {
        if(skill == null || skill.prerequisites == null) return true;

        foreach(var requisite in skill.prerequisites)
        {
            if(requisite == null) continue;
            if(!unlockedSkills.Contains(requisite)) return false;
        }
        return true;
    }

    public bool CanUnlock(SkillTree skill)
    {
        if(skill == null || MoneyManager.instance == null) return false;
        if(isUnlocked(skill)) return false;
        if(!HasMetPrerequisites(skill)) return false;
        return MoneyManager.instance.CurrentMoney >= skill.moneyCost;
        
    }

     public bool TryToUnlockAbility(SkillTree skill)
    {
      if(!CanUnlock(skill)) return false;
        MoneyManager.instance.SpendMoney(skill.moneyCost);
        unlockedSkills.Add(skill);


        ApplyUpgrades(skill);
        OnSkillChanged?.Invoke();

        if(!hasTriggeredCompletion && isTreeCompleted())
        {
            hasTriggeredCompletion = true;
            OnSkillTreeCompleted?.Invoke();
        }
        return true;
        
    }

    public void NotifyMoneyChanged()
    {
        OnSkillChanged?.Invoke();
    }

    private void ApplyUpgrades(SkillTree skill)
    {
        switch(skill.type)
        {
            case SkillType.BagCapacity:
            bag.SetNewBagCapacity(skill.addBagCapacity);
            break;

            case SkillType.Pickup:
            abilities.UpgradePickup(skill.addPickupAmount);
            break;

            case SkillType.Range:
            abilities.UpgradePickupRange(skill.addPickupRange);
            break;

            case SkillType.Magnet:
                if (skill.unlocksMagnetAbility)
                {
                    abilities.UnlockMagnet();
                }
            abilities.UpgradeMagnet(skill.addMagnetAmount,skill.addMagnetRange); 
            abilities.SetMagnetCooldown(skill.cooldownTime);
            break;

            case SkillType.Deposit:
            if (skill.unlocksDepositAbility)
                {
                    abilities.UnlockDeposit();
                }
            abilities.UpgradeDeposit(skill.addDepositAmount);
            abilities.SetDepositCooldown(skill.cooldownTime);
            break;
        }
    }
}

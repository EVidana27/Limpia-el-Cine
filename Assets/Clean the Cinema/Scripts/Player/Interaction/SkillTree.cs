using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "Skill Tree / Skill")]
public class SkillTree : ScriptableObject
{
    public string skillName;
    [TextArea] public string skillDescription;

    public int moneyCost;
    public float cooldownTime;
    public SkillType type;
    public List<SkillTree> prerequisites = new();

    [Header("Upgrade Values")]
    public int addBagCapacity;
    public int addPickupAmount;
    public float addPickupRange;
    public int addMagnetAmount;
    public float addMagnetRange;
    public int addDepositAmount;

    [Header("Unlock Flags")]
    public bool unlocksMagnetAbility;
    public bool unlocksDepositAbility;
}

public enum SkillType
{
    BagCapacity,
    Pickup,
    Range,
    Magnet,
    Deposit
}


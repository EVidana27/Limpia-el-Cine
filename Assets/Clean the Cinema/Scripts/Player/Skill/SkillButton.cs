using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillButton : MonoBehaviour
{
    [SerializeField] private SkillTree skillSO;
    [SerializeField] private SkillManager skillManager;
    
    [SerializeField] private Button skillButton;

    

    private void Awake()
    {
        skillButton = GetComponent<Button>();
        skillManager = FindAnyObjectByType<SkillManager>();
    }

    private void OnEnable()
    {
        if(skillButton != null)
        {
        skillButton.onClick.AddListener(OnClickSkill);
        }

        if(skillManager != null)
        {
            skillManager.OnSkillChanged+= RefreshButtonState;
        }
        RefreshButtonState();
    }

    private void OnDisable()
    {
        if(skillButton != null)
        {
        skillButton.onClick.RemoveListener(OnClickSkill);
        }

        if(skillManager != null)
        {
            skillManager.OnSkillChanged-=RefreshButtonState;
        }
    }

    private void OnClickSkill()
    {
        if (skillManager == null || skillSO == null) return;

        skillManager.TryToUnlockAbility(skillSO);
        
        
        
    }

    private void RefreshButtonState()
    {
        if(skillButton == null || skillSO == null || skillManager == null) return;
        bool unlocked = skillManager.isUnlocked(skillSO);
        bool canUnlock = skillManager.CanUnlock(skillSO);

        skillButton.interactable =!unlocked && canUnlock;
    }




}

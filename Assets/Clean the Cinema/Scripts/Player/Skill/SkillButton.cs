using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private SkillTree skillSO;
    [SerializeField] private SkillManager skillManager;
    [SerializeField] private SkillText skillText;
    
    [SerializeField] private Button skillButton;
    [SerializeField] private Image buttonImage;

    [Header ("Button Colors")]
    
    [SerializeField] private Color unlockedColor;
    [SerializeField] private Color availableColor;
    [SerializeField] private Color lockedColor;

    [Header ("Audio")]
    private AudioSource audioSource;
    [SerializeField] private AudioClip unlockClip;

    

    private void Awake()
    {
        skillButton = GetComponent<Button>();
        skillManager = FindAnyObjectByType<SkillManager>();
        buttonImage = GetComponent<Image>();
        skillText = FindAnyObjectByType<SkillText>();
        if(audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(skillText != null && skillSO != null)
        {
            skillText.ShowDescription(skillSO);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(skillText != null && skillSO != null)
        {
            skillText.HidePanel();
        }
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

        if (skillManager.TryToUnlockAbility(skillSO))
        {
            if(audioSource != null && unlockClip != null)
            {
                audioSource.PlayOneShot(unlockClip);
            }
        }
        
        
        
    }

    private void RefreshButtonState()
    {
        if(skillButton == null || skillSO == null || skillManager == null) return;
        bool unlocked = skillManager.isUnlocked(skillSO);
        bool canUnlock = skillManager.CanUnlock(skillSO);

        skillButton.interactable =!unlocked && canUnlock;

        if(buttonImage != null)
        {
            if (unlocked)
            {
                buttonImage.color = unlockedColor;
            } else if (canUnlock)
            {
                buttonImage.color = availableColor;
            } else
            {
                buttonImage.color = lockedColor;
            }
        }
    }




}

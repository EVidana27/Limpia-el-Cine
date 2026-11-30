using TMPro;
using UnityEngine;

public class SkillText : MonoBehaviour
{
    [SerializeField] private GameObject descriptionPanel;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    void Start()
    {
        HidePanel();        
    }

    public void ShowDescription(SkillTree skill)
    {
        if(skill == null || descriptionPanel == null) return;
        if (descriptionText != null) descriptionText.text = skill.skillDescription;
        if(costText != null) costText.text = "$"+ skill.moneyCost;

        descriptionPanel.SetActive(true);
    }


    public void HidePanel()
    {
        if(descriptionPanel != null) descriptionPanel.SetActive(false);
    }
}

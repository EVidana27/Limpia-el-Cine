using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
   public static GameManager instance;

    [SerializeField] private int pickedItemsProgress;
    [SerializeField] private RandomInstantiation instances;
    [SerializeField] private int progressAmount;
    [SerializeField] private TMP_Text progressText;
    public int PickedItemProgress => pickedItemsProgress;


    [Header("Panels")]
    [SerializeField] private GameObject victoryPanel;

    [Header("Game State")]
    [SerializeField] public GameState currentState;

    [SerializeField] private float maxValue;
    [SerializeField] private RectTransform progressBar;

    [Header ("Audio")]
    [SerializeField] private AudioSource playerSource;
    [SerializeField] private AudioClip winClip;

    private bool hasPlayed;

    private void Awake()
    {
        instance = this;
        currentState = GameState.Playing;
        maxValue = 100;
    }

    public void AddToProgress(int addAmount)
    {
        pickedItemsProgress+=addAmount;
    }

    public void ReduceToProgress(int amount)
    {
        pickedItemsProgress-=amount;
        if(pickedItemsProgress < 0)
        {
            pickedItemsProgress =0;
        }
    }

    public void SetValue(int amount)
    {
        if(progressBar == null || maxValue <= 0f) return;
        
            float normalizedProgress = Mathf.Clamp01(amount / maxValue);
            Vector3 barScale = progressBar.localScale;
            barScale.x = normalizedProgress;
            progressBar.localScale = barScale;
        
    }

    public int ConsumeProgress(int consumeAmount)
    {
        int minAmount = Mathf.Min(consumeAmount, pickedItemsProgress);
        pickedItemsProgress-= minAmount;
        progressAmount += minAmount;
        return minAmount;
    }

    public void UpdateProgress()
    {
        progressAmount += pickedItemsProgress;
        SetValue(progressAmount);
        progressText.text = ((float)progressAmount / instances.TotalItemAmount*100).ToString("F0") + "%";
        pickedItemsProgress = 0;
    }

    private void Update()
    {
        Debug.Log(currentState);
        if (progressAmount >= instances.TotalItemAmount)
        {
            currentState = GameState.Victory;
            if (!hasPlayed)
            {
            playerSource.pitch = 1f;    
            playerSource.PlayOneShot(winClip);
            hasPlayed=true;
            }
            victoryPanel.SetActive(true);
        }

        if(currentState == GameState.Playing)
        {
            Cursor.lockState = CursorLockMode.Locked;
             Cursor.visible= false;
        } else if(currentState == GameState.Waiting || currentState == GameState.Victory || currentState == GameState.Defeat)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }


    public void ChangeGameState(GameState newState)
    {
        currentState = newState;
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("Main Menu Scene");
    }

}


public enum GameState
{
    Playing,
    Defeat,
    Victory,
    Waiting
}
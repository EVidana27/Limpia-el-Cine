using System.Collections;
using TMPro;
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
    public int RoundNumber { get; private set; } = 1;

    [Header("Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject roundCompletePanel;

    [Header("Rounds")]
    [Min(0.1f)] [SerializeField] private float victoryDisplaySeconds = 3f;
    [SerializeField] private CinemaRoundEvents roundEvents;
    [SerializeField] private TMP_Text roundText;

    [Header("Game State")]
    public GameState currentState;
    [SerializeField] private float maxValue;
    [SerializeField] private RectTransform progressBar;

    [Header("Audio")]
    [SerializeField] private AudioSource playerSource;
    [SerializeField] private AudioClip winClip;

    private bool changingRound;
    private PlayerBag playerBag;
    private UpgradeMenu upgradeMenu;
    private TMP_Text victoryText;
    private SkillManager skillManager;
    private bool hasWon;

    private void Awake()
    {
        instance = this;
        currentState = GameState.Playing;
        pickedItemsProgress = 0;
        progressAmount = 0;

        if(roundCompletePanel != null)
        {
            roundCompletePanel.SetActive(false);
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
            victoryText = victoryPanel.GetComponentInChildren<TMP_Text>(true);
        }

        if (roundEvents == null)
            roundEvents = GetComponent<CinemaRoundEvents>();
        if (roundEvents == null)
            roundEvents = gameObject.AddComponent<CinemaRoundEvents>();
    }

    private void Start()
    {
        playerBag = FindAnyObjectByType<PlayerBag>();
        upgradeMenu = FindAnyObjectByType<UpgradeMenu>();
        skillManager = FindAnyObjectByType<SkillManager>();
        CreateRoundLabel();
        RefreshProgress();
        UpdateCursorState();
    }

    public void AddToProgress(int addAmount)
    {
        if (currentState == GameState.Playing)
            pickedItemsProgress += Mathf.Max(0, addAmount);
    }

    public void ReduceToProgress(int amount)
    {
        pickedItemsProgress = Mathf.Max(0, pickedItemsProgress - Mathf.Max(0, amount));
    }

    public void SetValue(int amount)
    {
        maxValue = instances != null ? instances.TotalItemAmount : 0;
        if (progressBar == null)
            return;

        Vector3 scale = progressBar.localScale;
        scale.x = maxValue > 0f ? Mathf.Clamp01(amount / maxValue) : 0f;
        progressBar.localScale = scale;
    }

    public int ConsumeProgress(int consumeAmount)
    {
        if (currentState != GameState.Playing)
            return 0;

        int consumed = Mathf.Min(Mathf.Max(0, consumeAmount), pickedItemsProgress);
        pickedItemsProgress -= consumed;
        progressAmount += consumed;
        RefreshProgress();
        return consumed;
    }

    public void UpdateProgress()
    {
        ConsumeProgress(pickedItemsProgress);
    }

    private void RefreshProgress()
    {
        SetValue(progressAmount);
        int total = instances != null ? instances.TotalItemAmount : 0;
        float percentage = total > 0 ? Mathf.Clamp01((float)progressAmount / total) * 100f : 0f;

        if (progressText != null)
            progressText.text = percentage.ToString("F0") + "%";
        if (roundText != null)
        {
            string eventName = roundEvents != null ? roundEvents.CurrentEventName : "";
            roundText.text = $"Round {RoundNumber}  |  {percentage:F0}%";
            if (!string.IsNullOrEmpty(eventName))
                roundText.text += $"\n<size=75%>{eventName}</size>";
            roundText.gameObject.SetActive(currentState == GameState.Playing);
        }
    }

    private void Update()
    {
        UpdateCursorState();
        if (hasWon || changingRound || instances == null || !instances.HasGenerated ||
            instances.TotalItemAmount <= 0 || currentState == GameState.Defeat)
            return;

        if (progressAmount >= instances.TotalItemAmount)
        {
            if(skillManager != null && skillManager.isTreeCompleted())
            {
                TriggerFinalVictory();
            } else
            {
            StartCoroutine(StartNextRound());
                
            }
            
        }
    }

    private void TriggerFinalVictory()
    {
        hasWon = true;
        changingRound = true;
        currentState = GameState.Victory;
        UpdateCursorState();

        if(playerSource != null && winClip != null)
        {
            playerSource.pitch = 1f;
            playerSource.PlayOneShot(winClip);
        }
        if (upgradeMenu != null)
            upgradeMenu.CloseMenu();

        if (roundCompletePanel != null)
            roundCompletePanel.SetActive(false);

        RefreshProgress();

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            victoryPanel.transform.SetAsLastSibling();
        }
    }

    private IEnumerator StartNextRound()
    {
        changingRound = true;
        currentState = GameState.Victory;
        UpdateCursorState();
        if (playerSource != null && winClip != null)
        {
            playerSource.pitch = 1f;
            playerSource.PlayOneShot(winClip);
        }

        if (upgradeMenu != null)
            upgradeMenu.CloseMenu();
        RefreshProgress();

        if (roundCompletePanel != null)
        {
            roundCompletePanel.SetActive(true);
            roundCompletePanel.transform.SetAsLastSibling();
        }
        yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, victoryDisplaySeconds));

        roundEvents.ClearEvent();
        if (playerBag != null)
            playerBag.ResetForNewRound();
        if (MoneyManager.instance != null)
            MoneyManager.instance.ResetPendingMoney();

        pickedItemsProgress = 0;
        progressAmount = 0;
        instances.GenerateRound();
        RoundNumber++;
        roundEvents.PlayRandomEvent(RoundNumber);

        if (roundCompletePanel != null)
            roundCompletePanel.SetActive(false);
        currentState = GameState.Playing;
        changingRound = false;
        UpdateCursorState();
        RefreshProgress();
    }

    public void ChangeGameState(GameState newState)
    {
        if (changingRound)
            return;

        currentState = newState;
        UpdateCursorState();
        RefreshProgress();
    }

    private void UpdateCursorState()
    {
        bool isPlaying = currentState == GameState.Playing;
        Cursor.lockState = isPlaying ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isPlaying;
    }

    public void ReturnToMenu()
    {
        // The menu button takes precedence over the pending automatic round transition.
        StopAllCoroutines();
        changingRound = true;
        currentState = GameState.Waiting;
        UpdateCursorState();
        if (roundEvents != null)
            roundEvents.ClearEvent();
        SceneManager.LoadScene("Main Menu Scene");
    }

    private void CreateRoundLabel()
    {
        if (roundText != null)
            return;

        TMP_Text style = progressText != null ? progressText : victoryText;
        Canvas canvas = style != null ? style.GetComponentInParent<Canvas>() : null;
        if (canvas == null)
            return;

        // Reuse the existing HUD font and canvas scale.
        roundText = Instantiate(style, canvas.transform);
        roundText.name = "Round Status";
        roundText.raycastTarget = false;
        roundText.enableAutoSizing = true;
        roundText.fontSizeMin = 18f;
        roundText.fontSizeMax = 30f;
        roundText.alignment = TextAlignmentOptions.Center;
        RectTransform rect = roundText.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -20f);
        rect.sizeDelta = new Vector2(700f, 80f);
        rect.localScale = Vector3.one;
    }
}

public enum GameState
{
    Playing,
    Defeat,
    Victory,
    Waiting
}

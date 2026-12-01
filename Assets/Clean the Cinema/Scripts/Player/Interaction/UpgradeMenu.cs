using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

public class UpgradeMenu : MonoBehaviour
{
    [Header ("Player Input")]
    [SerializeField] private PlayerInput playerInput;
    private InputAction openMenuAction;

    [Header("Flags")]
    [SerializeField] private bool isMenuOpen;
    public bool IsMenuOpen => isMenuOpen;

    [Header ("Game Object")]
    [SerializeField] private GameObject menuPanel;

    [Header("Money")]
    [SerializeField] private TMP_Text moneyText;

    

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }
    void Start()
    {
        openMenuAction = playerInput.actions["UpgradeMenu"];
    }

    // Update is called once per frame
    void Update()
    {
        moneyText.text = MoneyManager.instance.CurrentMoney.ToString() + "$";

        if (GameManager.instance.currentState == GameState.Victory ||
            GameManager.instance.currentState == GameState.Defeat)
            return;

        if (openMenuAction.WasPressedThisFrame())
        {
            isMenuOpen = !isMenuOpen;
            menuPanel.SetActive(isMenuOpen);

            if (isMenuOpen)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                GameManager.instance.ChangeGameState(GameState.Waiting);
                moneyText.gameObject.SetActive(true);
                
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                GameManager.instance.ChangeGameState(GameState.Playing);
                moneyText.gameObject.SetActive(false);
            }
        }

        
    }

    public void CloseMenu()
    {
        isMenuOpen = false;
        if (menuPanel != null)
            menuPanel.SetActive(false);
        if (moneyText != null)
            moneyText.gameObject.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (GameManager.instance != null && GameManager.instance.currentState == GameState.Waiting)
            GameManager.instance.ChangeGameState(GameState.Playing);
    }
}

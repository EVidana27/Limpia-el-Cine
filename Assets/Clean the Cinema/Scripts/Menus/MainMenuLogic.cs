using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuLogic : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject tutorialPanel;

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header ("Audio Clips")]
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip clickClip;
    void Start()
    {
        musicSource.clip = musicClip;
        musicSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void MoveToPlayScene()
    {
        sfxSource.PlayOneShot(clickClip);
        SceneManager.LoadScene("Cinema Scene");
    }

    public void OpenSettingsPanel()
    {
        sfxSource.PlayOneShot(clickClip);
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void ReturnMenu()
    {
        sfxSource.PlayOneShot(clickClip);
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void OpenCredits()
    {
        sfxSource.PlayOneShot(clickClip);
        mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void OpenTutorial()
    {
        sfxSource.PlayOneShot(clickClip);
        mainMenuPanel.SetActive(false);
        tutorialPanel.SetActive(true);
    }

      public void CloseTutorial()
    {
        sfxSource.PlayOneShot(clickClip);
        mainMenuPanel.SetActive(true);
        tutorialPanel.SetActive(false);
    }

    public void ReturnFromCredits()
    {
         sfxSource.PlayOneShot(clickClip);
        mainMenuPanel.SetActive(true);
        creditsPanel.SetActive(false);
    }

    public void ExitGame()
    {
        sfxSource.PlayOneShot(clickClip);
        Application.Quit();
    }
}

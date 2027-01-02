using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.InputSystem;
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] Button resumeButton;
    [SerializeField] Button settingButton;
    [SerializeField] Button creditsButton;
    [SerializeField] Button exitTabButton;
    [SerializeField] Button quitButton;

    [Header("Tabs")]
    [SerializeField] GameObject settingsTab;
    [SerializeField] GameObject creditsTab;

    [Header("MiniTabs")]
    [SerializeField] GameObject keybindTab;
    [SerializeField] GameObject audioTab;
    [SerializeField] Button audioTabButton;
    [SerializeField] Button keybindTabButton;

    [Header("Menu")]
    [SerializeField] TMP_Text gameTitle;
    [SerializeField] GameObject ButtonsParent;
    [SerializeField] GameObject pauseMenu;

    [Header("MenuMap")]
    [SerializeField] String menuMapName;

    GameObject activeTab;

    InputAction pauseAction;
    void Awake()
    {
        pauseAction = InputManager.instance.GetAction("Pause");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResumeGame();
        SetButtonVisiblity(true);

        resumeButton.onClick.AddListener(ResumeGame);
        settingButton.onClick.AddListener(EnterSettings);
        creditsButton.onClick.AddListener(EnterCredits);
        exitTabButton.onClick.AddListener(ExitTab);

        quitButton.onClick.AddListener(QuitButton);

        audioTabButton.onClick.AddListener(EnterSettingsAudioTab);
        keybindTabButton.onClick.AddListener(EnterSettingsKeybindTab);

        pauseAction.performed += PauseGame;

        keybindTab.SetActive(false);
        audioTab.SetActive(false);
        settingsTab.SetActive(false);
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        GameManager.instance.UnPauseTime();
        GameManager.instance.LockCursor();
        InputManager.instance.GetAction("Move").Enable();
    }

    public void PauseGame(InputAction.CallbackContext context)
    {
        pauseMenu.SetActive(true);
        GameManager.instance.PauseTime();
        GameManager.instance.UnLockCursor();
        InputManager.instance.GetAction("Move").Disable();
    }

    void EnterSettings()
    {
        SwitchingTabs(settingsTab);
        keybindTab.SetActive(true);
        exitTabButton.gameObject.SetActive(true);
    }

    void EnterSettingsAudioTab()
    {
        audioTab.SetActive(true);
        keybindTab.SetActive(false);
        exitTabButton.gameObject.SetActive(true);
    }

    void EnterSettingsKeybindTab()
    {
        audioTab.SetActive(false);
        keybindTab.SetActive(true);
    }

    void EnterCredits()
    {
        exitTabButton.gameObject.SetActive(true);
        SwitchingTabs(creditsTab);
    }

    void ExitTab()
    {
        activeTab.SetActive(false);
        SetButtonVisiblity(true);

        exitTabButton.gameObject.SetActive(false);
    }

    public void SwitchingTabs(GameObject switchToThisTab)
    {
        if (activeTab == switchToThisTab && activeTab.activeSelf) return;

        SetActiveTab(switchToThisTab);

        SetButtonVisiblity(false);

        exitTabButton.gameObject.SetActive(true);
    }

    void SetActiveTab(GameObject switchToThisTab)
    {
        //Turn off previous tab
        if (activeTab != null) activeTab.SetActive(false);

        //Switch Tab
        activeTab = switchToThisTab;
        activeTab.SetActive(true);
    }

    void SetButtonVisiblity(bool isOn)
    {
        ButtonsParent.SetActive(isOn);

        gameTitle.gameObject.SetActive(isOn);
    }

    void QuitButton()
    {
        //if still in editor of unity
#if UNITY_EDITOR

        UnityEditor.EditorApplication.isPlaying = false;

        //take me out of the game
#else
                Application.Quit();
#endif
    }
}

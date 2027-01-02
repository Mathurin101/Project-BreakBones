using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] Button playButton;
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

    [Header("GameMap")]
    [SerializeField] String gameMapName;

    GameObject activeTab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetButtonVisiblity(true);

        playButton.onClick.AddListener(StartGame);
        settingButton.onClick.AddListener(EnterSettings);
        creditsButton.onClick.AddListener(EnterCredits);
        exitTabButton.onClick.AddListener(ExitTab);

        quitButton.onClick.AddListener(QuitButton);

        audioTabButton.onClick.AddListener(EnterSettingsAudioTab);
        keybindTabButton.onClick.AddListener(EnterSettingsKeybindTab);

        keybindTab.SetActive(false);
        audioTab.SetActive(false);
        settingsTab.SetActive(false);
    }

    public void StartGame()
    {
        if (gameMapName != "") SceneManager.LoadScene(gameMapName);
    }

    void EnterSettings()
    {
        SwitchingTabs(settingsTab);
        keybindTab.SetActive(true);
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

    void EnterCredits() => SwitchingTabs(creditsTab);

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

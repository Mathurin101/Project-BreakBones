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
    [SerializeField] Button exitButton;

    [Header("Tabs")]
    [SerializeField] GameObject activeTab;
    [SerializeField] GameObject settingsTab;
    [SerializeField] GameObject creditsTab;

    [Header("MiniTabs")]
    [SerializeField] GameObject keybindTab;
    [SerializeField] GameObject audioTab;

    [Header("Menu")]
    [SerializeField] TMP_Text gameTitle;

    [Header("GameMap")]
    [SerializeField] String gameMapName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playButton.onClick.AddListener(StartGame);
        settingButton.onClick.AddListener(EnterSettings);
        creditsButton.onClick.AddListener(EnterCredits);
        exitTabButton.onClick.AddListener(ExitTab);
    }

    public void StartGame()
    {
        if (gameMapName != "") SceneManager.LoadScene(gameMapName);
    }

    void EnterSettings() => SwitchingTabs(settingsTab);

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
        activeTab.SetActive(false);

        //Switch Tab
        activeTab = switchToThisTab;
        activeTab.SetActive(true);
    }

    void SetButtonVisiblity(bool isOn)
    {
        playButton.gameObject.SetActive(isOn);
        settingButton.gameObject.SetActive(isOn);
        creditsButton.gameObject.SetActive(isOn);
        exitButton.gameObject.SetActive(isOn);
    }
}

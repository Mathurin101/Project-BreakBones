using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] Button playButton;
    [SerializeField] Button settingButton;
    [SerializeField] Button creditsButton;
    [SerializeField] Button exitButton;

    [Header("Tabs")]
    [SerializeField] GameObject activeTab;
    [SerializeField] GameObject settingsTab;
    [SerializeField] GameObject creditsTab;

    [Header("GameMap")]
    [SerializeField] String gameMapName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playButton.onClick.AddListener(StartGame);
        settingButton.onClick.AddListener(EnterSettings);
        creditsButton.onClick.AddListener(EnterCredits);
    }

    public void StartGame()
    {
        if (gameMapName != "") SceneManager.LoadScene(gameMapName);
    }

    void EnterSettings() => SwitchingTabs(settingsTab);

    void EnterCredits() => SwitchingTabs(creditsTab);

    public void SwitchingTabs(GameObject switchToThisTab)
    {
        if (activeTab == switchToThisTab) return;

        SetActiveTab(switchToThisTab);
    }

    void SetActiveTab(GameObject switchToThisTab)
    {
        //Turn off previous tab
        activeTab.SetActive(false);

        //Switch Tab
        activeTab = switchToThisTab;
        activeTab.SetActive(true);
    }
}

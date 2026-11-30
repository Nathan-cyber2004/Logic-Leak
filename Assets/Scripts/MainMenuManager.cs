using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject levelSelectMenu;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject aboutPanel;
    [SerializeField] private TMP_Dropdown quizModeDropDown;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private AudioClip backgroundMusic;

    private static AudioSource persistentMusic;

    private void Start()
    {
        if (levelSelectMenu == null) levelSelectMenu = GameObject.Find("LevelSelectPanel");
        if (optionsPanel == null) optionsPanel = GameObject.Find("OptionsPanel");
        if (aboutPanel == null) aboutPanel = GameObject.Find("AboutPanel");
        CloseMenus();

        ConfigureQuizModeDropDown();
        ConfigureVolumeSlider();
        WirePanelCloseButtons();
        WireMenuButtons();

        if (persistentMusic == null && backgroundMusic != null)
        {
            GameObject musicObject = new GameObject("Background Music");
            DontDestroyOnLoad(musicObject);

            persistentMusic = musicObject.AddComponent<AudioSource>();
            persistentMusic.clip = backgroundMusic;
            persistentMusic.loop = true;
            persistentMusic.playOnAwake = false;
            persistentMusic.spatialBlend = 0f;
            persistentMusic.Play();
        }
    }

    private void CloseMenus()
    {
        if (levelSelectMenu != null) levelSelectMenu.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (aboutPanel != null) aboutPanel.SetActive(false);
    }

    private void ConfigureQuizModeDropDown()
    {
        if (quizModeDropDown == null)
        {
            Debug.LogWarning("OptionsPanel is missing its quiz mode dropdown.", this);
            return;
        }

        quizModeDropDown.ClearOptions();
        quizModeDropDown.AddOptions(new System.Collections.Generic.List<string>
        {
            "Fast-paced (timer)",
            "Casual (no timer)"
        });
        quizModeDropDown.SetValueWithoutNotify(GameSession.Save.timer ? 0 : 1);
        quizModeDropDown.RefreshShownValue();
        quizModeDropDown.onValueChanged.RemoveListener(SetQuizMode);
        quizModeDropDown.onValueChanged.AddListener(SetQuizMode);
    }

    private void SetQuizMode(int mode)
    {
        GameSession.Save.timer = mode == 0;
        GameSession.Save.Save();
    }

    private void ConfigureVolumeSlider()
    {
        float volume = Mathf.Clamp01(GameSession.Save.volume);
        GameSession.Save.volume = volume;
        AudioListener.volume = volume;

        if (volumeSlider == null && optionsPanel != null)
            volumeSlider = optionsPanel.GetComponentInChildren<Slider>(true);
        if (volumeSlider == null)
        {
            Debug.LogWarning("OptionsPanel is missing its volume slider.", this);
            return;
        }

        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.SetValueWithoutNotify(volume);
        volumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        volumeSlider.onValueChanged.AddListener(SetMasterVolume);
    }

    private void SetMasterVolume(float volume)
    {
        GameSession.Save.volume = Mathf.Clamp01(volume);
        AudioListener.volume = GameSession.Save.volume;
        GameSession.Save.Save();
    }

    private void WirePanelCloseButtons()
    {
        if (levelSelectMenu != null) WireCloseButton(levelSelectMenu, exitLevelSelect);
        if (optionsPanel != null) WireCloseButton(optionsPanel, CloseOptions);
        if (aboutPanel != null) WireCloseButton(aboutPanel, CloseAbout);
    }

    private void WireMenuButtons()
    {
        WireButton("StartButton", ShowLevelSelect);
        WireButton("OptionsButton", ShowOptions);
        WireButton("AboutButton", ShowAbout);
    }

    private void WireButton(string objectName, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = GameObject.Find(objectName);
        if (buttonObject == null) return;
        Button button = buttonObject.GetComponent<Button>();
        if (button == null) return;
        button.onClick.RemoveListener(action);
        button.onClick.AddListener(action);
    }

    private void WireCloseButton(GameObject panel, UnityEngine.Events.UnityAction closeAction)
    {
        foreach (Button button in panel.GetComponentsInChildren<Button>(true))
        {
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null && label.text.Trim() == "X")
            {
                button.onClick.RemoveListener(closeAction);
                button.onClick.AddListener(closeAction);
            }
        }
    }

    public void ShowLevelSelect()
    {
        CloseMenus();
        if (levelSelectMenu != null) levelSelectMenu.SetActive(true);
    }

    public void ShowOptions()
    {
        CloseMenus();
        if (optionsPanel != null) optionsPanel.SetActive(true);
    }

    public void ShowAbout()
    {
        CloseMenus();
        if (aboutPanel != null) aboutPanel.SetActive(true);
    }

    public void exitLevelSelect() { if (levelSelectMenu != null) levelSelectMenu.SetActive(false); }
    public void CloseOptions() { if (optionsPanel != null) optionsPanel.SetActive(false); }
    public void CloseAbout() { if (aboutPanel != null) aboutPanel.SetActive(false); }
    public void LevelSelect() => ShowLevelSelect();

    public void startLevelOne() => SceneManager.LoadScene("LevelOne");
    public void startLevelTwo() => SceneManager.LoadScene("LevelTwo");
    public void startLevelThree() => SceneManager.LoadScene("LevelThree");
    public void startLevelFour() => SceneManager.LoadScene("LevelFour");
    public void startLevelFive() => SceneManager.LoadScene("LevelFive");
}

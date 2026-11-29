using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    [Header("# Sound Settings")]
    public Slider[] soundSliders;

    [Header("# Graphic Settings")]
    public TMP_Dropdown screenModeDropdown;
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown qualityDropdown;

    [Header("# Gameplay Settings")]
    public TMP_Dropdown languageDropdown;
    public Toggle talkAuto;
    public Toggle talkStatic;
    public Toggle curserSet;

    public bool isTitle = false;

    private void Start()
    {
        soundSliders[0].value = GameSetting.Inst.settingVariable.masterSound;
        soundSliders[1].value = GameSetting.Inst.settingVariable.bgmSound;
        soundSliders[2].value = GameSetting.Inst.settingVariable.sfxSound;
        soundSliders[3].value = GameSetting.Inst.settingVariable.uiSfxSound;
        soundSliders[4].value = GameSetting.Inst.settingVariable.footstepSound;

        screenModeDropdown.value = GameSetting.Inst.settingVariable.screenMode;
        resolutionDropdown.value = GameSetting.Inst.settingVariable.screenSize;
        qualityDropdown.value = GameSetting.Inst.settingVariable.qualityLevel;

        languageDropdown.value = GameSetting.Inst.settingVariable.language;
        talkAuto.isOn = GameSetting.Inst.settingVariable.isTalkAuto;
        talkStatic.isOn = GameSetting.Inst.settingVariable.isTalkStatic;
        curserSet.isOn = GameSetting.Inst.settingVariable.isCurserSet;
    }

    public void SoundSetting(int num)
    {
        switch (num)
        {
            case 0:
                GameSetting.Inst.settingVariable.masterSound = soundSliders[0].value;
                break;
            case 1:
                GameSetting.Inst.settingVariable.bgmSound = soundSliders[1].value;
                break;
            case 2:
                GameSetting.Inst.settingVariable.sfxSound = soundSliders[2].value;
                break;
            case 3:
                GameSetting.Inst.settingVariable.uiSfxSound = soundSliders[3].value;
                break;
            case 4:
                GameSetting.Inst.settingVariable.footstepSound = soundSliders[4].value;
                break;
        }

        SoundManager.inst.VolumeSet();

    }

    public void ScreenMode()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        switch (screenModeDropdown.value)
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;

            case 1:
                Screen.fullScreenMode = FullScreenMode.MaximizedWindow;
                break;

            case 2:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;

            case 3:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }

        GameSetting.Inst.settingVariable.screenMode = screenModeDropdown.value;
    }

    public void SetResolution()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        switch (resolutionDropdown.value)
        {
            case 0:
                GameSetting.Inst.settingVariable.screenWidth = 5120;
                GameSetting.Inst.settingVariable.screenHeight = 2880;
                break;

            case 1:
                GameSetting.Inst.settingVariable.screenWidth = 3840;
                GameSetting.Inst.settingVariable.screenHeight = 2160;
                break;

            case 2:
                GameSetting.Inst.settingVariable.screenWidth = 2560;
                GameSetting.Inst.settingVariable.screenHeight = 1440;
                break;

            case 3:
                GameSetting.Inst.settingVariable.screenWidth = 1920;
                GameSetting.Inst.settingVariable.screenHeight = 1080;
                break;

            case 4:
                GameSetting.Inst.settingVariable.screenWidth = 1280;
                GameSetting.Inst.settingVariable.screenHeight = 720;
                break;

            case 5:
                GameSetting.Inst.settingVariable.screenWidth = 960;
                GameSetting.Inst.settingVariable.screenHeight = 540;
                break;

            case 6:
                GameSetting.Inst.settingVariable.screenWidth = 640;
                GameSetting.Inst.settingVariable.screenHeight = 360;
                break;
        }

        Screen.SetResolution(GameSetting.Inst.settingVariable.screenWidth, GameSetting.Inst.settingVariable.screenHeight, Screen.fullScreenMode);
    }

    public void QualitySet()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        QualitySettings.SetQualityLevel(qualityDropdown.value);
        GameSetting.Inst.settingVariable.qualityLevel = qualityDropdown.value;
    }

    public void LanguageSet()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[languageDropdown.value];
        GameSetting.Inst.settingVariable.language = languageDropdown.value;
    }

    public void TalkAutoSet()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        GameSetting.Inst.settingVariable.isTalkAuto = talkAuto.isOn;
    }

    public void TalkStaticSet()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        GameSetting.Inst.settingVariable.isTalkStatic = talkStatic.isOn;
    }

    public void CurserSet()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        GameSetting.Inst.settingVariable.isCurserSet = curserSet.isOn;

        if (curserSet.isOn)
        {
            Cursor.visible = false;
        }
        else
        {
            Cursor.visible = true;
        }
    }
}

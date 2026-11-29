using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DG.Tweening;
using System;
using UnityEngine.Localization.Settings;

public class Option : MonoBehaviour
{
    public AudioPlayer audio;

    public GameObject screen;
    public GameObject popup;

    public Toggle battleEffect;
    public Slider bgmValue;
    public Slider bgsValue;
    public Slider sfxValue;

    private bool isOption;

    private void Start()
    {
        audio.bgmPlayer.volume = GameSetting.instance.bgmVolume;
        audio.bgsPlayer.volume = GameSetting.instance.bgsVolume;

        bool isCheck = GameSetting.instance.isBattle == false;
        battleEffect.SetIsOnWithoutNotify(isCheck);

        for (int i = 0; i < audio.SfxPlayer.Length; i++)
        {
            audio.SfxPlayer[i].volume = GameSetting.instance.sfxVolume;
        }

        bgmValue.value = GameSetting.instance.bgmVolume;
        bgsValue.value = GameSetting.instance.bgsVolume;
        sfxValue.value = GameSetting.instance.sfxVolume;
    }

    public void TouchOption()
    {
        if (isOption == false)
        {
            screen.SetActive(true);

            RectTransform rect_ = popup.GetComponent<RectTransform>();
            rect_.DOAnchorPos3DY(0f, 0.75f);

            isOption = true;
        }
        else
        {

            screen.SetActive(false);

            RectTransform rect_ = popup.GetComponent<RectTransform>();
            rect_.DOAnchorPos3DY(1280f, 0.75f);

            isOption = false;
        }
    }

    public void BattleMotion()
    {
        if (GameSetting.instance.isBattle == true)
        {
            GameSetting.instance.isBattle = false;
        }
        else
        {
            GameSetting.instance.isBattle = true;
        }
    }

    public void BGMChange()
    {
        GameSetting.instance.bgmVolume = bgmValue.value;
        audio.bgmPlayer.volume = bgmValue.value;
    }
    public void BGSChange()
    {
        GameSetting.instance.bgsVolume = bgsValue.value;
        audio.bgsPlayer.volume = bgsValue.value;
    }

    public void SFXChange()
    {
        GameSetting.instance.sfxVolume = sfxValue.value;

        for (int i = 0; i < audio.SfxPlayer.Length; i++)
        {
            audio.SfxPlayer[i].volume = sfxValue.value;
        }
    }

    public void ChangeLanguage()
    {
        GameSetting.instance.language += 1;

        if (GameSetting.instance.language > 1 )
            GameSetting.instance.language = 0;

        if (GameSetting.instance.language == 0)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[0];
        }
        else if (GameSetting.instance.language == 1)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[1];
        }

    }
}

using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image fadeOut;
    public Image fadeTalk;
    public Slider hpBar;
    public Image hpGauge;
    public TextMeshProUGUI textTimer;
    public Slider bossBar;
    public GameObject voidParticle;
    public GameObject mouseCurser;
    public GameObject PlayCurser;
    public Image[] skillGauge;
    public GameObject TalkCurser;

    public GameObject notice;
    public Image noticeImage;
    public TextMeshProUGUI textNotice;
    public Sprite[] noticeSprites;

    public Camera uiCamera;
    public GameObject episodeTitle;
    public Image[] titleDecoration;
    public TextMeshProUGUI textTitleBig;
    public TextMeshProUGUI textEpisodeTitle;
    public TextMeshProUGUI textSubTitle;
    public TextMeshProUGUI textFin;
    public VolumeProfile mapVolumeProfile;

    public bool isNotice = false;
    public bool isFadeIn = false;
    public bool isBoss = false;

    public Boss bossNow;
    public Canvas canvas;

    private void LateUpdate()
    {
        mouseCurser.SetActive(GameSetting.Inst.settingVariable.isCurserSet);

        if (GameSetting.Inst.settingVariable.isCurserSet)
        {
            mouseCurser.transform.position = Input.mousePosition;
            skillGauge[0].fillAmount = GameManager.Inst.player.skillSystem.skills[0].fillAmount * 0.5f;
            skillGauge[1].fillAmount = GameManager.Inst.player.skillSystem.skills[1].fillAmount * 0.5f;
        }

        hpBar.value = GameSetting.Inst.playerData.health / (float)GameSetting.Inst.playerData.maxHealth;
        //hpGauge.color = Color.Lerp(Color.red, Color.green, GameSetting.Inst.playerData.health / (float)GameSetting.Inst.playerData.maxHealth);
    }

    private void Start()
    {
        if (isFadeIn) { FadeIn(1f); }
    }

    public void FadeIn(float duration)
    {
        fadeOut.gameObject.SetActive(true);
        fadeOut.DOFade(0f, duration).OnComplete(() => 
        {
            fadeOut.gameObject.SetActive(false);
        });
    }

    public void FadeOut(float duration)
    {
        fadeOut.gameObject.SetActive(true);
        fadeOut.DOFade(1f, duration);
    }
    public void FadeTalkIn(float duration)
    {
        fadeTalk.gameObject.SetActive(true);
        fadeTalk.DOFade(0f, duration).OnComplete(() =>
        {
            fadeTalk.gameObject.SetActive(false);
        });
    }

    public void FadeTalkOut(float duration)
    {
        fadeTalk.gameObject.SetActive(true);
        fadeTalk.DOFade(1f, duration);
    }
    public void NoticeOpen(int n)
    {
        if (GameManager.Inst.talkManager.isTutorial) { GameManager.Inst.talkManager.isTutorial = false; }

        notice.SetActive(true);
        noticeImage.sprite = noticeSprites[n];

        switch (LocalizationSettings.SelectedLocale)
        {
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                textNotice.text = GameManager.Inst.talkManager.textTables.data[1].lang_kr[n];
                break;
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                textNotice.text = GameManager.Inst.talkManager.textTables.data[1].lang_en[n];
                break;
        }
        GameManager.Inst.isTalk = true;
        isNotice = true;
    }

    public void EpisodeTitleShow(int num, float delay1, float delay2) 
    { 
        if (num == 0) { StartCoroutine(TitleBigFade(num, delay1, delay2)); }
        else { StartCoroutine(TitleEpisodeFade(num, delay1, delay2)); }
    }

    public void EpisodeFinShow (int num, float delay1, float delay2) 
    {
        if (num == 0) { StartCoroutine(TitleBigFadeFin(num, delay1, delay2)); }
        else { StartCoroutine(TitleEpisodeFadeFin(num, delay1, delay2)); }
    }

    IEnumerator TitleBigFade(int num, float delay1, float delay2)
    {
        episodeTitle.SetActive(true);
        textTitleBig.gameObject.SetActive(true);
        textEpisodeTitle.gameObject.SetActive(false);
        textSubTitle.gameObject.SetActive(false);
        textFin.gameObject.SetActive(false);

        textTitleBig.DOFade(1f, Time.deltaTime);
        titleDecoration[0].DOFade(1f, Time.deltaTime);
        titleDecoration[1].DOFade(1f, Time.deltaTime);

        if (num == 0) { textTitleBig.text = "Prologue."; }

        yield return new WaitForSeconds(delay1);

        textTitleBig.DOFade(0f, delay2);
        titleDecoration[0].DOFade(0f, delay2);
        titleDecoration[1].DOFade(0f, delay2);

        yield return new WaitForSeconds(delay2);

        textTitleBig.gameObject.SetActive(false);
        episodeTitle.SetActive(false);
    }
    IEnumerator TitleBigFadeFin(int num, float delay1, float delay2)
    {
        episodeTitle.SetActive(true);
        textTitleBig.gameObject.SetActive(true);
        textEpisodeTitle.gameObject.SetActive(false);
        textSubTitle.gameObject.SetActive(false);
        textFin.gameObject.SetActive(true);

        textTitleBig.DOFade(0f, Time.deltaTime);
        titleDecoration[0].DOFade(0f, Time.deltaTime);
        titleDecoration[1].DOFade(0f, Time.deltaTime);
        textFin.DOFade(0f, Time.deltaTime);
        if (num == 0) { textTitleBig.text = "Prologue."; }

        yield return null;

        textTitleBig.DOFade(1f, delay1);
        titleDecoration[0].DOFade(1f, delay1);
        titleDecoration[1].DOFade(1f, delay1);

        yield return new WaitForSeconds(delay1);

        textFin.DOFade(1f, delay1);

        yield return new WaitForSeconds(delay1);

        textTitleBig.DOFade(0f, delay2);
        titleDecoration[0].DOFade(0f, delay2);
        titleDecoration[1].DOFade(0f, delay2);
        textFin.DOFade(0f, delay2);

        yield return new WaitForSeconds(delay2);

        textTitleBig.gameObject.SetActive(false);
        episodeTitle.SetActive(false);
    }

    IEnumerator TitleEpisodeFade(int num, float delay1, float delay2)
    {
        episodeTitle.SetActive(true);
        textEpisodeTitle.gameObject.SetActive(true);
        textSubTitle.gameObject.SetActive(true);
        textTitleBig.gameObject.SetActive(false);
        textFin.gameObject.SetActive(false);

        textEpisodeTitle.DOFade(1f, Time.deltaTime);
        textSubTitle.DOFade(0f, Time.deltaTime);
        titleDecoration[0].DOFade(1f, Time.deltaTime);
        titleDecoration[1].DOFade(1f, Time.deltaTime);

        textEpisodeTitle.text = "Episode " + num.ToString() + ".";
        switch (LocalizationSettings.SelectedLocale)
        {
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                textSubTitle.text = GameManager.Inst.talkManager.textTables.data[3].lang_kr[num];
                break;
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                textSubTitle.text = GameManager.Inst.talkManager.textTables.data[3].lang_en[num];
                break;
        }

        yield return new WaitForSeconds(delay1);

        textSubTitle.DOFade(1f, delay1);

        yield return new WaitForSeconds(delay1 / 2);

        textEpisodeTitle.DOFade(0f, delay2);
        textSubTitle.DOFade(0f, delay2);
        titleDecoration[0].DOFade(0f, delay2);
        titleDecoration[1].DOFade(0f, delay2);

        yield return new WaitForSeconds(delay2);

        textEpisodeTitle.gameObject.SetActive(false);
        textSubTitle.gameObject.SetActive(false);
        episodeTitle.SetActive(false);
    }
    IEnumerator TitleEpisodeFadeFin(int num, float delay1, float delay2)
    {
        episodeTitle.SetActive(true);
        textEpisodeTitle.gameObject.SetActive(true);
        textSubTitle.gameObject.SetActive(true);
        textTitleBig.gameObject.SetActive(false);
        textFin.gameObject.SetActive(true);

        textEpisodeTitle.DOFade(0f, Time.deltaTime);
        textSubTitle.DOFade(0f, Time.deltaTime);
        titleDecoration[0].DOFade(0f, Time.deltaTime);
        titleDecoration[1].DOFade(0f, Time.deltaTime);
        textFin.DOFade(0f, Time.deltaTime);

        yield return null;

        textEpisodeTitle.DOFade(1f, delay1);
        textSubTitle.DOFade(1f, delay1);
        titleDecoration[0].DOFade(1f, delay1);
        titleDecoration[1].DOFade(1f, delay1);

        yield return new WaitForSeconds(delay1);

        textFin.DOFade(1f, delay1);

        textEpisodeTitle.text = "Episode " + num.ToString() + ".";
        switch (LocalizationSettings.SelectedLocale)
        {
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                textSubTitle.text = GameManager.Inst.talkManager.textTables.data[3].lang_kr[num];
                break;
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                textSubTitle.text = GameManager.Inst.talkManager.textTables.data[3].lang_en[num];
                break;
        }

        yield return new WaitForSeconds(delay1);

        textEpisodeTitle.DOFade(0f, delay2);
        textSubTitle.DOFade(0f, delay2);
        titleDecoration[0].DOFade(0f, delay2);
        titleDecoration[1].DOFade(0f, delay2);
        textFin.DOFade(0f, delay1);

        yield return new WaitForSeconds(delay2);

        textEpisodeTitle.gameObject.SetActive(false);
        textSubTitle.gameObject.SetActive(false);
        episodeTitle.SetActive(false);
    }
    public void UISound() { SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick); }
    public void NoticeClose()
    {
        notice.SetActive(false);
        GameManager.Inst.isTalk = false;
        isNotice = false;
    }

    public void FlashbackVPSetup()
    {
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        uiCamera.gameObject.SetActive(true);
        canvas.worldCamera = uiCamera;
        GameManager.Inst.postProcessVolume.profile = GameSetting.Inst.postProcessProfile[0];
    }

    public void VoidVPSetup()
    {
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        uiCamera.gameObject.SetActive(true);
        canvas.worldCamera = uiCamera;
        GameManager.Inst.postProcessVolume.profile = GameSetting.Inst.postProcessProfile[1];
    }

    public void SandevistanVP()
    {
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        uiCamera.gameObject.SetActive(false);
        canvas.worldCamera = null;
        GameManager.Inst.postProcessVolume.profile = GameSetting.Inst.postProcessProfile[2];
    }

    public void VPReset()
    {
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        uiCamera.gameObject.SetActive(false);
        canvas.worldCamera = null;
        GameManager.Inst.postProcessVolume.profile = mapVolumeProfile;
    }
}

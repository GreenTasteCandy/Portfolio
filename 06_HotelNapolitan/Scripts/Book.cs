using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class Book : MonoBehaviour
{
    [Header("# Main")]
    public Animator anim;
    public GameObject lobbyList;
    public GameObject[] uiList;
    public TextTable textTable;

    [Header("# Difficult")]
    public Image imageLogo;
    public Image imageBase;
    public Image imageFace;
    public Sprite[] faceBase;
    public Sprite[] faces;
    public GameObject[] difficults;
    public GameObject notice;
    public TextMeshProUGUI textNotice;
    public GameObject stamp;

    [Header("# Episode")]
    public Image imageEpisodeLogo;
    public Image imageEpisodeBase;
    public Sprite[] episodeLogo;
    public GameObject[] episodes;
    public GameObject episodeNotice;
    public TextMeshProUGUI textEpisode;
    public GameObject stampEpisode;

    bool isSelectDifficult;

    public void OpenBook(int num)
    {
        lobbyList.SetActive(false);
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.BookOnoff);
        anim.Play("OpenBook");
        transform.GetComponent<RectTransform>().DOAnchorPosX(0f, 0.5f).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            uiList[num].SetActive(true);
        });
    }

    public void CloseBook()
    {
        imageBase.gameObject.SetActive(false);
        imageLogo.gameObject.SetActive(true);
        for (int i = 0; i < difficults.Length; i++) { difficults[i].SetActive(true); }
        notice.SetActive(false);

        for (int i = 0; i < uiList.Length; i++)
        { uiList[i].SetActive(false); }

        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.BookOnoff);
        anim.Play("CloseBook");
        transform.GetComponent<RectTransform>().DOAnchorPosX(256f, 0.5f).SetEase(Ease.OutCubic).OnComplete(() =>
        {
            lobbyList.SetActive(true);
        });
    }
    public void SelectEpisode(int num)
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        StartCoroutine(FlipBook(num, false, false));
    }
    public void SelectDifficult(int num) 
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        StartCoroutine(FlipBook(num, false, true)); 
    }
    public void CancelDifficult(bool isDifficult) 
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        StartCoroutine(FlipBook(0, true, isDifficult));
    }

    IEnumerator FlipBook(int num, bool isClose, bool isDifficult)
    {
        //isSelectDifficult = isClose;
        /*if (isSelectDifficult) { anim.Play("FlipBook2"); }
        else { anim.Play("FlipBook"); }
        uiList[0].SetActive(false);

        yield return new WaitForSeconds(0.5f);*/
        int selectedNum = isDifficult ? 0 : 1;

        uiList[selectedNum].SetActive(true);

        if (isClose)
        {
            uiList[selectedNum].GetComponent<CanvasGroup>().DOFade(0f, 0.35f).SetEase(Ease.OutCubic);
            yield return new WaitForSeconds(0.35f);

            if (selectedNum == 0)
            {
                imageBase.gameObject.SetActive(false);
                imageLogo.gameObject.SetActive(true);
                for (int i = 0; i < difficults.Length; i++) { difficults[i].SetActive(true); }
                notice.SetActive(false);
            }
            else if (selectedNum == 1)
            {
                imageEpisodeBase.gameObject.SetActive(false);
                imageEpisodeLogo.gameObject.SetActive(true);
                for (int i = 0; i < episodes.Length; i++) { episodes[i].SetActive(true); }
                episodeNotice.SetActive(false);
            }

            uiList[selectedNum].GetComponent<CanvasGroup>().DOFade(1f, 0.7f).SetEase(Ease.OutCubic);
        }
        else
        {
            uiList[selectedNum].GetComponent<CanvasGroup>().DOFade(0f, 0.35f).SetEase(Ease.OutCubic);
            yield return new WaitForSeconds(0.35f);

            if (selectedNum == 0)
            {
                imageBase.gameObject.SetActive(true);
                imageLogo.gameObject.SetActive(false);
                for (int i = 0; i < difficults.Length; i++) { difficults[i].SetActive(false); }
                imageBase.sprite = faceBase[num];
                imageFace.sprite = faces[num];
                difficults[num].SetActive(true);
                notice.SetActive(true);

                switch (LocalizationSettings.SelectedLocale)
                {
                    case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                        textNotice.text = textTable.data[2].lang_kr[num];
                        break;
                    case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                        textNotice.text = textTable.data[2].lang_en[num];
                        break;
                }

                if (num == 0) { GameSetting.Inst.playerData.maxHealth = 10; }
                else if (num == 1) { GameSetting.Inst.playerData.maxHealth = 5; }
                else if (num == 2) { GameSetting.Inst.playerData.maxHealth = 3; }
                else if (num == 3) { GameSetting.Inst.playerData.maxHealth = 1; }
            }
            else if (selectedNum == 1)
            {
                imageEpisodeBase.gameObject.SetActive(true);
                imageEpisodeLogo.gameObject.SetActive(false);
                for (int i = 0; i < episodes.Length; i++) { episodes[i].SetActive(false); }
                imageEpisodeBase.sprite = episodeLogo[num];
                episodes[num].SetActive(true);
                episodeNotice.SetActive(true);

                switch (LocalizationSettings.SelectedLocale)
                {
                    case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                        textEpisode.text = textTable.data[4].lang_kr[num];
                        break;
                    case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                        textEpisode.text = textTable.data[4].lang_en[num];
                        break;
                }

                if (num == 0) { GameSetting.Inst.newGameScene = "Scene00"; }
                else if (num == 1) { GameSetting.Inst.newGameScene = "Scene03"; }
            }
            
            uiList[selectedNum].GetComponent<CanvasGroup>().DOFade(1f, 0.7f).SetEase(Ease.OutCubic);
        }
    }

    public void StartGame(bool isDifficult)
    {
        StartCoroutine(StampBook(isDifficult));
    }

    IEnumerator StampBook(bool isDifficult)
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.StampOn);

        if (isDifficult)
        {
            stamp.SetActive(true);
            stamp.GetComponent<RectTransform>().position = Mouse.current.position.ReadValue();
            stamp.GetComponent<RectTransform>().rotation = Quaternion.Euler(0f, 0f, Random.Range(-30f, 30f));
            yield return new WaitForSeconds(0.5f);

            uiList[0].GetComponent<CanvasGroup>().DOFade(0f, 0.35f).SetEase(Ease.OutCubic);
            yield return new WaitForSeconds(0.35f);

            imageBase.gameObject.SetActive(false);
            imageLogo.gameObject.SetActive(true);
            for (int i = 0; i < difficults.Length; i++) { difficults[i].SetActive(true); }
            notice.SetActive(false);
            stamp.SetActive(false);

            yield return null;
            uiList[0].SetActive(false);

            uiList[1].SetActive(true);
            uiList[1].GetComponent<CanvasGroup>().DOFade(1f, 0.7f).SetEase(Ease.OutCubic);
        }
        else
        {
            stampEpisode.SetActive(true);
            stampEpisode.GetComponent<RectTransform>().position = Mouse.current.position.ReadValue();
            stampEpisode.GetComponent<RectTransform>().rotation = Quaternion.Euler(0f, 0f, Random.Range(-30f, 30f));
            yield return new WaitForSeconds(0.5f);

            gameObject.GetComponent<RectTransform>().DOAnchorPosY(640f, 1.0f);
            yield return new WaitForSeconds(1.0f);

            GameSetting.Inst.NewGame();
        }
    }

}

using DG.Tweening;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class PauseSystem : MonoBehaviour
{
    public Animator anim;

    public GameObject pauseUI;
    public GameObject book;

    public GameObject buttonSlots;
    public GameObject[] bookPages;
    public bool isPause = false;

    public void Pause()
    {
        if (isPause) 
        {
            book.GetComponent<RectTransform>().DOAnchorPosY(640f, 0.5f).SetUpdate(true).OnComplete(() => 
            {
                GameManager.Inst.uiManager.PlayCurser.SetActive(true);
                GameManager.Inst.uiManager.TalkCurser.SetActive(false);
                pauseUI.SetActive(false);
                Time.timeScale = 1f;
                isPause = false;
            });
        }
        else
        {
            GameManager.Inst.uiManager.PlayCurser.SetActive(false);
            GameManager.Inst.uiManager.TalkCurser.SetActive(true);
            pauseUI.SetActive(true);
            isPause = true;
            book.GetComponent<RectTransform>().DOAnchorPosY(0f, 0.5f).SetUpdate(true).OnComplete(() =>
            {
                Time.timeScale = 0f;
            });
        }
    }

    public void OpenBook(int num)
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        buttonSlots.SetActive(false);

        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.BookOnoff);
        anim.Play("OpenBook");
        book.GetComponent<RectTransform>().DOAnchorPosX(0f, 0.5f).SetEase(Ease.OutCubic).SetUpdate(true).OnComplete(() =>
        {
            bookPages[num].SetActive(true);
        });
    }

    public void CloseBook()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
        for (int i = 0; i < bookPages.Length; i++)
        { bookPages[i].SetActive(false); }

        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.BookOnoff);
        anim.Play("CloseBook");
        book.GetComponent<RectTransform>().DOAnchorPosX(256f, 0.5f).SetEase(Ease.OutCubic).SetUpdate(true).OnComplete(() =>
        {
            buttonSlots.SetActive(true);
        });
    }

    public void ReturnTitle()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);

        Time.timeScale = 1f;
        isPause = false;

        book.GetComponent<RectTransform>().DOAnchorPosY(640f, 0.5f).OnComplete(() =>
        {
            GameSetting.Inst.OptionSave();

            LoadingSystem.MoveScene("Title");
        });
    }

    public void ExitGame()
    {
        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);

        Time.timeScale = 1f;
        isPause = false;

        book.GetComponent<RectTransform>().DOAnchorPosY(640f, 0.5f).OnComplete(() =>
        {
            GameSetting.Inst.OptionSave();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_STANDALONE
            Application.Quit();
#endif
        });
    }
}

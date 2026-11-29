using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class PauseUI : MonoBehaviour
{
    public CanvasGroup fadeout;
    public GameObject background;
    public GameObject buttons;
    public GameObject popup;
    public GameObject[] texts;

    public bool isLobby;
    public int num;
    private bool isOn;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseGame();
        }
    }

    public void Continue()
    {
        ButtonSFX();
        background.SetActive(false);
        buttons.SetActive(false);

        isOn = false;
    }

    public void ShowPopup()
    {
        ButtonSFX();
        buttons.SetActive(false);
        popup.SetActive(true);

        if (isLobby)
        {
            texts[0].SetActive(false);
            texts[1].SetActive(false);
            texts[2].SetActive(false);
            texts[3].SetActive(true);
        }
        else
        {
            if (num == 0)
            {
                texts[0].SetActive(true);
                texts[1].SetActive(true);
                texts[2].SetActive(false);
                texts[3].SetActive(false);
            }
            else
            {
                texts[0].SetActive(false);
                texts[1].SetActive(false);
                texts[2].SetActive(true);
                texts[3].SetActive(false);
            }
        }
    }

    public void CancelPopup()
    {
        ButtonSFX();
        buttons.SetActive(true);
        popup.SetActive(false);
    }

    public void PauseGame()
    {
        if (isOn)
        {
            background.SetActive(false);
            buttons.SetActive(false);

            isOn = false;
        }
        else
        {
            background.SetActive(true);
            buttons.SetActive(true);

            isOn = true;
        }
    }

    void ButtonSFX()
    {
        if (isLobby)
        {
            Lobby.instance.audio.TouchButton();
        }
        else
        {
            GameManager.Instance.audioPlayer.TouchButton();
        }
    }

    public void ExitGame()
    {
        num = 0;
        ShowPopup();
    }

    public void Restart()
    {
        num = 1;
        ShowPopup();
    }

    IEnumerator IngameOut(string scene)
    {
        if (isLobby == false)
        {
            GameManager.Instance.ResetCard();
        }

        SaveGame.Ins.SaveCloud();

        fadeout.DOFade(1, 0.5f).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(0.5f);

        if (isLobby)
        {
            Application.Quit();
        }
        else
        {
            bool isAds = false;

            if (scene.Equals("Lobby"))
            {
                isAds = true;
            }

            LoadingSceneManager.MoveScene(scene, isAds);
        }
    }

    public void SelectAgree()
    {
        if (num == 0)
        {
            StartCoroutine(IngameOut("Lobby"));
        }
        else if (num == 1)
        {
            StartCoroutine(IngameOut("Ingame"));
        }
    }
}

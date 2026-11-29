using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// GameManager는 인게임 내에서 필요한 스크립트들을 매니징하는 클래스 입니다
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public UIManager uiManager;
    public RoundManager roundManager;
    public ShopManager shopManager;
    public Deck playerDeck;
    public AudioPlayer audioPlayer;
    public PauseUI pauseUI;
    public ParticleManager particleManager;
    public Choice choiceManager;

    public GameObject tutorialUI;
    public int tutorialNum = 0;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
#if UNITY_ANDROID
        AdsmobManager.ins.LoadInterstitialAd();
#endif

        if (GameSetting.instance.isTutorial == false)
            tutorialUI.SetActive(true);
        else
            tutorialUI.SetActive(false);
    }

    public void Tutorial()
    {
        audioPlayer.TouchButton();
        tutorialNum += 1;

        if (tutorialNum >= 30)
        {
            GameSetting.instance.isTutorial = true;
            pauseUI.SelectAgree();
        }

        switch (tutorialNum)
        {
            case 4:
            case 19:
            case 21:
            case 22:
            case 23: 
            case 30:
                tutorialUI.SetActive(false);
                break;
        }
    }

    public void ResetCard()
    {
        foreach (Card card in GameSetting.instance.cardTable)
        {
            for (int i = 0; i < 3; i++)
            {
                card.skillValue[i] = 0;
            }
        }
    }

    public void RestartGame()
    {
        pauseUI.num = 1;
        pauseUI.SelectAgree();
    }

    public void ExitGame()
    {
        pauseUI.num = 0;
        pauseUI.SelectAgree();
    }
}

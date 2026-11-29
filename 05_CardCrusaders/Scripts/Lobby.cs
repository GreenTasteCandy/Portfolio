using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public class Lobby : MonoBehaviour
{
    public static Lobby instance;

    public CanvasGroup fadeout;
    public Image wallpapers;

    public GameObject starterSelect;
    public GameObject buttonStart;
    public GameObject buttonList;
    public GameObject gem;

    public AudioPlayer audio;
    public CardList cardList;
    public WallpaperManager wallpaperManager;
    public RuneManager runeManager;
    public TextMeshProUGUI textStarter;

    public GameObject starterUI;
    public GameObject[] starterList;
    public Image[] starterIcon;
    public TextMeshProUGUI[] textStarterStat;

    public GameObject effectUI;
    public TextMeshProUGUI textEffectName;
    public TextMeshProUGUI textPlayerEffect;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
#if UNITY_ANDROID
        AdsmobManager.ins.LoadInterstitialAd();
#endif
        LobbyButtonsIn();
    }

    private void LateUpdate()
    {
        int num = GameSetting.instance.wallpaperTable.wallpapers[GameSetting.instance.wallpaper].nameNum;
        int rune = GameSetting.instance.rune;
        wallpapers.sprite = GameSetting.instance.sprites[num];

        if (rune < 17)
        {
            textStarter.text = GameSetting.instance.starterDesc[GameSetting.instance.language][rune];
        }
        else
        {
            if (GameSetting.instance.runeUnlock[rune - 17] == false)
            {
                textStarter.text = GameSetting.instance.wordName[GameSetting.instance.language][rune];
            }
            else
            {
                textStarter.text = GameSetting.instance.starterDesc[GameSetting.instance.language][rune];
            } 
        }

        textEffectName.text = GameSetting.instance.playerEffectName[GameSetting.instance.language][GameSetting.instance.playerEffect];
        textPlayerEffect.text = string.Format(GameSetting.instance.playerEffectDesc[GameSetting.instance.language][GameSetting.instance.playerEffect], GameSetting.instance.playerEffectValue[GameSetting.instance.playerEffect]);
    }

    public void StarterUISet()
    {
        int[] stat = new int[5];

        for (int i = 0; i < 5; i++)
        {
            int num = GameSetting.instance.runeTable[GameSetting.instance.rune].value[i];
            if (num != 0)
            {
                starterList[i].gameObject.SetActive(true);
                starterIcon[i].sprite = GameSetting.instance.sprites[num];

                stat[0] += (int)GameSetting.instance.cardTable[num].hp;
                stat[1] += (int)GameSetting.instance.cardTable[num].atk;
                stat[2] += (int)GameSetting.instance.cardTable[num].def;
                stat[3] += (int)GameSetting.instance.cardTable[num].mAtk;
                stat[4] += (int)GameSetting.instance.cardTable[num].mDef;
            }
            else
            {
                starterList[i].gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < 5; i++)
        {
            bool isCheck = GameSetting.instance.runeTable[GameSetting.instance.rune].isRandom;

            if (isCheck)
            {
                textStarterStat[i].text = "???";
            }
            else
            {
                textStarterStat[i].text = stat[i].ToString();
            }
        }
    }

    public void StartGame()
    {
        StartCoroutine(StartDOT());
    }

    public void ShowAchievement()
    {
#if UNITY_ANDROID
        GPGSBinder.Inst.ShowAchievementUI();
#endif
    }

    void LobbyButtonsIn()
    {
        RectTransform rect = buttonStart.GetComponent<RectTransform>();
        rect.DOAnchorPos3DY(36f, 0.7f);

        RectTransform rect2 = buttonList.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DX(-32f, 0.7f);

        RectTransform rect3 = gem.GetComponent<RectTransform>();
        rect3.DOAnchorPos3DX(24f, 0.7f);
    }

    void LobbyButtonsOut()
    {
        RectTransform rect = buttonStart.GetComponent<RectTransform>();
        rect.DOAnchorPos3DY(-500f, 0.9f);

        RectTransform rect2 = buttonList.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DX(500f, 0.9f);

        RectTransform rect3 = gem.GetComponent<RectTransform>();
        rect3.DOAnchorPos3DX(-400f, 0.9f);
    }

    public void PlayerEffectIn()
    {
        effectUI.SetActive(true);
        LobbyButtonsOut();
    }

    public void PlayerEffectOut()
    {
        effectUI.SetActive(false);
        LobbyButtonsIn();
    }

    public void ReturnEffect()
    {
        effectUI.SetActive(true);
        starterUI.SetActive(false);
    }

    public void StarterIn()
    {
        effectUI.SetActive(false);
        starterUI.SetActive(true);
        StarterUISet();
    }

    public void StarterOut()
    {
        starterUI.SetActive(false);
        LobbyButtonsIn();
    }

    IEnumerator StartDOT()
    {
        LobbyButtonsOut();
        fadeout.DOFade(1, 0.5f).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(1.0f);

        LoadingSceneManager.MoveScene("Ingame", false);
    }
}

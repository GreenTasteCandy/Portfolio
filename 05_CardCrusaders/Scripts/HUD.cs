using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
#if UNITY_ANDROID
using GooglePlayGames;
#endif

public enum HUDtype { None = 0, Round, Deck, Money, Text, Gem, Tutorial, Nickname, Boss, Health, choose }
public class HUD : MonoBehaviour
{
    public HUDtype type;
    public int numb;
    private TextMeshProUGUI text;

    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void LateUpdate()
    {
        switch (type)
        {
            case HUDtype.Round:
                text.text = (GameManager.Instance.roundManager.round + 1).ToString(); 
                break;

            case HUDtype.Deck:
                text.text = GameManager.Instance.playerDeck.deck.Count.ToString();
                break;
            
            case HUDtype.Money:
                text.text = string.Format("{0:#,###;0}", GameManager.Instance.roundManager.money);
                break;

            case HUDtype.Gem:
                text.text = string.Format("{0:#,###;0}", GameSetting.instance.gem);
                break;

            case HUDtype.Text:
                text.text = GameSetting.instance.wordName[GameSetting.instance.language][numb];
                break;

            case HUDtype.Tutorial:
                text.text = GameSetting.instance.tutorialString[GameSetting.instance.language][GameManager.Instance.tutorialNum];
                break;

            case HUDtype.Nickname:
                if (GameSetting.instance.isGuest)
                {
                    text.text = "Guest";
                }
                else
                {
#if UNITY_ANDROID
                    text.text = PlayGamesPlatform.Instance.localUser.userName;
#endif
                }
                break;

            case HUDtype.Boss:
                if (GameSetting.instance.language == 0)
                {
                    text.text = string.Format(GameSetting.instance.bossEffects[GameManager.Instance.playerDeck.bossEffects].desc_kr, GameSetting.instance.bossEffects[GameManager.Instance.playerDeck.bossEffects].value);
                }
                else
                {
                    text.text = string.Format(GameSetting.instance.bossEffects[GameManager.Instance.playerDeck.bossEffects].desc_en, GameSetting.instance.bossEffects[GameManager.Instance.playerDeck.bossEffects].value);
                }
                break;

            case HUDtype.Health:
                text.text = string.Format("{0:N0}", GameManager.Instance.playerDeck.health);
                break;
        }
    }
}

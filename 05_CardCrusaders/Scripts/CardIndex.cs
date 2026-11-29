using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardIndex : MonoBehaviour
{
    public int num;
    public Image image;
    public TextMeshProUGUI textName;

    private void LateUpdate()
    {
        image.sprite = GameSetting.instance.sprites[num];
        switch (GameSetting.instance.cardTable[num].rank)
        {
            case CardRank.Normal:
                textName.color = Color.white;
                break;

            case CardRank.Rare:
                textName.color = Color.green;
                break;

            case CardRank.Elite:
                textName.color = Color.blue;
                break;

            case CardRank.Hero:
                textName.color = new Color(1, 0, 1);
                break;

            case CardRank.Immortal:
                textName.color = Color.yellow;
                break;

            case CardRank.Cursed:
                textName.color = Color.red;
                break;

            case CardRank.Special:
                textName.color = Color.cyan;
                break;
        }

        textName.text = GameSetting.instance.cardName[GameSetting.instance.language][num];
    }

    public void SelectCard()
    {
        Lobby.instance.audio.TouchButton();

        Lobby.instance.cardList.isCheck = true;
        Lobby.instance.cardList.num = num;
    }
}

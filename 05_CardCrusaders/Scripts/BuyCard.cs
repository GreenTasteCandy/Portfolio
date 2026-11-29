using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BuyCard : MonoBehaviour
{
    public int num;
    public bool isSell = false;

    public Image icon;
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textPrice;

    public bool isShop;

    private void LateUpdate()
    {
        if (isSell == true)
        {
            icon.sprite = GameManager.Instance.playerDeck.deck[num].sprite;
            int cardNum = GameManager.Instance.playerDeck.deck[num].id;
            textName.text = GameSetting.instance.cardName[GameSetting.instance.language][cardNum];

            switch (GameManager.Instance.playerDeck.deck[num].rank)
            {
                case CardRank.Normal:
                    textName.color = Color.white;
                    textPrice.text = "10";
                    break;

                case CardRank.Rare:
                    textName.color = Color.green;
                    textPrice.text = "24";
                    break;

                case CardRank.Elite:
                    textName.color = new Color(0, 0.5f, 0.9f);
                    textPrice.text = "50";
                    break;

                case CardRank.Hero:
                    textName.color = new Color(1, 0, 1);
                    textPrice.text = "120";
                    break;

                case CardRank.Immortal:
                    textName.color = Color.yellow;
                    textPrice.text = "300";
                    break;

                case CardRank.Cursed:
                    textName.color = Color.red;
                    textPrice.text = "40";
                    break;

                case CardRank.Special:
                    textName.color = Color.cyan;
                    textPrice.text = "0";
                    break;
            }
        }
        else
        {
            icon.sprite = GameManager.Instance.shopManager.cards[num].sprite;
            int cardNum = GameManager.Instance.shopManager.cards[num].id;
            textName.text = GameSetting.instance.cardName[GameSetting.instance.language][cardNum];
            textPrice.text = GameManager.Instance.shopManager.price[num].ToString();

            switch (GameManager.Instance.shopManager.cards[num].rank)
            {
                case CardRank.Normal:
                    textName.color = Color.white;
                    break;

                case CardRank.Rare:
                    textName.color = Color.green;
                    break;

                case CardRank.Elite:
                    textName.color = new Color(0, 0.5f, 0.9f);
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
        }
    }

    public void SetupSlot(int num, bool isShop)
    {
        this.num = num;
        this.isShop = isShop;
        isSell = true;
    }

    public void SellCard()
    {
        GameManager.Instance.audioPlayer.TouchButton();

        GameManager.Instance.shopManager.num = num;
        GameManager.Instance.shopManager.isSell = true;
        GameManager.Instance.shopManager.selectSellSlot = gameObject;

        GameManager.Instance.uiManager.notice.SetActive(true);
        GameManager.Instance.uiManager.notice.GetComponent<Notice>().Setup(GameManager.Instance.playerDeck.deck[num], true, true);
    }

    public void ShopBuyCard()
    {
        GameManager.Instance.audioPlayer.TouchButton();

        GameManager.Instance.shopManager.num = num;
        GameManager.Instance.shopManager.isSell = false;

        GameManager.Instance.uiManager.notice.SetActive(true);
        GameManager.Instance.uiManager.notice.GetComponent<Notice>().Setup(GameManager.Instance.shopManager.cards[num], isShop, false);
    }
}

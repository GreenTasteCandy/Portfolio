using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public int cost = 50;
    public bool isLock = false;
    public bool isSell;
    public int num = -1;

    public GameObject selectSellSlot;

    public Card[] cards = new Card[6];
    public int[] price = new int[6];
    public List<GameObject> list = new List<GameObject>();

    public GameObject deckList;
    public GameObject shopList;
    public GameObject sellSlot;
    public GameObject shopPopup;
    public Image lockicon;
    public Sprite[] locked;
    public TextMeshProUGUI textReroll;

    private bool isList;

    private void Start()
    {
        RerollShop(false);
    }

    private void LateUpdate()
    {
        textReroll.text = cost.ToString();
    }

    public void LockList()
    {
        if (isLock)
        {
            lockicon.gameObject.GetComponent<Outline>().enabled = false;
            lockicon.color = Color.gray;
            lockicon.sprite = locked[1];
            isLock = false;
        }
        else
        {
            lockicon.gameObject.GetComponent<Outline>().enabled = true;
            lockicon.color = Color.yellow;
            lockicon.sprite = locked[0];
            isLock = true;
        }

    }

    public void OpenDeckList(bool isCheck)
    {
        isList = isCheck;

        int deck = GameManager.Instance.playerDeck.deck.Count;

        foreach (GameObject item in list)
        {
            if (deck >= 1)
            {
                if (!item.activeSelf)
                {
                    item.SetActive(true);
                }

                deck--;
            }
        }

        if (deck > 0)
        {
            for (int i = 0; i < deck; i++)
            {
                GameObject slot = Instantiate(sellSlot, shopList.transform);
                list.Add(slot);
            }
        }

        SetupSellSlots(isCheck);

        RectTransform rect = GameManager.Instance.uiManager.shop.GetComponent<RectTransform>();
        rect.DOAnchorPos3DY(-612f, 0.85f);

        RectTransform rect2 = deckList.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DY(0f, 0.85f);
    }

    public void CloseDeckList()
    {
        foreach (GameObject item in list)
        {
            item.SetActive(false);
        }

        if (isList == true)
        {
            RectTransform rect = GameManager.Instance.uiManager.shop.GetComponent<RectTransform>();
            rect.DOAnchorPos3DY(0f, 0.85f);
        }

        RectTransform rect2 = deckList.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DY(-612f, 0.85f);
    }

    public void ExitShop()
    {
        GameManager.Instance.uiManager.notice.SetActive(false);
        GameManager.Instance.uiManager.drawBackground.enabled = false;
        RectTransform rect2 = GameManager.Instance.uiManager.shop.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DY(-612f, 0.85f);
    }

    public void SetupSellSlots(bool isCheck)
    {
        int num = 0;

        foreach (GameObject item in list)
        {
            if (item.activeSelf)
            {
                item.GetComponent<BuyCard>().SetupSlot(num, isCheck);
                num += 1;
            }
        }
    }

    public void BuyOrSell()
    {
        shopPopup.SetActive(false);

        if (isSell)
        {
            SellCard();
        }
        else
        {
            ShopBuyCard();
        }
    }


    public void SellCard()
    {
        if (GameManager.Instance.playerDeck.deck[num].skillNum[0] == 30)
            return;

        switch (GameManager.Instance.playerDeck.deck[num].rank)
        {
            case CardRank.Normal:
                GameManager.Instance.roundManager.money += 10;
                break;

            case CardRank.Rare:
                GameManager.Instance.roundManager.money += 30;
                break;

            case CardRank.Elite:
                GameManager.Instance.roundManager.money += 70;
                break;

            case CardRank.Hero:
                GameManager.Instance.roundManager.money += 160;
                break;

            case CardRank.Immortal:
                GameManager.Instance.roundManager.money += 400;
                break;

            case CardRank.Cursed:
                GameManager.Instance.roundManager.money += 48;
                break;
        }

        GameManager.Instance.playerDeck.deck.RemoveAt(num);

        selectSellSlot.SetActive(false);
        SetupSellSlots(true);
    }

    public void ShopBuyCard()
    {
        if (GameManager.Instance.roundManager.money >= GameManager.Instance.shopManager.price[num])
        {
            GameManager.Instance.roundManager.money -= GameManager.Instance.shopManager.price[num];
        }
        else
        {
            return;
        }

        GameManager.Instance.playerDeck.deck.Add(GameManager.Instance.shopManager.cards[num]);

        while (true)
        {
            int rand = Random.Range(1, GameSetting.instance.cardTable.Count);

            GameManager.Instance.shopManager.cards[num] = new Card(GameSetting.instance.cardTable[rand]);

            if (GameManager.Instance.shopManager.cards[num].rank == CardRank.Special)
            {
                continue;
            }
            else if (GameManager.Instance.shopManager.cards[num].rank == CardRank.Normal)
            {
                GameManager.Instance.shopManager.price[num] = 50;
                break;
            }
            else if (GameManager.Instance.shopManager.cards[num].rank == CardRank.Rare)
            {
                GameManager.Instance.shopManager.price[num] = 150;
                break;
            }
            else if (GameManager.Instance.shopManager.cards[num].rank == CardRank.Elite)
            {
                GameManager.Instance.shopManager.price[num] = 350;
                break;
            }
            else if (GameManager.Instance.shopManager.cards[num].rank == CardRank.Hero)
            {
                if (GameManager.Instance.roundManager.round <= 10)
                {
                    continue;
                }
                GameManager.Instance.shopManager.price[num] = 800;
                break;
            }
            else if (GameManager.Instance.shopManager.cards[num].rank == CardRank.Immortal)
            {
                if (GameManager.Instance.roundManager.round <= 25)
                {
                    continue;
                }
                GameManager.Instance.shopManager.price[num] = 2000;
                break;
            }
            else if (GameManager.Instance.shopManager.cards[num].rank == CardRank.Cursed)
            {
                GameManager.Instance.shopManager.price[num] = 240;
                break;
            }
        }
    }

    public void RerollShop(bool isReroll)
    {
        if (isReroll)
        {
            if (GameManager.Instance.roundManager.money >= cost)
            {
                GameManager.Instance.roundManager.money -= cost;
                cost += 25;
            }
            else
            {
                return;
            }
        }
        else
        {
            cost = 50;
        }

        for (int i = 0; i < 6; i++)
        {
            int cardNum = Random.Range(1, GameSetting.instance.cardTable.Count);

            cards[i] = new Card(GameSetting.instance.cardTable[cardNum]);

            if (cards[i].rank == CardRank.Special)
            {
                i--;
                continue;
            }
            else if (cards[i].rank == CardRank.Normal)
            {
                price[i] = 50;
            }
            else if (cards[i].rank == CardRank.Rare)
            {
                price[i] = 150;
            }
            else if (cards[i].rank == CardRank.Elite)
            {
                price[i] = 350;
            }
            else if (cards[i].rank == CardRank.Hero)
            {
                if (GameManager.Instance.roundManager.round <= 10)
                {
                    i--;
                    continue;
                }

                price[i] = 800;
            }
            else if (cards[i].rank == CardRank.Immortal)
            {
                if (GameManager.Instance.roundManager.round <= 25)
                {
                    i--;
                    continue;
                }

                price[i] = 2000;
            }
            else if (cards[i].rank == CardRank.Cursed)
            {
                price[i] = 240;
            }
        }
    }
}

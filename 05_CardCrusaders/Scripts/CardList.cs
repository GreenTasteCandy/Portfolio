using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.Collections.LowLevel.Unsafe;
using System.Linq;
using DG.Tweening;

public class CardList : MonoBehaviour
{
    public GameObject cardNotice;
    public GameObject buttons;
    public GameObject list;
    public GameObject background;

    public Image noticeSprite;
    public TextMeshProUGUI[] noticeTexts;

    public GameObject cardList;
    public GameObject cardSlot;
    public List<GameObject> noticeList;
    public bool isCheck;
    public int num;
    private void Start()
    {
        NoticeReset();
    }

    public void OpenList()
    {
        background.SetActive(true);

        RectTransform rect = cardNotice.GetComponent<RectTransform>();
        rect.DOAnchorPos3DX(16f, 0.7f);

        RectTransform rect_ = buttons.GetComponent<RectTransform>();
        rect_.DOAnchorPos3DY(-24f, 0.7f);

        RectTransform rect2 = list.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DX(-368f, 0.7f);

        ListCheck(0);
    }

    public void CloseList()
    {
        CloseCardList();
        background.SetActive(false);

        RectTransform rect = cardNotice.GetComponent<RectTransform>();
        rect.DOAnchorPos3DX(-400f, 0.7f);

        RectTransform rect_ = buttons.GetComponent<RectTransform>();
        rect_.DOAnchorPos3DY(200f, 0.7f);

        RectTransform rect2 = list.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DX(1000f, 0.7f);
    }

    public void NoticeReset()
    {
        noticeSprite.color = Color.clear;
        for (int i = 0; i < noticeTexts.Length; i++)
        {
            noticeTexts[i].text = "";
        }
    }

    private void LateUpdate()
    {
        if (isCheck)
        {
            noticeSprite.color = Color.white;
            noticeSprite.sprite = GameSetting.instance.sprites[num];

            noticeTexts[0].text = GameSetting.instance.cardName[GameSetting.instance.language][num];
            noticeTexts[1].text = GameSetting.instance.noticeName[GameSetting.instance.language][num];

            switch (GameSetting.instance.cardTable[num].rank)
            {
                case CardRank.Normal:
                    noticeTexts[2].color = Color.white;
                    noticeTexts[0].color = Color.white;
                    noticeTexts[2].text = "Normal";
                    break;

                case CardRank.Rare:
                    noticeTexts[2].color = Color.green;
                    noticeTexts[0].color = Color.green;
                    noticeTexts[2].text = "Rare";
                    break;

                case CardRank.Elite:
                    noticeTexts[2].color = Color.blue;
                    noticeTexts[0].color = Color.blue;
                    noticeTexts[2].text = "Elite";
                    break;

                case CardRank.Hero:
                    noticeTexts[2].color = new Color(1, 0, 1);
                    noticeTexts[0].color = new Color(1, 0, 1);
                    noticeTexts[2].text = "Hero";
                    break;

                case CardRank.Immortal:
                    noticeTexts[2].color = Color.yellow;
                    noticeTexts[0].color = Color.yellow;
                    noticeTexts[2].text = "Immortal";
                    break;

                case CardRank.Cursed:
                    noticeTexts[2].color = Color.red;
                    noticeTexts[0].color = Color.red;
                    noticeTexts[2].text = "Cursed";
                    break;

                case CardRank.Special:
                    noticeTexts[2].color = Color.cyan;
                    noticeTexts[0].color = Color.cyan;
                    noticeTexts[2].text = "Special";
                    break;
            }

            noticeTexts[3].text = GameSetting.instance.cardTable[num].hp.ToString();
            noticeTexts[4].text = GameSetting.instance.cardTable[num].atk.ToString();
            noticeTexts[5].text = GameSetting.instance.cardTable[num].def.ToString();
            noticeTexts[6].text = GameSetting.instance.cardTable[num].mAtk.ToString();
            noticeTexts[7].text = GameSetting.instance.cardTable[num].mDef.ToString();
        }
        else
        {
            noticeSprite.color = Color.clear;

            for (int i = 0; i < noticeTexts.Length; i++)
            {
                noticeTexts[i].text = "";
            }
        }
    }

    public void OpenCardList(List<Card> list)
    {
        int deck = list.Count;

        foreach (GameObject item in noticeList)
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
                GameObject slot = Instantiate(cardSlot, cardList.transform);
                noticeList.Add(slot);
            }
        }

        int num = 0;

        foreach (GameObject item in noticeList)
        {
            if (item.activeSelf)
            {
                item.GetComponent<CardIndex>().num = list[num].id;
                num += 1;
            }
        }
    }

    public void CloseCardList()
    {
        NoticeReset();
        isCheck = false;

        foreach (GameObject item in noticeList)
        {
            item.SetActive(false);
        }
    }

    public void ListCheck(int num)
    {
        CloseCardList();

        List<Card> list = new List<Card>();

        if (num == 0)
        {
            foreach (Card card in GameSetting.instance.cardTable)
            {
                if (card.id != 0)
                {
                    list.Add(card);
                }
            }

            list = list.OrderBy(x => x.rank).ToList();
        }
        else
        {
            CardRank rank = CardRank.Normal;

            switch (num)
            {
                case 1:
                    rank = CardRank.Normal;
                    break;

                case 2:
                    rank = CardRank.Rare;
                    break;

                case 3:
                    rank = CardRank.Elite;
                    break;

                case 4:
                    rank = CardRank.Hero;
                    break;

                case 5:
                    rank = CardRank.Immortal;
                    break;

                case 6:
                    rank = CardRank.Cursed;
                    break;

                case 7:
                    rank = CardRank.Special;
                    break;
            }

            foreach (Card card in GameSetting.instance.cardTable)
            {
                if (card.rank == rank && card.id != 0)
                {
                    list.Add(card);
                }
            }
        }

        OpenCardList(list);
    }


}

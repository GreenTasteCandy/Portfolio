using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Notice : MonoBehaviour
{
    public TextMeshProUGUI textName;
    public TextMeshProUGUI texthp;
    public TextMeshProUGUI textAtk;
    public TextMeshProUGUI textDef;
    public TextMeshProUGUI textmAtk;
    public TextMeshProUGUI textmDef;
    public TextMeshProUGUI textDocs;
    public TextMeshProUGUI textRank;
    public Image cardSprite;
    public TextMeshProUGUI textButton;
    public GameObject button;

    public bool isShop;
    
    private Card card;
    private bool isSell;

    private void LateUpdate()
    {
        textName.text = GameSetting.instance.cardName[GameSetting.instance.language][card.id];
        textDocs.text = GameSetting.instance.noticeName[GameSetting.instance.language][card.id];

        if (isSell)
        {
            textButton.text = GameSetting.instance.wordName[GameSetting.instance.language][23];
        }
        else
        {
            textButton.text = GameSetting.instance.wordName[GameSetting.instance.language][22];
        }
    }

    public void Setup(Card card, bool isShop, bool isSell)
    {
        button.SetActive(isShop);

        this.card = card;
        this.isSell = isSell;

        textName.text = GameSetting.instance.cardName[GameSetting.instance.language][card.id];
        cardSprite.sprite = card.sprite;

        texthp.text = string.Format("{0:N0}", card.hp);
        textAtk.text = string.Format("{0:N0}", card.atk);
        textDef.text = string.Format("{0:N0}", card.def);
        textmAtk.text = string.Format("{0:N0}", card.mAtk);
        textmDef.text = string.Format("{0:N0}", card.mDef);

        textDocs.text = GameSetting.instance.noticeName[GameSetting.instance.language][card.id];

        if (card.rank == CardRank.Normal)
        {
            textRank.color = Color.white;
            textRank.text = "Normal";
        }
        else if (card.rank == CardRank.Rare)
        {
            textRank.color = Color.green;
            textRank.text = "Rare";
        }
        else if (card.rank == CardRank.Elite)
        {
            textRank.color = new Color(0, 0.5f, 0.9f);
            textRank.text = "Elite";
        }
        else if (card.rank == CardRank.Hero)
        {
            textRank.color = new Color(1, 0, 1);
            textRank.text = "Hero";
        }
        else if (card.rank == CardRank.Immortal)
        {
            textRank.color = Color.yellow;
            textRank.text = "Immortal";
        }
        else if (card.rank == CardRank.Cursed)
        {
            textRank.color = Color.red;
            textRank.text = "Cursed";
        }
        else if (card.rank == CardRank.Special)
        {
            textRank.color = Color.cyan;
            textRank.text = "Special";
        }

        if (isShop)
        {
            if (isSell)
            {
                textButton.text = GameSetting.instance.wordName[GameSetting.instance.language][23];
            }
            else
            {
                textButton.text = GameSetting.instance.wordName[GameSetting.instance.language][22];
            }
        }

        StartCoroutine(ResetPopup());
    }

    IEnumerator ResetPopup()
    {
        StopCoroutine(Popup());

        yield return null;

        StartCoroutine(Popup());
    }
    
    IEnumerator Popup()
    {
        float popupDelay = 0.0f;

        while (popupDelay < 3.0f)
        {
            popupDelay += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        gameObject.SetActive(false);
    }
}

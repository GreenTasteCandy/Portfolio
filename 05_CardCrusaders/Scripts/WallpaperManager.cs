using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WallpaperManager : MonoBehaviour
{
    public GameObject list;
    public GameObject background;

    public Image noticeSprite;
    public TextMeshProUGUI[] noticeTexts;

    public List<GameObject> noticeList;
    public bool isCheck;
    public int num;

    public void OpenList()
    {
        background.SetActive(true);

        RectTransform rect2 = list.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DY(0f, 0.7f);

    }

    public void CloseList()
    {
        background.SetActive(false);

        RectTransform rect2 = list.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DY(1000f, 0.7f);
    }

    public void NoticeReset()
    {
        noticeSprite.color = Color.clear;
        for (int i = 0; i < noticeTexts.Length; i++)
        {
            noticeTexts[i].text = "";
        }
    }

    public void BuyWallpapers()
    {
        if (GameSetting.instance.wallpapers[num] == true)
        {
            GameSetting.instance.wallpaper = num;
        }
        else
        {
            if (GameSetting.instance.gem >= GameSetting.instance.wallpaperTable.wallpapers[num].price)
            {
                GameSetting.instance.wallpaper = num;
                GameSetting.instance.wallpapers[num] = true;
                GameSetting.instance.gem -= GameSetting.instance.wallpaperTable.wallpapers[num].price;

                SaveGame.Ins.SaveCloud();
            }
        }
    }

    private void LateUpdate()
    {
        int num = GameSetting.instance.wallpaperTable.wallpapers[this.num].nameNum;

        noticeSprite.color = Color.white;
        noticeSprite.sprite = GameSetting.instance.sprites[num];

        noticeTexts[0].text = GameSetting.instance.cardName[GameSetting.instance.language][num];

        if (GameSetting.instance.wallpapers[this.num] == true)
        {
            noticeTexts[1].text = "";
            noticeTexts[2].text = GameSetting.instance.wordName[GameSetting.instance.language][35];
        }
        else
        {
            noticeTexts[1].text = GameSetting.instance.wallpaperTable.wallpapers[this.num].price.ToString();
            noticeTexts[2].text = GameSetting.instance.wordName[GameSetting.instance.language][22];
        }
    }

}

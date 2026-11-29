using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// UIManager는 인게임 내 ui들의 설정,선언,표시 등을 담당하는 클래스 입니다
/// </summary>
public class UIManager : MonoBehaviour
{
    public GameObject playerStatus;
    public GameObject gameStatus;
    public GameObject enemyStatus;

    [Header("# Player Status")]
    public TextMeshProUGUI textRound;
    public TextMeshProUGUI textMoney;
    public TextMeshProUGUI textDeck;

    public Slider playerHPbar;
    public TextMeshProUGUI texthp;
    public TextMeshProUGUI textAtk;
    public TextMeshProUGUI textDef;
    public TextMeshProUGUI textMatk;
    public TextMeshProUGUI textMdef;

    [Header("# Enemy Status")]
    public Slider enemyHPbar;
    public TextMeshProUGUI textEnemyName;
    public TextMeshProUGUI textEnemyhp;
    public TextMeshProUGUI textEnemyAtk;
    public TextMeshProUGUI textEnemyDef;
    public TextMeshProUGUI textEnemyMatk;
    public TextMeshProUGUI textEnemyMdef;
    public Image enemyImage;

    [Header("# Game Event")]
    public Image drawBackground;
    public Image backgroundUI;
    public Sprite[] backgrounds;
    public GameObject drawCard;
    public GameObject shop;
    public GameObject startButton;
    public GameObject endButton;
    public GameObject flipButton;
    public GameObject notice;
    public GameObject notice2;

    [Header("# Notice")]
    public Image wallpapers;
    public GameObject bossEffectDesc;
    public GameObject result;
    public Image resultLabel;
    public GameObject gameover;
    public GameObject gameclear;
    public GameObject buttons;

    public bool isCheck = true;

    private void LateUpdate()
    {
        if (isCheck)
        {
            int num = GameSetting.instance.wallpaperTable.wallpapers[GameSetting.instance.wallpaper].nameNum;
            wallpapers.sprite = GameSetting.instance.sprites[num];

            texthp.text = string.Format("{0:N0}", GameManager.Instance.playerDeck.player.hp);
            textAtk.text = string.Format("{0:N0}", GameManager.Instance.playerDeck.player.atk);
            textDef.text = string.Format("{0:N0}", GameManager.Instance.playerDeck.player.def);
            textMatk.text = string.Format("{0:N0}", GameManager.Instance.playerDeck.player.mAtk);
            textMdef.text = string.Format("{0:N0}", GameManager.Instance.playerDeck.player.mDef);

            enemyImage.sprite = GameManager.Instance.roundManager.enemy.sprite;
            int enemyNum = GameManager.Instance.roundManager.enemy.id;
            textEnemyName.text = GameSetting.instance.monsterName[GameSetting.instance.language][enemyNum];
            
            textEnemyhp.text = string.Format("{0:N0}", GameManager.Instance.roundManager.enemy.hp);
            textEnemyAtk.text = string.Format("{0:N0}", GameManager.Instance.roundManager.enemy.atk);
            textEnemyDef.text = string.Format("{0:N0}", GameManager.Instance.roundManager.enemy.def);
            textEnemyMatk.text = string.Format("{0:N0}", GameManager.Instance.roundManager.enemy.mAtk);
            textEnemyMdef.text = string.Format("{0:N0}", GameManager.Instance.roundManager.enemy.mDef);
        }
    }
}

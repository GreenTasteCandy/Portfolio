using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// RoundManager는 라운드가 돌아갈 때 카드 뽑기, 획득, 선택지 등을 담당하는 클래스 입니다
/// </summary>
public class RoundManager : MonoBehaviour
{
    public int round;
    public int battle;
    public int money = 50;
    public int plusReward = 0;
    public bool isStale = true;

    public Card enemy;
    public Card enemyGrow;

    public int[] drawPercent = new int[6];
    public Card[] drawCard = new Card[3];
    public int delectCard = 0;

    public TextMeshProUGUI[] textResult;

    private List<int> cardDraw = new List<int>();
    private List<Card> drawNormal = new List<Card>();
    private List<Card> drawRare = new List<Card>();
    private List<Card> drawElite = new List<Card>();
    private List<Card> drawHero = new List<Card>();
    private List<Card> drawImmortal = new List<Card>();
    private List<Card> drawCursed = new List<Card>();
    private List<Card> drawSpecial = new List<Card>();

    public int isStart = 3;

    public GameObject battleNotice;
    public TextMeshProUGUI textNotice;
    public Image[] cardImages;
    public TextMeshProUGUI[] cardNames;
    public TextMeshProUGUI[] cardNotices;

    [System.Serializable]
    public struct StatusUI
    {
        public TextMeshProUGUI cardHP;
        public TextMeshProUGUI cardAtk;
        public TextMeshProUGUI cardDef;
        public TextMeshProUGUI cardMatk;
        public TextMeshProUGUI cardMdef;
        public TextMeshProUGUI cardRank;
    }

    public StatusUI[] cardStatus;

    public List<Card> DrawNormal => drawNormal;
    public List<Card> DrawRare => drawRare;
    public List<Card> DrawElite => drawElite;
    public List<Card> DrawHero => drawHero;
    public List<Card> DrawImmortal => drawImmortal;
    public List<Card> DrawCursed => drawCursed;
    public List<Card> DrawSpecial => drawSpecial;


    private void Start()
    {
        SetDrawCard();
        SetPercent();
        SetEnemy();
        
        if (GameSetting.instance.isTutorial == false)
        {
            isStart = 0;
        }
        else
        {
            isStart = 0;

            if (GameSetting.instance.rune == 0)
            {
                isStart = 3;
            }

            if (GameSetting.instance.playerEffect == 3)
            {
                isStart += (int)GameSetting.instance.playerEffectValue[GameSetting.instance.playerEffect];
            }

            if (isStart > 0)
            {
                isStart -= 1;

                GameManager.Instance.uiManager.drawBackground.enabled = true;
                RectTransform rect5 = GameManager.Instance.uiManager.drawCard.GetComponent<RectTransform>();
                rect5.DOAnchorPos3DY(0f, 0.85f);
            }
        }
    }

    public void SetPercent()
    {
        plusReward = 0;

        drawPercent[0] = GameSetting.instance.percentTable[round].drawNormal;
        drawPercent[1] = GameSetting.instance.percentTable[round].drawRare;
        drawPercent[2] = GameSetting.instance.percentTable[round].drawElite;
        drawPercent[3] = GameSetting.instance.percentTable[round].drawHero;
        drawPercent[4] = GameSetting.instance.percentTable[round].drawImmortal;
        drawPercent[5] = GameSetting.instance.percentTable[round].drawCursed;

        delectCard = GameSetting.instance.percentTable[round].delectCard;

        cardDraw = new List<int>();
        drawCard = new Card[3];

        for (int i = 0; i < drawPercent.Length; i++)
        {
            for (int j = 0; j < drawPercent[i]; j++)
            {
                cardDraw.Add(i);
            }
        }

        for (int i = 0; i < 3; i++)
        {
            int rand = Random.Range(0, 100);

            if (cardDraw[rand] == 0)
            {
                int rand_ = Random.Range(0, drawNormal.Count);
                Card card = drawNormal[rand_];
                drawCard[i] = new Card(card);

                cardNames[i].color = Color.white;
                cardStatus[i].cardRank.color = Color.white;
                cardStatus[i].cardRank.text = "Normal";

            }
            else if (cardDraw[rand] == 1)
            {
                int rand_ = Random.Range(0, drawRare.Count);
                Card card = drawRare[rand_];
                drawCard[i] = new Card(card);

                cardNames[i].color = Color.green;
                cardStatus[i].cardRank.color = Color.green;
                cardStatus[i].cardRank.text = "Rare";

            }
            else if (cardDraw[rand] == 2)
            {
                int rand_ = Random.Range(0, drawElite.Count);
                Card card = drawElite[rand_];
                drawCard[i] = new Card(card);

                cardNames[i].color = new Color(0, 0.5f, 0.9f);
                cardStatus[i].cardRank.color = new Color(0, 0.5f, 0.9f);
                cardStatus[i].cardRank.text = "Elite";

            }
            else if (cardDraw[rand] == 3)
            {
                int rand_ = Random.Range(0, drawHero.Count);
                Card card = drawHero[rand_];
                drawCard[i] = new Card(card);

                cardNames[i].color = new Color(1, 0, 1);
                cardStatus[i].cardRank.color = new Color(1, 0, 1);
                cardStatus[i].cardRank.text = "Hero";

            }
            else if (cardDraw[rand] == 4)
            {
                int rand_ = Random.Range(0, drawImmortal.Count);
                Card card = drawImmortal[rand_];
                drawCard[i] = new Card(card);

                cardNames[i].color = Color.yellow;
                cardStatus[i].cardRank.color = Color.yellow;
                cardStatus[i].cardRank.text = "Immortal";

            }
            else if (cardDraw[rand] == 5)
            {
                int rand_ = Random.Range(0, drawCursed.Count);
                Card card = drawCursed[rand_];
                drawCard[i] = new Card(card);

                cardNames[i].color = Color.red;
                cardStatus[i].cardRank.color = Color.red;
                cardStatus[i].cardRank.text = "Cursed";

            }

        }
    }

    private void LateUpdate()
    {
        for (int i = 0; i < 3; i++)
        {
            cardImages[i].sprite = drawCard[i].sprite;
            cardNames[i].text = GameSetting.instance.cardName[GameSetting.instance.language][drawCard[i].id];
            cardNotices[i].text = GameSetting.instance.noticeName[GameSetting.instance.language][drawCard[i].id];

            cardStatus[i].cardHP.text = drawCard[i].hp.ToString();
            cardStatus[i].cardAtk.text = drawCard[i].atk.ToString();
            cardStatus[i].cardDef.text = drawCard[i].def.ToString();
            cardStatus[i].cardMatk.text = drawCard[i].mAtk.ToString();
            cardStatus[i].cardMdef.text = drawCard[i].mDef.ToString();
        }
    }

    public IEnumerator SetEnemyDelay()
    {
        yield return new WaitForSeconds(1.1f);

        GrowEnemyStatus();

        yield return null;

        SetEnemy();
    }

    /// <summary>
    /// 적 몬스터의 능력치를 라운드 시작마다 증가시키는 메소드
    /// </summary>
    private void GrowEnemyStatus()
    {
        int statUp = Random.Range(0, 5);

        enemyGrow.hp += Random.Range(3, 7);
        enemyGrow.atk += Random.Range(1, 4);
        enemyGrow.def += Random.Range(1, 4);
        enemyGrow.mAtk += Random.Range(1, 4);
        enemyGrow.mDef += Random.Range(1, 4);

        if (statUp == 0)
        {
            enemyGrow.hp += Random.Range(round + 1, (round + 1) * 2) * 2;
        }
        else if (statUp == 1)
        {
            enemyGrow.atk += Random.Range(round + 1, (round + 1) * 2);
        }
        else if (statUp == 2)
        {
            enemyGrow.def += Random.Range(round + 1, (round + 1) * 2);
        }
        else if (statUp == 3)
        {
            enemyGrow.mAtk += Random.Range(round + 1, (round + 1) * 2);
        }
        else if (statUp == 4)
        {
            enemyGrow.mDef += Random.Range(round + 1, (round + 1) * 2);
        }
    }

    /// <summary>
    /// 등장하는 적 몬스터를 등장 라운드에 맞게 설정하는 메소드
    /// </summary>
    public void SetEnemy()
    {
        int roundCheck = round / 10;
        int rand = 0;

        if (round == 49)
        {
            rand = Random.Range(50, 55);
        }
        else
        {
            if (roundCheck == 0)
            {
                rand = Random.Range(0, 10);
            }
            else if (roundCheck == 1)
            {
                rand = Random.Range(10, 20);
            }
            else if (roundCheck == 2)
            {
                rand = Random.Range(20, 30);
            }
            else if (roundCheck == 3)
            {
                rand = Random.Range(30, 40);
            }
            else if (roundCheck == 4)
            {
                rand = Random.Range(40, 50);
            }
        }

        enemy = new Card(GameSetting.instance.enemyTable[rand]);

        if (enemy.rank == CardRank.Normal)
        {
            GameManager.Instance.uiManager.textEnemyName.color = Color.white;
        }
        else if (enemy.rank == CardRank.Rare)
        {
            GameManager.Instance.uiManager.textEnemyName.color = Color.green;
        }
        else if (enemy.rank == CardRank.Elite)
        {
            GameManager.Instance.uiManager.textEnemyName.color = new Color(0, 0.5f, 0.9f);
        }
        else if (enemy.rank == CardRank.Hero)
        {
            GameManager.Instance.uiManager.textEnemyName.color = new Color(1, 0, 1);
        }
        else if (enemy.rank == CardRank.Immortal)
        {
            GameManager.Instance.uiManager.textEnemyName.color = Color.yellow;
        }
        else if (enemy.rank == CardRank.Special)
        {
            GameManager.Instance.uiManager.textEnemyName.color = Color.gray;
        }

        GameManager.Instance.uiManager.playerHPbar.value = 1f;
        GameManager.Instance.uiManager.enemyHPbar.value = 1f;

        enemy.id = rand;
        enemy.sprite = GameSetting.instance.monsters[rand];
        enemy.hp += enemyGrow.hp;
        enemy.atk += enemyGrow.atk;
        enemy.def += enemyGrow.def;
        enemy.mAtk += enemyGrow.mAtk;
        enemy.mDef += enemyGrow.mDef;
    }

    public void SetDrawCard()
    {
        drawNormal = new List<Card>();
        drawRare = new List<Card>();
        drawElite = new List<Card>();
        drawHero = new List<Card>();
        drawImmortal = new List<Card>();
        drawCursed = new List<Card>();
        drawSpecial = new List<Card>();

        for (int i = 0; i < GameSetting.instance.cardTable.Count; i++)
        {
            Card card = new Card(GameSetting.instance.cardTable[i]);

            if (GameSetting.instance.cardTable[i].rank == CardRank.Normal)
            {
                drawNormal.Add(card);
            }

            else if (GameSetting.instance.cardTable[i].rank == CardRank.Rare)
            {
                drawRare.Add(card);
            }

            else if (GameSetting.instance.cardTable[i].rank == CardRank.Elite)
            {
                drawElite.Add(card);
            }

            else if (GameSetting.instance.cardTable[i].rank == CardRank.Hero)
            {
                drawHero.Add(card);
            }

            else if (GameSetting.instance.cardTable[i].rank == CardRank.Immortal)
            {
                drawImmortal.Add(card);
            }

            else if (GameSetting.instance.cardTable[i].rank == CardRank.Cursed)
            {
                drawCursed.Add(card);
            }

            else if (GameSetting.instance.cardTable[i].rank == CardRank.Special)
            {
                drawSpecial.Add(card);
            }
        }
    }

    public void SelectCard(int num)
    {
        if (GameSetting.instance.isTutorial == false)
        {
            if (GameManager.Instance.tutorialNum == 23)
                GameManager.Instance.tutorialUI.SetActive(true);
        }

        GameSetting.instance.records[2] += 1;
        if (GameSetting.instance.records[2] >= 1000)
        {
#if UNITY_ANDROID
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_endless_collection);
#endif
        }
        
        GameManager.Instance.playerDeck.deck.Add(drawCard[num]);
        RectTransform rect5 = GameManager.Instance.uiManager.drawCard.GetComponent<RectTransform>();
        rect5.DOAnchorPos3DY(612f, 0.85f);

        //rect5.DOScale(Vector3.zero, 0.85f);

        if (isStart >= 1)
        {
            StartCoroutine(StartDraw());
        }
        else if (isStart == 0)
        {
            if (GameSetting.instance.isTutorial == false)
            {
                RectTransform rect2 = GameManager.Instance.uiManager.shop.GetComponent<RectTransform>();
                rect2.DOAnchorPos3DY(0f, 0.85f);

                if (GameManager.Instance.shopManager.isLock == false)
                {
                    GameManager.Instance.shopManager.RerollShop(false);
                }
            }
            else
            {
                int choice = Random.Range(0, 100);

                if (choice <= GameManager.Instance.choiceManager.choicePercent)
                {
                    List<int> list = new List<int>();

                    for (int i = 0; i < GameSetting.instance.chooseTable.Count; i++)
                    {
                        list.Add(i);
                    }

                    int check = Random.Range(0, list.Count);
                    GameManager.Instance.choiceManager.choose1 = list[check];
                    list.RemoveAt(check);

                    check = Random.Range(0, list.Count);
                    GameManager.Instance.choiceManager.choose2 = list[check];

                    GameManager.Instance.choiceManager.choiceUI.SetActive(true);
                }
                else
                {
                    GameManager.Instance.choiceManager.choicePercent += Random.Range(5, 11);

                    RectTransform rect2 = GameManager.Instance.uiManager.shop.GetComponent<RectTransform>();
                    rect2.DOAnchorPos3DY(0f, 0.85f);

                    if (GameManager.Instance.shopManager.isLock == false)
                    {
                        GameManager.Instance.shopManager.RerollShop(false);
                    }
                }
            }
        }
    }

    public void FightBattle()
    {
        battle = 0;

        float dmg = enemy.atk - GameManager.Instance.playerDeck.player.def;
        float mDmg = enemy.mAtk - GameManager.Instance.playerDeck.player.mDef;

        float enemyDmg = GameManager.Instance.playerDeck.player.atk - enemy.def;
        float enemyMdmg = GameManager.Instance.playerDeck.player.mAtk - enemy.mDef;

        if (dmg < 0)
            dmg = 0;

        if (mDmg < 0)
            mDmg = 0;

        if (enemyDmg < 0)
            enemyDmg = 0;

        if (enemyMdmg < 0)
            enemyMdmg = 0;

        float playerHP = GameManager.Instance.playerDeck.player.hp - (dmg + mDmg) ;
        float enemyHP = enemy.hp - (enemyDmg + enemyMdmg);

        textResult[0].text = string.Format("{0:N0}", playerHP);
        textResult[1].text = string.Format("{0:N0}", enemyDmg);
        textResult[2].text = string.Format("{0:N0}", enemyMdmg);

        textResult[3].text = string.Format("{0:N0}", enemyHP);
        textResult[4].text = string.Format("{0:N0}", dmg);
        textResult[5].text = string.Format("{0:N0}", mDmg);

        if (playerHP <= 0 && enemyHP <= 0) //둘다 0일경우(교착)
        {
            if ((dmg + mDmg) < (enemyDmg + enemyMdmg))
            {
                Debug.Log("결과 : 제압");
                battle = 3;
                isStart = 0;
            }
            else
            {
                isStale = false;
                Debug.Log("결과 : 교착 1번");
                battle = 0;
                isStart = 0;
            }
        }
        else //아닐경우
        {
            if (playerHP <= 0 && enemyHP > 0) //패배시
            {
                battle = 1;
                GameManager.Instance.playerDeck.health -= 1;

                for (int i = GameManager.Instance.roundManager.delectCard; i > 0; i--)
                {
                    int rand = Random.Range(0, GameManager.Instance.playerDeck.deck.Count);

                    GameManager.Instance.playerDeck.deck.RemoveAt(rand);

                    if (GameManager.Instance.playerDeck.deck.Count == 0)
                    {
                        break;
                    }
                }

                Debug.Log("결과 : 패배");

                isStart = 2;
            }
            else if (playerHP > 0 && enemyHP <= 0) //승리시
            {
                GrowEnemyStatus();

                money += plusReward + (round * 15);

                battle = 2;
                isStart = 0;
            }
            else //교착
            {
                if ((dmg + mDmg) < (enemyDmg + enemyMdmg))
                {
                    Debug.Log("결과 : 제압");
                    battle = 3;
                    isStart = 0;
                }
                else
                {
                    isStale = false;
                    Debug.Log("결과 : 교착 2번");
                    battle = 0;
                    isStart = 0;
                }
            }

        }

        BattleNotice();

        money += (50 + round); //라운드 보상

        if (money <= 0)
            money = 0;
    }

    void BattleNotice()
    {
        if (battle == 0)
        {
            textNotice.color = Color.white;
            if (round >= 49)
            {
                textNotice.text = GameSetting.instance.wordName[GameSetting.instance.language][37];
            }
            else
            {
                textNotice.text = GameSetting.instance.wordName[GameSetting.instance.language][10];
            }

            GameManager.Instance.audioPlayer.bgsPlayer.clip = AudioManager.instance.bgsList[2];
            GameManager.Instance.audioPlayer.bgsPlayer.Play();
        }
        else if (battle == 1)
        {
            textNotice.color = Color.gray;
            textNotice.text = GameSetting.instance.wordName[GameSetting.instance.language][11];

            GameManager.Instance.audioPlayer.bgsPlayer.clip = AudioManager.instance.bgsList[1];
            GameManager.Instance.audioPlayer.bgsPlayer.Play();
        }
        else if (battle == 2)
        {
            textNotice.color = Color.cyan;
            if (round >= 49)
            {
                textNotice.text = GameSetting.instance.wordName[GameSetting.instance.language][38];
            }
            else
            {
                textNotice.text = GameSetting.instance.wordName[GameSetting.instance.language][12];
            }

            GameManager.Instance.audioPlayer.bgsPlayer.clip = AudioManager.instance.bgsList[0];
            GameManager.Instance.audioPlayer.bgsPlayer.Play();
        }
        else if (battle == 3)
        {
            textNotice.color = new Color(0, 0.5f, 0.9f);
            if (round >= 49)
            {
                textNotice.text = GameSetting.instance.wordName[GameSetting.instance.language][38];
            }
            else
            {
                textNotice.text = GameSetting.instance.wordName[GameSetting.instance.language][13];
            }

            GameManager.Instance.audioPlayer.bgsPlayer.clip = AudioManager.instance.bgsList[2];
            GameManager.Instance.audioPlayer.bgsPlayer.Play();
        }

        RectTransform rect = battleNotice.GetComponent<RectTransform>();
        rect.DOAnchorPos3DY(-100f, 0.5f);

    }

    public void ResultClose()
    {
        if (GameSetting.instance.isTutorial == false)
        {
            if (GameManager.Instance.tutorialNum == 21)
                GameManager.Instance.tutorialUI.SetActive(true);
        }

        RectTransform rect = battleNotice.GetComponent<RectTransform>();
        rect.DOAnchorPos3DY(500f, 0.75f);

        RectTransform rect2 = GameManager.Instance.uiManager.endButton.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DX(0, 1f);

        if (GameManager.Instance.playerDeck.health <= 0)
        {
#if UNITY_ANDROID
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_so_thats_defeat);
#endif

            GameSetting.instance.gem += (round + 1);

            Image image = GameManager.Instance.uiManager.result.GetComponent<Image>();
            image.enabled = true;

            RectTransform rect3 = GameManager.Instance.uiManager.gameover.GetComponent<RectTransform>();
            rect3.DOAnchorPos3DY(-64f, 1.5f).SetEase(Ease.OutBounce);

            RectTransform rect_ = GameManager.Instance.uiManager.buttons.GetComponent<RectTransform>();
            rect_.DOAnchorPos3DY(32f, 2f);
        }

        if (round >= 49)
        {
            Image image = GameManager.Instance.uiManager.result.GetComponent<Image>();
            image.enabled = true;

            if (battle >= 2)
            {
#if UNITY_ANDROID
                GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_a_heros_first_step);
#endif
                GameSetting.instance.gem += (round + 51);

                RectTransform rect3 = GameManager.Instance.uiManager.gameclear.GetComponent<RectTransform>();
                rect3.DOAnchorPos3DY(-64f, 1.5f);
            }
            else
            {
#if UNITY_ANDROID
                GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_so_thats_defeat);
#endif
                GameSetting.instance.records[1] += 1;

                GameSetting.instance.gem += (round + 1);

                RectTransform rect3 = GameManager.Instance.uiManager.gameover.GetComponent<RectTransform>();
                rect3.DOAnchorPos3DY(-64f, 1.5f).SetEase(Ease.OutBounce);
            }

            AchieveCheck();
            RectTransform rect_ = GameManager.Instance.uiManager.buttons.GetComponent<RectTransform>();
            rect_.DOAnchorPos3DY(32f, 2f);
        }
    }

    public void CardDraw()
    {
        StartCoroutine(StartDraw());
    }

    IEnumerator StartDraw()
    {
        GameManager.Instance.audioPlayer.PlayBGS(3);

        isStart -= 1;
        GameManager.Instance.uiManager.drawBackground.enabled = true;
        yield return new WaitForSeconds(0.85f);

        SetPercent();

        RectTransform rect = GameManager.Instance.uiManager.drawCard.GetComponent<RectTransform>();
        rect.DOAnchorPos3DY(0f, 0.85f);
        //rect.DOScale(Vector3.one, 1.2f);

    }

    void AchieveCheck()
    {
#if UNITY_ANDROID
        if (GameSetting.instance.records[1] >= 10)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_novice_adventurer);
        }
        else if (GameSetting.instance.records[1] >= 100)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_skilled_explorer);
        }
        else if (GameSetting.instance.records[1] >= 1000)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_battlefield_veteran);
        }
        else if (GameSetting.instance.records[1] >= 10000)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_golden_spirit);
        }
        else if (GameSetting.instance.records[1] >= 100000)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_dark_determination);
        }

        if (isStale == true)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_perfectionist);
        }

        int megitech = 0;
        int guild = 0;
        int orc = 0;
        int knight = 0;
        int slime = 0;
        int pirate = 0;
        int bone = 0;
        int cursed = 0;

        foreach (Card card in GameManager.Instance.playerDeck.deck)
        {
            if (card.name.Contains("마공학"))
            {
                megitech += 1;
            }

            if (card.name.Contains("길드"))
            {
                guild += 1;
            }

            if (card.name.Contains("오크"))
            {
                orc += 1;
            }

            if (card.name.Contains("슬라임"))
            {
                slime += 1;
            }

            if (card.name.Contains("해적"))
            {
                pirate += 1;
            }

            if (card.name.Contains("본 드래곤"))
            {
                bone += 1;
            }

            if (card.rank == CardRank.Cursed)
            {
                cursed += 1;
            }
        }

        if (GameManager.Instance.playerDeck.deck.Count <= 10)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_restrained_power);
        }

        if (megitech >= 15)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_magitech_engineer);
        }

        if (guild >= 15)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_guild_master);
        }

        if (orc >= 15)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_waaagh);
        }

        if (knight >= 15)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_guardian_of_light);
        }

        if (slime >= 20)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_slime_scramble);
        }

        if (pirate >= 12)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_ahoy);
        }

        if (bone >= 10)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_graveyard);
        }

        if (cursed >= 20)
        {
            GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_cursed_one);
        }
#endif
    }

}

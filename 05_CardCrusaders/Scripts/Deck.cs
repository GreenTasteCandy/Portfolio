using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;

/// <summary>
/// Deck은 플레이어가 보유한 카드들을 관리하고 관련 시스템을 동작시키는 클래스 입니다
/// </summary>
public class Deck : MonoBehaviour
{
    public List<Card> deck;
    public List<Card> fieldCard;
    public GameObject[] fields;

    public Card player;

    public Sprite cardBack;
    public Sprite cardFront;

    public int health = 5;
    public int activeCard = 0;
    public int checkCard = 0;
    public int bossEffects = 0;

    private bool roundEnd;
    private bool isBattle = false;

    private void Start()
    {
        if (GameSetting.instance.isTutorial == false)
        {
            deck.Add(GameSetting.instance.cardTable[29]);
            deck.Add(GameSetting.instance.cardTable[30]);
            deck.Add(GameSetting.instance.cardTable[31]);
        }

        for (int i = 0; i < 5; i++)
        {
            int num = GameSetting.instance.rune;
            int card = GameSetting.instance.runeTable[num].value[i];

            Card card_ = new Card(GameSetting.instance.cardTable[card]);

            if (card != 0)
            {
                deck.Add(card_);
            }
        }
    }

    /// <summary>
    /// 라운드가 시작되었을 때 필드에 카드를 배치하고 효과를 발동시키는 메소드입니다.
    /// </summary>
    public void StartRound()
    {
        if (GameSetting.instance.isTutorial == false)
        {
            if (GameManager.Instance.tutorialNum == 4)
                GameManager.Instance.tutorialUI.SetActive(true);
        }

        GameManager.Instance.uiManager.enemyHPbar.value = 1f;
        GameManager.Instance.uiManager.playerHPbar.value = 1f;

        isBattle = false;
        player = new Card(0, 0, 0, 0, 0, 0);
        activeCard = 0;

        if (roundEnd == false)
        {
            fieldCard = new List<Card>();
            List<Card> cards = new List<Card>();
            List<int> cardNum = new List<int>();

            for (int j = 0; j < deck.Count; j++)
            {
                cards.Add(new Card(deck[j]));
                cardNum.Add(j);
            }

            if (cards.Count <= 24)
            {
                for (int j = cards.Count; j < 25; j++)
                {
                    cards.Add(new Card(GameSetting.instance.cardTable[0]));
                    cardNum.Add(-1);
                }
            }

            for (int i = 0; i < 25; i++)
            {
                int rand = cards.Count == 1 ? 0 : Random.Range(0, cards.Count);
                Card draw = cards[rand];
                fieldCard.Add(draw);

                if (fieldCard[i].id != 0)
                {
                    fields[i].GetComponent<CardDOT>().FlipCards(fieldCard[i], roundEnd, cardNum[rand], i);
                }

                cardNum.RemoveAt(rand);
                cards.RemoveAt(rand);
            }

            StartCoroutine(StartSkill());

            RectTransform rect2 = GameManager.Instance.uiManager.flipButton.GetComponent<RectTransform>();
            rect2.DOAnchorPos3DY(-132, 1f);

            roundEnd = true;
        }
    }

    /// <summary>
    /// 전투 시작 시 실행되는 UI 및 설정들을 담당하는 코루틴
    /// </summary>
    /// <returns></returns>
    IEnumerator TweenStartRound()
    {
        if ((GameManager.Instance.roundManager.round + 1) % 5 != 0)
        {
            yield return null;

            player.hp = deck.Count * 100;

            for (int i = 0; i < fieldCard.Count; i++)
            {
                player.hp += fieldCard[i].hp;
                player.atk += fieldCard[i].atk;
                player.def += fieldCard[i].def;
                player.mAtk += fieldCard[i].mAtk;
                player.mDef += fieldCard[i].mDef;
            }

            PlayerEffect();
        }

        yield return null;

        Tween[] tween = new Tween[3];

        RectTransform rect3 = GameManager.Instance.uiManager.enemyStatus.GetComponent<RectTransform>();
        tween[1] = rect3.DOAnchorPos3DX(224, 1f);

        RectTransform rect_ = GameManager.Instance.uiManager.playerStatus.GetComponent<RectTransform>();
        tween[2] = rect_.DOAnchorPos3DX(224, 1f);

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < tween.Length; i++)
        {
            tween[i].Kill();
        }
    }

    /// <summary>
    /// 전투 종료 시 실행되는 기능 및 코루틴을 실행시키는 메소드
    /// </summary>
    public void EndRound()
    {
        if (roundEnd == true)
        {
            if (GameSetting.instance.isTutorial == false)
            {
                if (GameManager.Instance.tutorialNum == 22)
                    GameManager.Instance.tutorialUI.SetActive(true);
            }

            GameManager.Instance.uiManager.isCheck = true;
            GameManager.Instance.roundManager.round += 1;

            if (GameManager.Instance.roundManager.round == 10)
            {
                GameManager.Instance.uiManager.backgroundUI.sprite = GameManager.Instance.uiManager.backgrounds[1];
                GameManager.Instance.audioPlayer.PlayBGM(2);
            }
            else if (GameManager.Instance.roundManager.round == 20)
            {
                GameManager.Instance.uiManager.backgroundUI.sprite = GameManager.Instance.uiManager.backgrounds[2];
                GameManager.Instance.audioPlayer.PlayBGM(3);
            }
            else if (GameManager.Instance.roundManager.round == 30)
            {
                GameManager.Instance.uiManager.backgroundUI.sprite = GameManager.Instance.uiManager.backgrounds[3];
                GameManager.Instance.audioPlayer.PlayBGM(4);
            }
            else if (GameManager.Instance.roundManager.round == 40)
            {
                GameManager.Instance.uiManager.backgroundUI.sprite = GameManager.Instance.uiManager.backgrounds[4];
                GameManager.Instance.audioPlayer.PlayBGM(5);
            }
            else if (GameManager.Instance.roundManager.round == 49)
            {
                GameManager.Instance.uiManager.backgroundUI.sprite = GameManager.Instance.uiManager.backgrounds[5];
            }

            for (int i = 0; i < 25; i++)
            {
                fields[i].GetComponent<CardDOT>().FlipCards(GameSetting.instance.cardTable[0], roundEnd, 0, 0);
            }

            int num = bossEffects - 1 > 0 ? bossEffects - 1 : 0;
            GameManager.Instance.particleManager.bossEffect[num].Stop();

            StartCoroutine(TweenEndRound());

            roundEnd = false;
        }
    }

    /// <summary>
    /// 전투 종료 시 UI들을 처리하는 코루틴
    /// </summary>
    /// <returns></returns>
    IEnumerator TweenEndRound()
    {
        Tween[] tween = new Tween[5];

        RectTransform rect = GameManager.Instance.uiManager.playerStatus.GetComponent<RectTransform>();
        tween[0] = rect.DOAnchorPos3DX(1000, 1f);

        RectTransform rect2 = GameManager.Instance.uiManager.flipButton.GetComponent<RectTransform>();
        tween[1] = rect2.DOAnchorPos3DY(16, 1f);

        RectTransform rect3 = GameManager.Instance.uiManager.enemyStatus.GetComponent<RectTransform>();
        tween[2] = rect3.DOAnchorPos3DX(1000, 1f);

        RectTransform rect4 = GameManager.Instance.uiManager.endButton.GetComponent<RectTransform>();
        tween[3] = rect4.DOAnchorPos3DX(800, 1f);

        GameManager.Instance.uiManager.notice.SetActive(false);
        GameManager.Instance.roundManager.StartCoroutine(GameManager.Instance.roundManager.SetEnemyDelay());
        GameManager.Instance.roundManager.SetPercent();

        GameManager.Instance.shopManager.isSell = true;
        GameManager.Instance.uiManager.drawBackground.enabled = true;
        RectTransform rect5 = GameManager.Instance.uiManager.drawCard.GetComponent<RectTransform>();
        tween[4] = rect5.DOAnchorPos3DY(0f, 0.85f);

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < tween.Length; i++)
        {
            tween[i].Kill();
        }
    }

    public void ActiveCardSkill()
    {
        StartCoroutine(StartSkill());
    }

    /// <summary>
    /// 전투 시 카드의 효과를 발동시키는 코루틴
    /// </summary>
    /// <returns></returns>
    IEnumerator StartSkill()
    {
        yield return new WaitForSeconds(0.4f);

        // 1. GetComponent 호출 최소화 (캐싱)
        List<CardSystem> fieldSystems = new List<CardSystem>(fields.Length);
        for (int i = 0; i < fields.Length; i++)
        {
            CardSystem system = fields[i].GetComponent<CardSystem>();
            if (system != null)
                fieldSystems.Add(system);
        }

        List<SkillList> cards = new List<SkillList>();
        bool isLocked = false;

        // 2. GameSetting.instance.skillTable 접근 최소화
        Dictionary<int, SkillType> skillCache = new Dictionary<int, SkillType>();

        for (int i = 0; i < fieldSystems.Count; i++)
        {
            int numb = fieldSystems[i].fieldNum;
            if (numb == -1)
                continue;

            for (int j = 0; j < 3; j++)
            {
                int skillIndex = fieldCard[numb].skillNum[j];
                if (skillIndex == 0)
                    continue;

                // 스킬 타입 캐싱하여 불필요한 Dictionary 접근 최소화
                if (!skillCache.TryGetValue(skillIndex, out SkillType skillType))
                {
                    skillType = GameSetting.instance.skillTable[skillIndex].skillType;
                    skillCache[skillIndex] = skillType;
                }

                if (skillType == SkillType.Locked)
                {
                    isLocked = true;
                    continue;
                }

                cards.Add(new SkillList
                {
                    card = fieldSystems[i],
                    skillNum = skillIndex,
                    type = skillType
                });

            }

        }

        cards = cards.OrderBy(obj => obj.type).ToList();

        // 3. ActiveSkill() 실행 최소화
        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i].type == SkillType.Devil || cards[i].type == SkillType.Destroyer || cards[i].type == SkillType.Explosion)
            {
                if (isLocked == false)
                {
                    cards[i].card.ActiveSkill(cards[i].skillNum);
                }
            }
            else
            {
                cards[i].card.ActiveSkill(cards[i].skillNum);
            }
        }

        // 4. 상태 업데이트 최적화 (병렬 실행 가능)
        for (int i = 0; i < fieldSystems.Count; i++)
        {
            fieldSystems[i].CheckStatus();
        }

        yield return new WaitForSeconds(1f);

        RectTransform rect4 = GameManager.Instance.uiManager.startButton.GetComponent<RectTransform>();
        rect4.DOAnchorPos3DX(20, 1f);

        StartCoroutine(TweenStartRound());

        yield return null;

        BossEffect();
    }

    public void ReadyBattle()
    {
        checkCard = 0;
        for (int i = 0; i < fieldCard.Count; i++)
        {
            if (fieldCard[i].id != 0)
                checkCard += 1;
        }

        if (activeCard >= checkCard)
        {
            RectTransform rect4 = GameManager.Instance.uiManager.startButton.GetComponent<RectTransform>();
            rect4.DOAnchorPos3DX(20, 1f);
        }
    }

    /// <summary>
    /// 전투 전 필요한 효과들과 시스템을 준비하는 메소드
    /// </summary>
    public void SetPlayerStatus()
    {
        if (roundEnd == false)
            return;

        if (isBattle)
            return;

        isBattle = true;

        if (GameSetting.instance.isBattle == true)
        {
            if (GameSetting.instance.isTutorial == false)
            {
                if (GameManager.Instance.tutorialNum == 19)
                    GameManager.Instance.tutorialUI.SetActive(true);
            }

            RectTransform rect = GameManager.Instance.uiManager.startButton.GetComponent<RectTransform>();
            rect.DOAnchorPos3DX(800, 1f);

            var enemy = GameManager.Instance.roundManager.enemy;

            float mDmg = (player.mAtk - enemy.mDef);
            float pDmg = (player.atk - enemy.def);

            if (mDmg < 0)
                mDmg = 0;

            if (pDmg < 0)
                pDmg = 0;

            float dmg = pDmg + mDmg;

            float mEdmg = (enemy.atk - player.def);
            float mPdmg = (enemy.mAtk - player.mDef);

            if (mEdmg < 0)
                mEdmg = 0;

            if (mPdmg < 0)
                mPdmg = 0;

            float enemyDMG = mEdmg + mPdmg;

            float enemyHP = enemy.hp;
            float currentEnemyHP = enemy.hp - dmg;
            float playerHP = player.hp;
            float currentPlayerHP = (player.hp - enemyDMG);
            float maxhp = player.hp;
            float maxEnemyhp = enemy.hp;

            if (dmg != 0f || enemyDMG != 0f)
            {
                while (player.hp > 0.0f && GameManager.Instance.roundManager.enemy.hp > 0.0f)
                {
                    currentEnemyHP = GameManager.Instance.roundManager.enemy.hp - dmg;
                    GameManager.Instance.roundManager.enemy.hp -= dmg;
                    if (GameManager.Instance.roundManager.enemy.hp <= 0.0f)
                    {
                        break;
                    }

                    currentPlayerHP = (player.hp - enemyDMG);
                    player.hp -= enemyDMG;
                    if (player.hp <= 0.0f)
                    {
                        break;
                    }
                }
            }

            GameManager.Instance.uiManager.enemyHPbar.value = (currentEnemyHP / maxEnemyhp);
            GameManager.Instance.uiManager.playerHPbar.value = (currentPlayerHP / maxhp);

            GameManager.Instance.roundManager.FightBattle();
        }
        else
        {
            RectTransform rect = GameManager.Instance.uiManager.startButton.GetComponent<RectTransform>();
            rect.DOAnchorPos3DX(800, 1f);

            StartCoroutine(BattleField());
        }
    }

    /// <summary>
    /// 전투 시 발생되는 효과 및 전투 진행에 관련된 코루틴
    /// </summary>
    /// <returns></returns>
    IEnumerator BattleField()
    {
        float playerMaxhp = player.hp;
        float enemyMaxhp = GameManager.Instance.roundManager.enemy.hp;

        yield return null;

        float playerhp = player.hp;
        float enemyhp = GameManager.Instance.roundManager.enemy.hp;
        var enemy = GameManager.Instance.roundManager.enemy;

        float mDmg = (player.mAtk - enemy.mDef);
        float pDmg = (player.atk - enemy.def);

        if (mDmg < 0)
            mDmg = 0;

        if (pDmg < 0)
            pDmg = 0;

        float dmg = pDmg + mDmg;

        float mEdmg = (enemy.atk - player.def);
        float mPdmg = (enemy.mAtk - player.mDef);

        if (mEdmg < 0)
            mEdmg = 0;

        if (mPdmg < 0)
            mPdmg = 0;

        float enemyDMG = mEdmg + mPdmg;

        if (dmg != 0f || enemyDMG != 0f)
        {
            if (dmg <= enemy.hp * 0.02f && enemyDMG <= player.hp * 0.02f)
            {
                float currentEnemyHP = 0f;
                float currentPlayerHP = 0f;

                while (player.hp > 0.0f && GameManager.Instance.roundManager.enemy.hp > 0.0f)
                {
                    currentEnemyHP = GameManager.Instance.roundManager.enemy.hp - dmg;
                    GameManager.Instance.roundManager.enemy.hp -= dmg;
                    if (GameManager.Instance.roundManager.enemy.hp <= 0.0f)
                    {
                        break;
                    }

                    currentPlayerHP = (player.hp - enemyDMG);
                    player.hp -= enemyDMG;
                    if (player.hp <= 0.0f)
                    {
                        break;
                    }
                }

                GameManager.Instance.uiManager.enemyHPbar.value = (currentEnemyHP / playerMaxhp);
                GameManager.Instance.uiManager.playerHPbar.value = (currentPlayerHP / enemyMaxhp);
            }
            else
            {
                while (player.hp > 0.0f && GameManager.Instance.roundManager.enemy.hp > 0.0f)
                {
                    if (dmg > 0f)
                    {
                        int value = 0;
                        if (GameManager.Instance.roundManager.round >= 10)
                        {
                            if ((enemyMaxhp / 5) < dmg) { value = 4; }
                            else if ((enemyMaxhp / 10) < dmg) { value = 3; }
                            else if ((enemyMaxhp / 15) < dmg) { value = 2; }
                            else if ((enemyMaxhp / 20) < dmg) { value = 1; }
                            else { value = 0; }
                        }
                        else
                        {
                            if ((enemyMaxhp / 20) < dmg) { value = 1; }
                            else { value = 0; }
                        }
                        
                        RectTransform rect_ = GameManager.Instance.uiManager.enemyStatus.GetComponent<RectTransform>();
                        Vector3 rectVec = rect_.position;
                        rect_.DOShakePosition(0.3f, 15f);

                        if (value != 0)
                        {
                            GameManager.Instance.audioPlayer.AttackSFX(value - 1);
                        }
                        else
                        {
                            GameManager.Instance.audioPlayer.TouchButton(3);
                        }

                        GameManager.Instance.particleManager.enemyHit[value].Play();

                        GameManager.Instance.roundManager.enemy.hp -= dmg;

                        if (GameManager.Instance.roundManager.enemy.hp < 0)
                            GameManager.Instance.roundManager.enemy.hp = 0;

                        GameManager.Instance.uiManager.isCheck = false;

                        enemyhp -= dmg;
                        GameManager.Instance.uiManager.enemyHPbar.value = (enemyhp / enemyMaxhp);
                        GameManager.Instance.uiManager.textEnemyhp.text = ((int)enemyhp).ToString();

                        if (GameManager.Instance.roundManager.enemy.hp <= 0.0f)
                        {
                            break;
                        }

                        yield return new WaitForSeconds(0.35f);

                        GameManager.Instance.particleManager.enemyHit[value].Stop();

                        rect_.position = rectVec;
                    }

                    if (enemyDMG > 0f)
                    {
                        int value = 0;
                        if (GameManager.Instance.roundManager.round >= 10)
                        {
                            if ((playerMaxhp / 5) < dmg) { value = 4; }
                            else if ((playerMaxhp / 10) < dmg) { value = 3; }
                            else if ((playerMaxhp / 15) < dmg) { value = 2; }
                            else if ((playerMaxhp / 20) < dmg) { value = 1; }
                            else { value = 0; }
                        }
                        else
                        {
                            if ((playerMaxhp / 20) < dmg) { value = 1; }
                            else { value = 0; }
                        }
                        
                        RectTransform rect_ = GameManager.Instance.uiManager.playerStatus.GetComponent<RectTransform>();
                        Vector3 rectVec = rect_.position;
                        rect_.DOShakePosition(0.3f, 15f);

                        if (value != 0)
                        {
                            GameManager.Instance.audioPlayer.AttackSFX(value + 3);
                        }
                        else
                        {
                            GameManager.Instance.audioPlayer.TouchButton(4);
                        }

                        GameManager.Instance.particleManager.playerHit[value].Play();

                        player.hp -= enemyDMG;
                        if (player.hp < 0)
                            player.hp = 0;

                        playerhp -= enemyDMG;
                        GameManager.Instance.uiManager.playerHPbar.value = (playerhp / playerMaxhp);
                        GameManager.Instance.uiManager.texthp.text = ((int)playerhp).ToString();

                        if (player.hp <= 0.0f)
                        {
                            break;
                        }

                        yield return new WaitForSeconds(0.35f);

                        GameManager.Instance.particleManager.playerHit[value].Stop();

                        rect_.position = rectVec;
                    }
                }
            }
        }

        GameManager.Instance.roundManager.FightBattle();

        if (GameSetting.instance.isTutorial == false)
        {
            if (GameManager.Instance.tutorialNum == 19)
                GameManager.Instance.tutorialUI.SetActive(true);
        }
    }

    void HitSFX()
    {
        GameManager.Instance.audioPlayer.TouchButton(3);
    }

    /// <summary>
    /// 보스 몬스터의 특수 효과를 처리하는 메소드
    /// </summary>
    void BossEffect()
    {
        if ((GameManager.Instance.roundManager.round + 1) % 5 != 0)
        {
            GameManager.Instance.uiManager.bossEffectDesc.SetActive(false);
            bossEffects = 0;
            return;
        }

        GameManager.Instance.uiManager.bossEffectDesc.SetActive(true);
        int rand = Random.Range(1, 10);
        bossEffects = rand;

        GameManager.Instance.particleManager.bossEffect[bossEffects - 1].Play();

        if (rand == 1)
        {
            float value = (GameSetting.instance.bossEffects[rand].value + 100) * 0.01f;

            GameManager.Instance.roundManager.enemy.hp *= value;
            GameManager.Instance.roundManager.enemy.atk *= value;
            GameManager.Instance.roundManager.enemy.def *= value;
            GameManager.Instance.roundManager.enemy.mAtk *= value;
            GameManager.Instance.roundManager.enemy.mDef *= value;
        }
        else if (rand == 2)
        {
            int n = (int)GameSetting.instance.bossEffects[rand].value;
            List<int> nums = new List<int>();

            for (int i = 0; i < 25; i++)
            {
                nums.Add(i);
            }

            while (n > 0)
            {
                int _rand = Random.Range(0, nums.Count);
                int selectCard = nums[_rand];

                GameManager.Instance.particleManager.deactiveEffect[selectCard].Play();

                fieldCard[selectCard].hp *= 0;
                fieldCard[selectCard].atk *= 0;
                fieldCard[selectCard].def *= 0;
                fieldCard[selectCard].mAtk *= 0;
                fieldCard[selectCard].mDef *= 0;

                nums.RemoveAt(_rand);

                n -= 1;
            }
        }
        else if (rand == 3)
        {
            int check = 0;

            foreach (Card card in fieldCard)
            {
                if (card.rank == CardRank.Normal || card.rank == CardRank.Cursed || card.rank == CardRank.Special)
                {
                    check += 1;
                }

            }

            float percent = (100 + (check * GameSetting.instance.bossEffects[rand].value)) * 0.01f;

            GameManager.Instance.roundManager.enemy.hp *= percent;
            GameManager.Instance.roundManager.enemy.atk *= percent;
            GameManager.Instance.roundManager.enemy.def *= percent;
            GameManager.Instance.roundManager.enemy.mAtk *= percent;
            GameManager.Instance.roundManager.enemy.mDef *= percent;
        }
        else if (rand == 4)
        {
            GameManager.Instance.roundManager.enemy.hp += GameManager.Instance.roundManager.money * 0.15f;
            GameManager.Instance.roundManager.enemy.atk += GameManager.Instance.roundManager.money * 0.15f;
            GameManager.Instance.roundManager.enemy.def += GameManager.Instance.roundManager.money * 0.15f;
            GameManager.Instance.roundManager.enemy.mAtk += GameManager.Instance.roundManager.money * 0.15f;
            GameManager.Instance.roundManager.enemy.mDef += GameManager.Instance.roundManager.money * 0.15f;
        }
        else if (rand == 5)
        {
            int check = 0;

            foreach (Card card in fieldCard)
            {
                if (card.rank != CardRank.Normal && card.rank != CardRank.Cursed && card.rank != CardRank.Special)
                {
                    check += 1;
                }

            }

            float percent = (100 + (check * GameSetting.instance.bossEffects[rand].value)) * 0.01f;

            GameManager.Instance.roundManager.enemy.hp *= percent;
            GameManager.Instance.roundManager.enemy.atk *= percent;
            GameManager.Instance.roundManager.enemy.def *= percent;
            GameManager.Instance.roundManager.enemy.mAtk *= percent;
            GameManager.Instance.roundManager.enemy.mDef *= percent;
        }
        else if (rand == 6)
        {
            var skillTable = GameSetting.instance.skillTable;
            var cardTable = GameSetting.instance.cardTable;

            int _rand = Random.Range(0, fieldCard.Count);

            if (deck.Count > 1)
            {
                bool cardPass = false;
                int maxAttempts = 300; // 무한 루프 방지용
                int attempts = 0;

                while (!cardPass && attempts < maxAttempts)
                {
                    _rand = Random.Range(0, fieldCard.Count);

                    if (fieldCard[_rand].rank != CardRank.Special)
                    {
                        cardPass = true;
                    }
                    attempts++;
                }

                if (!cardPass)
                {
                    _rand = -1; // 안전 장치 추가
                }
            }
            else
            {
                _rand = -1;
            }

            if (_rand == -1 || _rand >= fields.Length)
            {
                return;
            }

            int deckNum = fields[_rand].GetComponent<CardSystem>().num;

            if (deckNum < 0 || deckNum >= deck.Count)
            {
                return;
            }

            GameManager.Instance.particleManager.deleteEffect[_rand].Play();

            fields[_rand].GetComponent<CardSystem>().EndCard();
            fields[_rand].GetComponent<CardDOT>().FlipCards(cardTable[0], true, -1, -1);

            deck.RemoveAt(deckNum);

            // 덱 내 카드 인덱스 재정렬
            for (int j = 0; j < fieldCard.Count; j++)
            {
                for (int i = 0; i < deck.Count; i++)
                {
                    if (fieldCard[j].name.Equals(deck[i].name))
                        fields[j].GetComponent<CardSystem>().num = i;
                }
            }
        }
        else if (rand == 7)
        {
            int n = (int)GameSetting.instance.bossEffects[rand].value;
            List<int> nums = new List<int>();

            foreach (GameObject obj in fields)
            {
                int _x = obj.GetComponent<CardSystem>().num;
                int _y = obj.GetComponent<CardSystem>().fieldNum;

                if (_x == -1)
                    continue;

                nums.Add(_y);
            }

            while (n > 0)
            {
                int _rand = Random.Range(0, nums.Count);
                int selectCard = nums[_rand];

                GameManager.Instance.particleManager.consumeEffect[selectCard].Play();

                GameManager.Instance.roundManager.enemy.hp += fieldCard[selectCard].hp;
                GameManager.Instance.roundManager.enemy.atk += fieldCard[selectCard].atk;
                GameManager.Instance.roundManager.enemy.def += fieldCard[selectCard].def;
                GameManager.Instance.roundManager.enemy.mAtk += fieldCard[selectCard].mAtk;
                GameManager.Instance.roundManager.enemy.mDef += fieldCard[selectCard].mDef;

                nums.RemoveAt(_rand);

                n -= 1;
            }
        }
        else if (rand == 8)
        {
            float value = (GameSetting.instance.bossEffects[rand].value + 100) * 0.01f;

            GameManager.Instance.roundManager.enemy.atk *= value;
        }
        else if (rand == 9)
        {
            float value = (GameSetting.instance.bossEffects[rand].value + 100) * 0.01f;

            GameManager.Instance.roundManager.enemy.mAtk *= value;
        }
        
        player.hp = deck.Count * 100;

        for (int i = 0; i < fieldCard.Count; i++)
        {
            player.hp += fieldCard[i].hp;
            player.atk += fieldCard[i].atk;
            player.def += fieldCard[i].def;
            player.mAtk += fieldCard[i].mAtk;
            player.mDef += fieldCard[i].mDef;
        }

        PlayerEffect();

    }

    public void PlayerEffect()
    {
        int num = GameSetting.instance.playerEffect;

        if (num == 1)
        {
            if (GameManager.Instance.roundManager.round < 9)
            {
                player.hp += GameSetting.instance.playerEffectValue[num];
                player.atk += GameSetting.instance.playerEffectValue[num];
                player.def += GameSetting.instance.playerEffectValue[num];
                player.mAtk += GameSetting.instance.playerEffectValue[num];
                player.mDef += GameSetting.instance.playerEffectValue[num];
            }
        }

        else if (num == 2)
        {
            player.hp += deck.Count * GameSetting.instance.playerEffectValue[num];
            player.atk += deck.Count * GameSetting.instance.playerEffectValue[num];
            player.def += deck.Count * GameSetting.instance.playerEffectValue[num];
            player.mAtk += deck.Count * GameSetting.instance.playerEffectValue[num];
            player.mDef += deck.Count * GameSetting.instance.playerEffectValue[num];
        }

        else if (num == 4)
        {
            GameManager.Instance.roundManager.money += (int)GameSetting.instance.playerEffectValue[num];
        }

        else if (num == 5)
        {
            player.atk *= (GameSetting.instance.playerEffectValue[num] + 100) * 0.01f;
        }
        else if (num == 6)
        {
            player.mAtk *= (GameSetting.instance.playerEffectValue[num] + 100) * 0.01f;
        }

        else if (num == 7)
        {
            foreach(Card card in deck)
            {
                if (card.rank == CardRank.Cursed)
                {
                    player.hp += GameSetting.instance.playerEffectValue[num];
                    player.atk += GameSetting.instance.playerEffectValue[num];
                    player.def += GameSetting.instance.playerEffectValue[num];
                    player.mAtk += GameSetting.instance.playerEffectValue[num];
                    player.mDef += GameSetting.instance.playerEffectValue[num];
                }
            }
        }
    }

}

public class SkillList
{
    public CardSystem card;
    public SkillType type;
    public int skillNum;
}

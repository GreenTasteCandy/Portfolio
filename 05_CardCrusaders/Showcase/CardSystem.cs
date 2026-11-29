using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// CardSystem은 카드의 발동효과를 담당하는 클래스 입니다.
/// </summary>
public class CardSystem : MonoBehaviour
{
    public int num;
    public int fieldNum;

    public TextMeshProUGUI textHp;
    public TextMeshProUGUI textATk;
    public TextMeshProUGUI textDef;
    public TextMeshProUGUI textMatk;
    public TextMeshProUGUI textMdef;

    public bool isActive;
    public bool isField;
    private bool isFlip;
    private Card card;

    private float prevHp, prevAtk, prevDef, prevMatk, prevMdef;
    private void LateUpdate()
    {
        if (isFlip)
        {
            var card = GameManager.Instance.playerDeck.fieldCard[fieldNum];

            if (prevHp != card.hp || prevAtk != card.atk || prevDef != card.def || prevMatk != card.mAtk || prevMdef != card.mDef)
            {
                prevHp = card.hp;
                prevAtk = card.atk;
                prevDef = card.def;
                prevMatk = card.mAtk;
                prevMdef = card.mDef;

                textHp.text = $"{prevHp:N0}";
                textATk.text = $"{prevAtk:N0}";
                textDef.text = $"{prevDef:N0}";
                textMatk.text = $"{prevMatk:N0}";
                textMdef.text = $"{prevMdef:N0}";
            }
        }
    }


    public void TouchCard()
    {
        if (isFlip)
        {
            if (isField == true)
            {
                GameManager.Instance.uiManager.notice2.SetActive(true);

                RectTransform rect = GameManager.Instance.uiManager.notice2.GetComponent<RectTransform>();
                Vector3 vec = fieldNum >= 15 ? new Vector3(25, 0, 0) : new Vector3(25, -100, 0);
                rect.position = gameObject.GetComponent<RectTransform>().position;

                GameManager.Instance.uiManager.notice2.GetComponent<Notice>().Setup(GameManager.Instance.playerDeck.fieldCard[fieldNum], false, false);
            }
            else
            {
                GameManager.Instance.uiManager.notice.SetActive(true);
                GameManager.Instance.uiManager.notice.GetComponent<Notice>().Setup(GameManager.Instance.playerDeck.fieldCard[fieldNum], false, false);
            }
        }
    }

    /// <summary>
    /// 카드의 효과를 작동시키는 메소드
    /// </summary>
    /// <param name="skillNum">스킬 번호</param>
    public void ActiveSkill(int skillNum)
    {
        StartCoroutine(ActiveSkillCoroutine(skillNum));
    }
    
    IEnumerator ActiveSkillCoroutine(int skillNum)
    {
        if (skillNum == 0) yield break;

        SkillType type = GameSetting.instance.skillTable[skillNum].skillType;

        switch (type)
        {
            case SkillType.Legion: ActiveLegion(skillNum); break;
            case SkillType.General: ActiveGeneral(skillNum); break;
            case SkillType.Knight: ActiveKnight(skillNum); break;
            case SkillType.Egg: ActiveEgg(skillNum); break;
            case SkillType.Summon: ActiveSummon(skillNum); break;
            case SkillType.Creator: ActiveCreator(skillNum); break;
            case SkillType.Devil: ActiveDevil(skillNum); break;
            case SkillType.Destroyer: ActiveDestroyer(skillNum); break;
            case SkillType.Random: ActiveRandom(skillNum); break;
            case SkillType.Explosion: ActiveExplosion(skillNum); break;
            case SkillType.Grow: ActiveGrow(skillNum); break;
            case SkillType.Exodia: ActiveExodia(skillNum); break;
            case SkillType.Alchemist: ActiveAlchemist(skillNum); break;
            case SkillType.Worker: ActiveWorker(skillNum); break;
            case SkillType.Gold: ActiveGold(skillNum); break;
            case SkillType.Deck: ActiveDeck(skillNum); break;
            case SkillType.Origin: ActiveOrigin(skillNum); break;
        }

        isActive = true;
        yield return new WaitForSeconds(0.02f); // 프레임 분산 적용
        CheckStatus();
    }

    public void CheckStatus()
    {
        if (fieldNum == -1)
            return;

        if (GameManager.Instance.playerDeck.fieldCard[fieldNum].hp <= 0)
            GameManager.Instance.playerDeck.fieldCard[fieldNum].hp = 0;

        if (GameManager.Instance.playerDeck.fieldCard[fieldNum].atk <= 0)
            GameManager.Instance.playerDeck.fieldCard[fieldNum].atk = 0;

        if (GameManager.Instance.playerDeck.fieldCard[fieldNum].def <= 0)
            GameManager.Instance.playerDeck.fieldCard[fieldNum].def = 0;

        if (GameManager.Instance.playerDeck.fieldCard[fieldNum].mAtk <= 0)
            GameManager.Instance.playerDeck.fieldCard[fieldNum].mAtk = 0;

        if (GameManager.Instance.playerDeck.fieldCard[fieldNum].mDef <= 0)
            GameManager.Instance.playerDeck.fieldCard[fieldNum].mDef = 0;
    }

    /// <summary>
    /// 특정 카드들의 장수에 따라 능력치가 증가되는 효과입니다.
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveLegion(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;

        for (int i = 0; i < fieldCard.Count; i++)
        {
            if (i == fieldNum)
                continue;

            string checker = skillTable[skillNum].skillChecker.Trim();
            string checkName = fieldCard[i].name.Trim();
            bool isCheck = false;

            if (checkName.Equals("빈 칸"))
            {
                continue;
            }

            if (checker == "")
            {
                isCheck = true;
            }
            else
            {
                int checkRank = CheckRank(checker, i);

                if (checkRank != 0)
                {
                    if (checkRank == 1)
                        isCheck = true;
                    else
                        isCheck = false;
                }
                else
                {
                    if (checker.Contains("!"))
                    {
                        string check_ = checker.Replace("!", "");

                        isCheck = !checkName.Contains(check_);
                    }
                    else
                    {
                        isCheck = checkName.Contains(checker);
                    }
                }
            }

            if (isCheck == true)
            {
                fieldCard[fieldNum].hp += skillTable[skillNum].skillValue[0];
                fieldCard[fieldNum].atk += skillTable[skillNum].skillValue[1];
                fieldCard[fieldNum].def += skillTable[skillNum].skillValue[2];
                fieldCard[fieldNum].mAtk += skillTable[skillNum].skillValue[3];
                fieldCard[fieldNum].mDef += skillTable[skillNum].skillValue[4];
            }
        }
    }

    /// <summary>
    /// 특정 카드들 모두의 능력치가 추가로 증가되는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveGeneral(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;
        string checker_ = GameSetting.instance.skillTable[skillNum].skillChecker.Trim();

        if (checker_.Equals("Enemy"))
        {
            GameManager.Instance.roundManager.enemy.hp += skillTable[skillNum].skillValue[0];
            GameManager.Instance.roundManager.enemy.atk += skillTable[skillNum].skillValue[1];
            GameManager.Instance.roundManager.enemy.def += skillTable[skillNum].skillValue[2];
            GameManager.Instance.roundManager.enemy.mAtk += skillTable[skillNum].skillValue[3];
            GameManager.Instance.roundManager.enemy.mDef += skillTable[skillNum].skillValue[4];
            return;
        }

        for (int i = 0; i < fieldCard.Count; i++)
        {
            if (i == fieldNum)
                continue;

            string checker = skillTable[skillNum].skillChecker.Trim();
            string checkName = fieldCard[i].name.Trim();
            bool isCheck = false;

            if (checkName.Equals("빈 칸"))
            {
                continue;
            }

            if (checker == "")
            {
                isCheck = true;
            }
            else
            {
                int checkRank = CheckRank(checker, i);

                if (checkRank != 0)
                {
                    if (checkRank == 1)
                        isCheck = true;
                    else
                        isCheck = false;
                }
                else
                {
                    if (checker.Contains("!"))
                    {
                        string check_ = checker.Replace("!", "");

                        isCheck = !checkName.Contains(check_);
                    }
                    else
                    {
                        isCheck = checkName.Contains(checker);
                    }
                }
            }

            if (isCheck == true)
            {
                fieldCard[i].hp += skillTable[skillNum].skillValue[0];
                fieldCard[i].atk += skillTable[skillNum].skillValue[1];
                fieldCard[i].def += skillTable[skillNum].skillValue[2];
                fieldCard[i].mAtk += skillTable[skillNum].skillValue[3];
                fieldCard[i].mDef += skillTable[skillNum].skillValue[4];
            }
        }
    }

    /// <summary>
    /// 특정 카드가 필드에 나와있을 시 능력치가 증가되는 효과입니다.
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveKnight(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        bool isCheck = false;
        var skillTable = GameSetting.instance.skillTable;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;

        for (int i = 0; i < fieldCard.Count; i++)
        {
            if (isCheck)
                break;

            if (i == fieldNum)
                continue;

            string checker = skillTable[skillNum].skillChecker.Trim();
            string checkName = fieldCard[i].name.Trim();

            if (checkName.Equals("빈 칸"))
            {
                continue;
            }

            if (checker == "")
            {
                isCheck = true;
                break;
            }
            else
            {
                int checkRank = CheckRank(checker, i);

                if (checkRank != 0)
                {
                    if (checkRank == 1)
                        isCheck = true;
                    else
                        isCheck = false;
                }
                else
                {
                    isCheck = checkName.Contains(checker);
                }
            }
        }

        if (isCheck == true)
        {
            fieldCard[fieldNum].hp += skillTable[skillNum].skillValue[0];
            fieldCard[fieldNum].atk += skillTable[skillNum].skillValue[1];
            fieldCard[fieldNum].def += skillTable[skillNum].skillValue[2];
            fieldCard[fieldNum].mAtk += skillTable[skillNum].skillValue[3];
            fieldCard[fieldNum].mDef += skillTable[skillNum].skillValue[4];
        }
    }

    /// <summary>
    /// 특정 라운드가 경과될 경우, 다른 카드로 변경되는 효과입니다.
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveEgg(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;
        var deck = GameManager.Instance.playerDeck.deck;

        int summon = GameSetting.instance.skillTable[skillNum].skillValue[1];
        if (summon == -1)
        {
            summon = Random.Range(1, GameSetting.instance.cardTable.Count);
        }

        deck[num].skillValue[0] += 1;

        if (deck[num].skillValue[0] >= skillTable[skillNum].skillValue[0])
        {

            if (summon == 2)
            {
#if UNITY_ANDROID
                GPGSBinder.Inst.UnlockAchievement(GPGSIds.achievement_the_chosen_one);
#endif
            }
            deck.Add(GameSetting.instance.cardTable[summon]);
            fieldCard[fieldNum] = new Card(GameSetting.instance.cardTable[summon]);
            deck[num].skillValue[0] = 0;
            deck.RemoveAt(num);

            num = deck.Count - 1;
            GetComponent<CardDOT>().icon.sprite = GameSetting.instance.cardTable[summon].sprite;

            GetComponent<CardSystem>().StartCard(num, fieldNum);

            Image[] images = GetComponent<CardDOT>().cardFrame.GetComponentsInChildren<Image>();
            for (int i = 0; i < images.Length; i++)
            {
                images[i].material = GetComponent<CardDOT>().rankMat[(int)GameManager.Instance.playerDeck.deck[num].rank];
            }

        }
    }

    /// <summary>
    /// 필드에 등장 시 특정 카드를 획득하는 효과입니다.
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveSummon(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var cardTable = GameSetting.instance.cardTable;
        var deck = GameManager.Instance.playerDeck.deck;

        string checkName = GameSetting.instance.skillTable[skillNum].skillChecker.Trim();
        int summon = 0;

        if (checkName.Equals("Random"))
        {
            summon = Random.Range(1, cardTable.Count);
        }
        else if (checkName.Equals(""))
        {
            summon = skillTable[skillNum].skillValue[0];
        }
        else
        {
            while (true)
            {
                int rand = Random.Range(1, cardTable.Count);
                string check = cardTable[rand].name.Trim();

                if (check.Contains(checkName))
                {
                    summon = rand;
                    break;
                }
            }
        }

        deck.Add(new Card(cardTable[summon]));
    }

    /// <summary>
    /// 필드에 등장 시 특정 카드를 필드에 생성하는 효과입니다.
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveCreator(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var cardTable = GameSetting.instance.cardTable;
        var deck = GameManager.Instance.playerDeck.deck;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;
        var fields = GameManager.Instance.playerDeck.fields;

        List<int> cards = new List<int>();
        List<int> empty = new List<int>();

        int summon = skillTable[skillNum].skillValue[0];
        string check = skillTable[skillNum].skillChecker.Trim();

        // 소환 가능한 카드 목록 수집
        for (int i = 0; i < cardTable.Count; i++)
        {
            if (cardTable[i].docs.Trim().Contains(check))
            {
                cards.Add(i);
            }
        }

        if (cards.Count == 0) return; // 생성 가능한 카드가 없으면 종료

        // 필드에서 빈 슬롯 찾기
        for (int i = 0; i < fieldCard.Count; i++)
        {
            if (fieldCard[i].id == 0)
            {
                empty.Add(i);
            }
        }

        if (empty.Count == 0) return; // 빈 슬롯이 없으면 종료

        int num_ = 0;

        // 최대 summon 개수만큼 카드 소환
        while (num_ < summon && empty.Count > 0)
        {
            int randIndex = Random.Range(0, empty.Count);
            int cardIndex = Random.Range(0, cards.Count);

            int slot = empty[randIndex];
            int cardID = cards[cardIndex];

            fieldCard[slot] = new Card(cardTable[cardID]);
            fields[slot].GetComponent<CardDOT>().FlipCards(fieldCard[slot], false, -100, slot);

            empty.RemoveAt(randIndex);
            num_++;
        }
    }


    /// <summary>
    /// 필드에 등장 시 특정 카드를 삭제하고 능력치가 증가되는 효과입니다.
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveDevil(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var cardTable = GameSetting.instance.cardTable;
        var deck = GameManager.Instance.playerDeck.deck;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;
        var fields = GameManager.Instance.playerDeck.fields;

        int rand = Random.Range(0, GameManager.Instance.playerDeck.fieldCard.Count);
        string checker = GameSetting.instance.skillTable[skillNum].skillChecker.Trim();

        if (deck.Count > 1)
        {
            if (checker.Equals(""))
            {
                bool cardPass = false;
                int maxAttempts = 300; // 무한 루프 방지용
                int attempts = 0;

                while (!cardPass && attempts < maxAttempts)
                {
                    rand = Random.Range(0, fieldCard.Count);

                    if (rand != fieldNum && fieldCard[rand].rank != CardRank.Special)
                    {
                        cardPass = true;
                    }
                    attempts++;
                }

                if (!cardPass)
                {
                    rand = -1; // 안전 장치 추가
                }
            }
            else
            {
                List<int> numb = new List<int>();

                for (int i = 0; i < fieldCard.Count; i++)
                {
                    if (fieldCard[i].name.Trim().Contains(checker))
                    {
                        numb.Add(i);
                    }
                }

                if (numb.Count > 0)
                {
                    rand = numb[Random.Range(0, numb.Count)];
                }
                else
                {
                    return;
                }
            }
        }
        else
        {
            rand = -1;
        }

        if (rand == -1 || rand >= fields.Length)
        {
            return;
        }

        int deckNum = fields[rand].GetComponent<CardSystem>().num;

        if (deckNum < 0 || deckNum >= deck.Count)
        {
            return;
        }

        fields[rand].GetComponent<CardSystem>().EndCard();
        fields[rand].GetComponent<CardDOT>().FlipCards(cardTable[0], true, -1, -1);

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

        if (fieldNum < 0 || fieldNum >= fieldCard.Count)
        {
            return;
        }

        fieldCard[fieldNum].hp += skillTable[skillNum].skillValue[0];
        fieldCard[fieldNum].atk += skillTable[skillNum].skillValue[1];
        fieldCard[fieldNum].def += skillTable[skillNum].skillValue[2];
        fieldCard[fieldNum].mAtk += skillTable[skillNum].skillValue[3];
        fieldCard[fieldNum].mDef += skillTable[skillNum].skillValue[4];
    }

    /// <summary>
    /// 필드에 등장 시 삭제되는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveExplosion(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var fieldCard = GameManager.Instance.playerDeck.fieldCard;
        var fields = GameManager.Instance.playerDeck.fields;

        GameManager.Instance.playerDeck.deck.RemoveAt(num);

        for (int i = 0; i < fieldCard.Count; i++)
        {
            CardSystem cards = fields[i].GetComponent<CardSystem>();

            if (cards.num >= num)
            {
                cards.num -= 1;
            }
        }
    }

    /// <summary>
    /// 필드에 나올 때 마다 해당 카드의 능력치가 증가되는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveGrow(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;
        var deck = GameManager.Instance.playerDeck.deck;

        deck[num].hp += skillTable[skillNum].skillValue[0];
        deck[num].atk += skillTable[skillNum].skillValue[1];
        deck[num].def += skillTable[skillNum].skillValue[2];
        deck[num].mAtk += skillTable[skillNum].skillValue[3];
        deck[num].mDef += skillTable[skillNum].skillValue[4];

        fieldCard[fieldNum].hp += skillTable[skillNum].skillValue[0];
        fieldCard[fieldNum].atk += skillTable[skillNum].skillValue[1];
        fieldCard[fieldNum].def += skillTable[skillNum].skillValue[2];
        fieldCard[fieldNum].mAtk += skillTable[skillNum].skillValue[3];
        fieldCard[fieldNum].mDef += skillTable[skillNum].skillValue[4];
    }

    /// <summary>
    /// 특정 카드들을 모았을 경우 새로운 카드로 변경되는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveExodia(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var cardTable = GameSetting.instance.cardTable;
        var deck = GameManager.Instance.playerDeck.deck;
        var fieldCards = GameManager.Instance.playerDeck.fieldCard;
        var fields = GameManager.Instance.playerDeck.fields;

        int duplicate = skillTable[skillNum].skillValue[3];
        int requiredCardCount = skillTable[skillNum].skillValue[0]; // 필요한 카드 종류 수
        int cardCount = 0;

        bool isCollect = false;
        string checker = skillTable[skillNum].skillChecker.Trim(); // 확인할 카드 이름 키워드
        HashSet<string> uniqueCards = new HashSet<string>();

        // 필드에서 조건에 맞는 카드 이름을 수집 (중복 제거)
        for (int i = 0; i < fieldCards.Count; i++)
        {
            string cardName = fieldCards[i].name.Trim();
            if (cardName.Contains(checker))
            {
                uniqueCards.Add(cardName);
            }
        }

        // 덱에서도 조건에 맞는 카드 이름을 수집 (중복 제거)
        for (int i = 0; i < deck.Count; i++)
        {
            string cardName = deck[i].name.Trim();
            if (cardName.Contains(checker))
            {
                uniqueCards.Add(cardName);
                cardCount += 1;
            }
        }

        if (duplicate == 0)
        {
            isCollect = uniqueCards.Count >= requiredCardCount;
        }
        else
        {
            isCollect = cardCount >= requiredCardCount;
        }

        // 고유 카드 종류가 조건을 만족하면 처리
        if (isCollect)
        {
            // 필드에서 해당 카드 제거
            for (int i = fieldCards.Count - 1; i >= 0; i--)
            {
                string cardName = fieldCards[i].name.Trim();
                if (cardName.Contains(checker))
                {
                    fields[i].GetComponent<CardSystem>().EndCard();
                }
            }

            // 덱에서도 해당 카드 제거
            for (int i = deck.Count - 1; i >= 0; i--)
            {
                string cardName = deck[i].name.Trim();
                if (cardName.Contains(checker))
                {
                    deck.RemoveAt(i);
                }
            }

            // 덱 내 카드 인덱스 재정렬
            for (int j = 0; j < fieldCards.Count; j++)
            {
                for (int i = 0; i < deck.Count; i++)
                {
                    if (fieldCards[j].name.Equals(deck[i].name))
                        fields[j].GetComponent<CardSystem>().num = i;
                }
            }

            // 새로운 카드 추가
            int newCardID = skillTable[skillNum].skillValue[1]; // 획득할 새 카드 ID

            if (skillTable[skillNum].skillValue[1] != 0)
            {
                newCardID = skillTable[skillNum].skillValue[1]; // 획득할 새 카드 ID
            }
            else
            {
                int rand = 1;

                switch (skillTable[skillNum].skillValue[2])
                {
                    case 0:
                        rand = Random.Range(0, GameManager.Instance.roundManager.DrawNormal.Count);
                        newCardID = GameManager.Instance.roundManager.DrawNormal[rand].id;
                        break;

                    case 1:
                        rand = Random.Range(0, GameManager.Instance.roundManager.DrawRare.Count);
                        newCardID = GameManager.Instance.roundManager.DrawRare[rand].id;
                        break;

                    case 2:
                        rand = Random.Range(0, GameManager.Instance.roundManager.DrawElite.Count);
                        newCardID = GameManager.Instance.roundManager.DrawElite[rand].id;
                        break;

                    case 3:
                        rand = Random.Range(0, GameManager.Instance.roundManager.DrawHero.Count);
                        newCardID = GameManager.Instance.roundManager.DrawHero[rand].id;
                        break;

                    case 4:
                        rand = Random.Range(0, GameManager.Instance.roundManager.DrawImmortal.Count);
                        newCardID = GameManager.Instance.roundManager.DrawImmortal[rand].id;
                        break;

                    case 5:
                        rand = Random.Range(0, GameManager.Instance.roundManager.DrawCursed.Count);
                        newCardID = GameManager.Instance.roundManager.DrawCursed[rand].id;
                        break;

                    case 6:
                        rand = Random.Range(1, GameManager.Instance.roundManager.DrawSpecial.Count);
                        newCardID = GameManager.Instance.roundManager.DrawSpecial[rand].id;
                        break;
                }
            }

            var newCard = cardTable[newCardID];
            deck.Add(new Card(newCard));

            // 새 카드의 인덱스 설정
            fields[^1].GetComponent<CardSystem>().num = deck.Count - 1;
        }
    }

    /// <summary>
    /// 모든 능력치가 정해진 수치 내의 범위에서 랜덤하게 적용되는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveRandom(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;

        int rand = Random.Range(skillTable[skillNum].skillValue[0], skillTable[skillNum].skillValue[1] + 1);
        int rand2 = Random.Range(skillTable[skillNum].skillValue[0], skillTable[skillNum].skillValue[1] + 1);
        int rand3 = Random.Range(skillTable[skillNum].skillValue[0], skillTable[skillNum].skillValue[1] + 1);
        int rand4 = Random.Range(skillTable[skillNum].skillValue[0], skillTable[skillNum].skillValue[1] + 1);
        int rand5 = Random.Range(skillTable[skillNum].skillValue[0], skillTable[skillNum].skillValue[1] + 1);

        fieldCard[fieldNum].hp = rand;
        fieldCard[fieldNum].atk = rand2;
        fieldCard[fieldNum].def = rand3;
        fieldCard[fieldNum].mAtk = rand4;
        fieldCard[fieldNum].mDef = rand5;

    }

    /// <summary>
    /// 필드 등장 시 특정 카드를 전부 삭제한 이후 삭제한 만큼 특정 능력치를 증가시키는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveDestroyer(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var cardTable = GameSetting.instance.cardTable;
        var deck = GameManager.Instance.playerDeck.deck;
        var fieldCards = GameManager.Instance.playerDeck.fieldCard;
        var fields = GameManager.Instance.playerDeck.fields;

        string checker = GameSetting.instance.skillTable[skillNum].skillChecker.Trim(); // 체크할 키워드
        int deletedCardCount = 0;

        // 필드에서 조건에 맞는 카드 삭제
        for (int i = 0; i < fieldCards.Count; i++)
        {
            string cardName = fieldCards[i].name.Trim();

            if (cardName.Contains(checker))
            {
                // 빈칸 카드로 변경
                fieldCards[i] = new Card(0, 0, 0, 0, 0, 0); // 0번 카드: 빈칸 카드
                fields[i].GetComponent<CardSystem>().num = -1;
                fields[i].GetComponent<CardSystem>().fieldNum = -1;
                fields[i].GetComponent<CardDOT>().FlipCards(cardTable[0], true, -1, -1);
                deletedCardCount++;
            }
        }

        // 덱에서 조건에 맞는 카드 삭제
        for (int i = deck.Count - 1; i >= 0; i--)
        {
            string cardName = deck[i].name.Trim();

            if (cardName.Contains(checker))
            {
                deck.RemoveAt(i);

                // 덱 인덱스 재정렬
                for (int j = 0; j < fields.Length; j++)
                {
                    var cardSystem = fields[j].GetComponent<CardSystem>();
                    if (cardSystem != null && cardSystem.num > j)
                    {
                        cardSystem.num -= 1;
                    }
                }
            }
        }

        // 삭제된 카드 수만큼 능력치 증가
        if (deletedCardCount > 0)
        {
            deck[num].hp += deletedCardCount * skillTable[skillNum].skillValue[0];
            deck[num].atk += deletedCardCount * skillTable[skillNum].skillValue[1];
            deck[num].def += deletedCardCount * skillTable[skillNum].skillValue[2];
            deck[num].mAtk += deletedCardCount * skillTable[skillNum].skillValue[3];
            deck[num].mDef += deletedCardCount * skillTable[skillNum].skillValue[4];

            fieldCards[fieldNum].hp += deletedCardCount * skillTable[skillNum].skillValue[0];
            fieldCards[fieldNum].atk += deletedCardCount * skillTable[skillNum].skillValue[1];
            fieldCards[fieldNum].def += deletedCardCount * skillTable[skillNum].skillValue[2];
            fieldCards[fieldNum].mAtk += deletedCardCount * skillTable[skillNum].skillValue[3];
            fieldCards[fieldNum].mDef += deletedCardCount * skillTable[skillNum].skillValue[4];
        }
    }

    /// <summary>
    /// 적의 특정 능력치에 따라 자신의 특정 능력치가 원하는만큼 증가되는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveAlchemist(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var cardTable = GameSetting.instance.cardTable;
        var deck = GameManager.Instance.playerDeck.deck;
        var fieldCard = GameManager.Instance.playerDeck.fieldCard;
        var fields = GameManager.Instance.playerDeck.fields;

        int check = GameSetting.instance.skillTable[skillNum].skillValue[0];
        int check_ = GameSetting.instance.skillTable[skillNum].skillValue[1];
        float percent = GameSetting.instance.skillTable[skillNum].skillValue[2] / 100f;
        float value = 0f;

        switch (check)
        {
            case 0:
                value = GameManager.Instance.roundManager.enemy.hp;
                break;

            case 1:
                value = GameManager.Instance.roundManager.enemy.atk;
                break;

            case 2:
                value = GameManager.Instance.roundManager.enemy.def;
                break;

            case 3:
                value = GameManager.Instance.roundManager.enemy.mAtk;
                break;

            case 4:
                value = GameManager.Instance.roundManager.enemy.mDef;
                break;

            case 5:
                value = GameManager.Instance.roundManager.money;
                break;
        }

        float plus = value * percent;

        switch (check_)
        {
            case 0:
                fieldCard[fieldNum].hp += plus;
                break;

            case 1:
                fieldCard[fieldNum].atk += plus;
                break;

            case 2:
                fieldCard[fieldNum].def += plus;
                break;

            case 3:
                fieldCard[fieldNum].mAtk += plus;
                break;

            case 4:
                fieldCard[fieldNum].mDef += plus;
                break;

            case 5:
                fieldCard[fieldNum].hp += plus;
                fieldCard[fieldNum].atk += plus;
                fieldCard[fieldNum].def += plus;
                fieldCard[fieldNum].mAtk += plus;
                fieldCard[fieldNum].mDef += plus;
                break;
        }

    }

    /// <summary>
    /// 라운드 승리 시 추가 보상을 지급하는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveWorker(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        GameManager.Instance.roundManager.plusReward += GameSetting.instance.skillTable[skillNum].skillValue[0];
    }

    private void ActiveGold(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        GameManager.Instance.roundManager.money += GameSetting.instance.skillTable[skillNum].skillValue[0];
    }

    /// <summary>
    /// 덱의 특정 카드 장수에 따라 능력치가 증가되는 효과입니다
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveDeck(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var card = GameManager.Instance.playerDeck.deck;

        for (int i = 0; i < card.Count; i++)
        {
            string checker = skillTable[skillNum].skillChecker.Trim();
            string checkName = card[i].name.Trim();
            bool isCheck = false;

            if (checkName.Equals("빈 칸"))
            {
                continue;
            }

            if (checker == "")
            {
                isCheck = true;
            }
            else
            {
                int checkRank = CheckRank(checker, i);

                if (checkRank != 0)
                {
                    if (checkRank == 1)
                        isCheck = true;
                    else
                        isCheck = false;
                }
                else
                {
                    if (checker.Contains("!"))
                    {
                        string check_ = checker.Replace("!", "");

                        isCheck = !checkName.Contains(check_);
                    }
                    else
                    {
                        isCheck = checkName.Contains(checker);
                    }
                }
            }

            if (isCheck == true)
            {
                GameManager.Instance.playerDeck.fieldCard[fieldNum].hp += skillTable[skillNum].skillValue[0];
                GameManager.Instance.playerDeck.fieldCard[fieldNum].atk += skillTable[skillNum].skillValue[1];
                GameManager.Instance.playerDeck.fieldCard[fieldNum].def += skillTable[skillNum].skillValue[2];
                GameManager.Instance.playerDeck.fieldCard[fieldNum].mAtk += skillTable[skillNum].skillValue[3];
                GameManager.Instance.playerDeck.fieldCard[fieldNum].mDef += skillTable[skillNum].skillValue[4];
            }
        }
    }

    /// <summary>
    /// 카드 효과가 고유 효과이거나 타입 이외의 효과일경우 해당 Origin 타입에서 효과가 발동됩니다.
    /// </summary>
    /// <param name="skillNum"></param>
    private void ActiveOrigin(int skillNum)
    {
        if (num > GameManager.Instance.playerDeck.deck.Count || num == -1)
            return;

        var skillTable = GameSetting.instance.skillTable;
        var cardTable = GameSetting.instance.cardTable;
        var playerDeck = GameManager.Instance.playerDeck;

        if (skillNum == 61)
        {
            for (int i = 0; i < playerDeck.fields.Length; i++)
            {
                int deckNum = playerDeck.fields[i].GetComponent<CardSystem>().num;
                int fieldCard = playerDeck.fields[i].GetComponent<CardSystem>().fieldNum;

                if (deckNum > playerDeck.deck.Count || fieldCard < 0)
                    continue;

                if (deckNum >= 0)
                {
                    playerDeck.deck[deckNum].hp += skillTable[skillNum].skillValue[0];
                    playerDeck.deck[deckNum].atk += skillTable[skillNum].skillValue[0];
                    playerDeck.deck[deckNum].def += skillTable[skillNum].skillValue[0];
                    playerDeck.deck[deckNum].mAtk += skillTable[skillNum].skillValue[0];
                    playerDeck.deck[deckNum].mDef += skillTable[skillNum].skillValue[0];

                    playerDeck.fieldCard[fieldCard].hp += skillTable[skillNum].skillValue[0];
                    playerDeck.fieldCard[fieldCard].atk += skillTable[skillNum].skillValue[0];
                    playerDeck.fieldCard[fieldCard].def += skillTable[skillNum].skillValue[0];
                    playerDeck.fieldCard[fieldCard].mAtk += skillTable[skillNum].skillValue[0];
                    playerDeck.fieldCard[fieldCard].mDef += skillTable[skillNum].skillValue[0];
                }
            }
        }

        else if (skillNum == 109)
        {
            playerDeck.fieldCard[fieldNum].hp += playerDeck.deck.Count * skillTable[skillNum].skillValue[0];
            playerDeck.fieldCard[fieldNum].atk += playerDeck.deck.Count * skillTable[skillNum].skillValue[0];
            playerDeck.fieldCard[fieldNum].def += playerDeck.deck.Count * skillTable[skillNum].skillValue[0];
            playerDeck.fieldCard[fieldNum].mAtk += playerDeck.deck.Count * skillTable[skillNum].skillValue[0];
            playerDeck.fieldCard[fieldNum].mDef += playerDeck.deck.Count * skillTable[skillNum].skillValue[0];
        }

        else if (skillNum == 131)
        {
            GameManager.Instance.roundManager.enemy.hp += GameManager.Instance.roundManager.enemy.hp;
            GameManager.Instance.roundManager.enemy.atk += GameManager.Instance.roundManager.enemy.atk;
            GameManager.Instance.roundManager.enemy.def += GameManager.Instance.roundManager.enemy.def;
            GameManager.Instance.roundManager.enemy.mAtk += GameManager.Instance.roundManager.enemy.mAtk;
            GameManager.Instance.roundManager.enemy.mDef += GameManager.Instance.roundManager.enemy.mDef;
        }
    }

    private int CheckRank(string rank, int num)
    {
        bool isCheck = false;
        
        if (rank == "Normal")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank == CardRank.Normal;
        }
        else if (rank == "Rare")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank == CardRank.Rare;
        }
        else if (rank == "Elite")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank == CardRank.Elite;
        }
        else if (rank == "Hero")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank == CardRank.Hero;
        }
        else if (rank == "Immortal")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank == CardRank.Immortal;
        }
        else if (rank == "Cursed")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank == CardRank.Cursed;
        }
        else if (rank == "!Normal")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank != CardRank.Normal;
        }
        else if (rank == "!Rare")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank != CardRank.Rare;
        }
        else if (rank == "!Elite")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank != CardRank.Elite;
        }
        else if (rank == "!Hero")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank != CardRank.Hero;
        }
        else if (rank == "!Immortal")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank != CardRank.Immortal;
        }
        else if (rank == "!Cursed")
        {
            isCheck = GameManager.Instance.playerDeck.fieldCard[num].rank != CardRank.Cursed;
        }
        else
        {
            return 0;
        }

        return isCheck == true ? 1 : 2;
    }

    /// <summary>
    /// 카드가 열렸을 때 설정을 담당하는 메소드
    /// </summary>
    /// <param name="num">현재 카드의 덱의 번호</param>
    /// <param name="fieldNum">현재 카드의 필드의 번호</param>
    public void StartCard(int num, int fieldNum)
    {
        this.num = num;
        this.fieldNum = fieldNum;
        isFlip = true;
        isActive = false;
    }

    /// <summary>
    /// 카드가 닫혔을 때 설정을 담당하는 메소드
    /// </summary>
    public void EndCard()
    {
        num = -1;
        fieldNum = -1;
        isFlip = false;
        isActive = true;
    }
}

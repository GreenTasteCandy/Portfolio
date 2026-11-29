using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CardRank { Normal = 0, Rare, Elite, Hero, Immortal, Cursed, Special }
public enum SkillType { None = 0, Locked, Creator, Egg, Exodia, Grow, Gold, Summon, Legion, General, Knight, Alchemist, Undead, Random, Rename, Worker, Deck, Origin, Devil, Destroyer, Explosion }

/*
 * None : 아무 효과도 없음
 * Legion : 특정 카드들 1장당 자신의 능력치 증가
 * General : 특정 카드들의 능력치를 증가시킴
 * Knight : 특정 카드가 있을 시 자신의 능력치 증가
 * Egg : 특정 라운드가 지나면 다른 카드로 교체됨
 * Summon : 필드에 나올 때 마다 특정 카드 획득
 * Creator : 필드에 나올 때 마다 특정 카드 소환
 * Devil : 필드에 나올 때 마다 특정 카드 삭제
 * Undead : 다른 카드 효과 이외의 방법으로 삭제되지 않음
 * Explosion : 필드에 등장 시 라운드가 종료되면 삭제됨
 * Grow : 필드에 나올 때 마다 자신의 능력치 증가
 * Exodia : 특정 카드들을 모았을 경우 새로운 카드로 변경됨
 * Locked : 해당 카드가 필드에 등장할 경우, 카드가 삭제되지 않게됨
 * Random : 해당 카드는 모든 능력치가 정해진 수치 내의 범위에서 랜덤하게 적용됨
 * Rename : 해당 카드는 스킬의 특정 키워드로 취급됨
 * Destroyer : 필드 등장 시 특정 카드를 전부 삭제한 이후 삭제한 만큼 특정 능력치 증가
 * Alchemist : 적의 특정 능력치에 따라 자신의 특정 능력치가 원하는만큼 증가됨
 * Worker : 라운드 승리 시 추가 보상 지급
 * Gold : 필드 등장 시 골드 획득
 * Deck : 덱에 존재하는 카드 1장당 능력치 증가
 * Origin : 고유한 효과가 발동됨
 */

[CreateAssetMenu]
public class CardTable : ScriptableObject
{
    public List<Card> cards;
}

[System.Serializable]
public class Card
{
    public int id;
    public string name;
    public CardRank rank;
    public Sprite sprite;
    public float hp;
    public float atk;
    public float def;
    public float mAtk;
    public float mDef;
    [TextArea]
    public string docs;

    public int[] skillNum = new int[3];
    public int[] skillValue = new int[3];

    public Card(Card card)
    {
        if (card != null)
        {
            id = card.id;
            name = card.name;
            rank = card.rank;
            sprite = card.sprite;
            hp = card.hp;
            atk = card.atk;
            mAtk = card.mAtk;
            mDef = card.mDef;
            def = card.def;
            docs = card.docs;

            skillNum[0] = card.skillNum[0];
            skillNum[1] = card.skillNum[1];
            skillNum[2] = card.skillNum[2];

            skillValue[0] = card.skillValue[0];
            skillValue[1] = card.skillValue[1];
            skillValue[2] = card.skillValue[2];
        }
    }

    public Card(int id, int hp, int atk, int def, int matk, int mdef)
    {
        this.id = id;
        this.name = "빈 칸";
        this.hp = hp;
        this.atk = atk;
        this.mAtk = matk;
        this.mDef = mdef;
        this.def = def;

        skillNum[0] = 0;
        skillNum[1] = 0;
        skillNum[2] = 0;

        skillValue[0] = 0;
        skillValue[1] = 0;
        skillValue[2] = 0;
    }
        
}

[System.Serializable]
public class Skills
{
    public int num;
    public SkillType skillType;
    public int[] skillValue = new int[5];
    public string skillChecker;
}

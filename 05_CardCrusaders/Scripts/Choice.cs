using DG.Tweening;
using TMPro;
using UnityEngine;

public class Choice : MonoBehaviour
{
    public int choose1;
    public int choose2;

    public GameObject choiceUI;
    public TextMeshProUGUI textChoost1;
    public TextMeshProUGUI textChoost2;
    public TextMeshProUGUI textSkipCost;

    public int choicePercent = 1;

    private void LateUpdate()
    {
        if (choiceUI.activeSelf)
        {
            string desc = GameSetting.instance.language == 0 ? GameSetting.instance.chooseTable[choose1].desc_kr : GameSetting.instance.chooseTable[choose1].desc_en;
            int value = GameSetting.instance.chooseTable[choose1].cost == ChooseType.gold ? GameSetting.instance.chooseTable[choose1].value1 * GameManager.Instance.roundManager.round : GameSetting.instance.chooseTable[choose1].value1;
            int value_ = GameSetting.instance.chooseTable[choose1].gain == ChooseType.gold ? GameSetting.instance.chooseTable[choose1].value2 * GameManager.Instance.roundManager.round : GameSetting.instance.chooseTable[choose1].value2;

            string desc_ = GameSetting.instance.language == 0 ? GameSetting.instance.chooseTable[choose2].desc_kr : GameSetting.instance.chooseTable[choose2].desc_en;
            int value2 = GameSetting.instance.chooseTable[choose2].cost == ChooseType.gold ? GameSetting.instance.chooseTable[choose2].value1 * GameManager.Instance.roundManager.round : GameSetting.instance.chooseTable[choose2].value1;
            int value2_ = GameSetting.instance.chooseTable[choose2].gain == ChooseType.gold ? GameSetting.instance.chooseTable[choose2].value2 * GameManager.Instance.roundManager.round : GameSetting.instance.chooseTable[choose2].value2;

            textChoost1.text = string.Format(desc, value, value_);
            textChoost2.text = string.Format(desc_, value2, value2_);
        }
    }

    public void SkipChoice()
    {
        GameManager.Instance.playerDeck.health -= 1;

        RectTransform rect2 = GameManager.Instance.uiManager.shop.GetComponent<RectTransform>();
        rect2.DOAnchorPos3DY(0f, 0.85f);

        if (GameManager.Instance.shopManager.isLock == false)
        {
            GameManager.Instance.shopManager.RerollShop(false);
        }

        choicePercent = Random.Range(1, 10);
        choiceUI.SetActive(false);
    }

    public void SelectChoose(int num)
    {
        Choose choose = new Choose();
        float gain = 0f;
        bool isSelect = false;

        if (num == 0)
        {
            choose = GameSetting.instance.chooseTable[choose1];
        }
        else
        {
            choose = GameSetting.instance.chooseTable[choose2];
        }
        
        switch (choose.cost)
        {
            case ChooseType.health:
                if (GameManager.Instance.playerDeck.health > choose.value1)
                {
                    GameManager.Instance.playerDeck.health -= choose.value1;
                }
                else
                {
                    return;
                }
                break;

            case ChooseType.gold:
                if (GameManager.Instance.roundManager.money > (choose.value1 * GameManager.Instance.roundManager.round))
                {
                    GameManager.Instance.roundManager.money -= choose.value1 * GameManager.Instance.roundManager.round;
                }
                else
                {
                    return;
                }
                break;

            case ChooseType.cards:
                if (GameManager.Instance.playerDeck.deck.Count > choose.value1)
                {
                    int remove = choose.value1;

                    while (remove > 0)
                    {
                        int removeCard = Random.Range(0, GameManager.Instance.playerDeck.deck.Count);
                        GameManager.Instance.playerDeck.deck.RemoveAt(removeCard);

                        remove -= 1;
                    }
                }
                else
                {
                    return;
                }
                break;

            case ChooseType.P_ATK:
                gain = (choose.value1 + 100) * 0.01f;
                GameManager.Instance.roundManager.enemyGrow.atk *= gain;
                break;

            case ChooseType.P_DEF:
                gain = (choose.value1 + 100) * 0.01f;
                GameManager.Instance.roundManager.enemyGrow.def *= gain;
                break;

            case ChooseType.M_ATK:
                gain = (choose.value1 + 100) * 0.01f;
                GameManager.Instance.roundManager.enemyGrow.mAtk *= gain;
                break;

            case ChooseType.M_DEF:
                gain = (choose.value1 + 100) * 0.01f;
                GameManager.Instance.roundManager.enemyGrow.mDef *= gain;
                break;

            case ChooseType.ALLSTATS:
                gain = (choose.value1 + 100) * 0.01f;
                GameManager.Instance.roundManager.enemyGrow.hp += gain;
                GameManager.Instance.roundManager.enemyGrow.atk += gain;
                GameManager.Instance.roundManager.enemyGrow.def += gain;
                GameManager.Instance.roundManager.enemyGrow.mAtk += gain;
                GameManager.Instance.roundManager.enemyGrow.mDef += gain;
                break;
        }

        switch(choose.gain)
        {
            case ChooseType.health:
                GameManager.Instance.playerDeck.health += choose.value2;
                break;

            case ChooseType.gold:
                GameManager.Instance.roundManager.money += choose.value2 * GameManager.Instance.roundManager.round;
                break;

            case ChooseType.cards:
                GameManager.Instance.roundManager.isStart = choose.value2;
                GameManager.Instance.roundManager.CardDraw();
                isSelect = true;
                break;

            case ChooseType.ALLSTATS:
                gain = (100 - choose.value2) * 0.01f;
                GameManager.Instance.roundManager.enemyGrow.hp *= gain;
                GameManager.Instance.roundManager.enemyGrow.atk *= gain;
                GameManager.Instance.roundManager.enemyGrow.def *= gain;
                GameManager.Instance.roundManager.enemyGrow.mAtk *= gain;
                GameManager.Instance.roundManager.enemyGrow.mDef *= gain;
                break;
        }

        if (isSelect == false)
        {
            RectTransform rect2 = GameManager.Instance.uiManager.shop.GetComponent<RectTransform>();
            rect2.DOAnchorPos3DY(0f, 0.85f);

            if (GameManager.Instance.shopManager.isLock == false)
            {
                GameManager.Instance.shopManager.RerollShop(false);
            }
        }

        GameManager.Instance.roundManager.SetEnemy();
        choicePercent = Random.Range(1, 10);

        choiceUI.SetActive(false);
    }
}

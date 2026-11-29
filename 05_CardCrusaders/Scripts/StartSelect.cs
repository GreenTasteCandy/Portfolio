using TMPro;
using UnityEngine;

public class StartSelect : MonoBehaviour
{
    public TextMeshProUGUI textName;
    public int num;
    public bool isEffect;

    private void LateUpdate()
    {
        if (isEffect)
        {
            if (GameSetting.instance.playerEffect == num)
            {
                textName.color = Color.yellow;
            }
            else
            {
                textName.color = Color.white;
            }

            textName.text = GameSetting.instance.playerEffectName[GameSetting.instance.language][num];
        }
        else
        {
            if (num < 17)
            {
                if (GameSetting.instance.rune == num)
                {
                    textName.color = Color.yellow;
                }
                else
                {
                    textName.color = Color.white;
                }

                textName.text = GameSetting.instance.starterName[GameSetting.instance.language][num];
            }
            else
            {
                if (GameSetting.instance.runeUnlock[num - 17] == false)
                {
                    textName.color = Color.gray;
                    textName.text = GameSetting.instance.wordName[GameSetting.instance.language][39];
                }
                else
                {
                    if (GameSetting.instance.rune == num)
                    {
                        textName.color = Color.yellow;
                    }
                    else
                    {
                        textName.color = Color.white;
                    }
                    textName.text = GameSetting.instance.starterName[GameSetting.instance.language][num];
                }
            }
        }
    }

    public void SelectStarter()
    {
        if (num < 17)
        {
            GameSetting.instance.rune = num;
            Lobby.instance.StarterUISet();
        }
        else
        {
            if (GameSetting.instance.runeUnlock[num - 17] == true)
            {
                GameSetting.instance.rune = num;
                Lobby.instance.StarterUISet();
            }
            else
            {
                if (GameSetting.instance.gem >= 125)
                {
                    GameSetting.instance.gem -= 125;
                    GameSetting.instance.runeUnlock[num - 17] = true;
                    GameSetting.instance.rune = num;
                    Lobby.instance.StarterUISet();
                }
            }
        }
    }

    public void SelectEffect()
    {
        GameSetting.instance.playerEffect = num;
    }
}

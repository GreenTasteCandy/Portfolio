using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RuneSlot : MonoBehaviour
{
    public Image frame;
    public int num;

    public TextMeshProUGUI textRune;
    public Sprite[] frames;

    private void LateUpdate()
    {
        //textRune.text = GameSetting.instance.runeTable[num].name;

        if (GameSetting.instance.rune == num)
        {
            frame.sprite = frames[0];
        }
        else
        {
            frame.sprite = frames[1];
        }

    }

    public void Slot()
    {
        Lobby.instance.runeManager.num = num;
    }
}

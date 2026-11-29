using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WallpaperSlot : MonoBehaviour
{
    public Image frame;
    public Image icon;
    public int num;

    public Sprite[] frames;

    private void LateUpdate()
    {
        icon.sprite = GameSetting.instance.sprites[GameSetting.instance.wallpaperTable.wallpapers[num].nameNum];

        if (GameSetting.instance.wallpaper == num)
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
        Lobby.instance.wallpaperManager.num = num;
    }
}

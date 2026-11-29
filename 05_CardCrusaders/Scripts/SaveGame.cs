#if UNITY_ANDROID
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif
using UnityEngine;

public class SaveGame : MonoBehaviour
{
    public static SaveGame Ins;

    private void Awake()
    {
        Ins = this;
    }

    public void SaveCloud()
    {
#if UNITY_ANDROID
        PlayGamesPlatform.Instance.Authenticate((status) =>
        {
            if (status == SignInStatus.Success)
            {
                PlayerData data = new PlayerData();

                data.gem = GameSetting.instance.gem;
                data.isTutorial = GameSetting.instance.isTutorial;
                data.wallpaper = GameSetting.instance.wallpaper;
                data.rune = GameSetting.instance.rune;

                data.language = GameSetting.instance.language;
                data.isBattle = GameSetting.instance.isBattle;
                data.bgmVolume = GameSetting.instance.bgmVolume;
                data.bgsVolume = GameSetting.instance.bgsVolume;
                data.sfxVolume = GameSetting.instance.sfxVolume;

                data.wallpapers = new bool[GameSetting.instance.wallpapers.Count];
                data.records = new int[GameSetting.instance.records.Count];
                data.runeUnlock = new bool[GameSetting.instance.runeUnlock.Count];

                for (int i = 0; i < GameSetting.instance.wallpapers.Count; i++)
                {
                    data.wallpapers[i] = GameSetting.instance.wallpapers[i];
                }

                for (int i = 0; i < GameSetting.instance.records.Count; i++)
                {
                    data.records[i] = GameSetting.instance.records[i];
                }

                for (int i = 0; i < GameSetting.instance.runeUnlock.Count; i++)
                {
                    data.runeUnlock[i] = GameSetting.instance.runeUnlock[i];
                }

                string saveData = JsonUtility.ToJson(data);

                GPGSBinder.Inst.SaveCloud("UserData", saveData);
            }
        });
#endif
    }
}

[System.Serializable]
public class PlayerData
{
    public int gem;
    public bool isTutorial;
    public int wallpaper;
    public int rune;

    public int language;
    public bool isBattle;
    public float bgmVolume = 1.0f;
    public float bgsVolume = 1.0f;
    public float sfxVolume = 1.0f;

    public bool[] wallpapers;
    public int[] records;
    public bool[] runeUnlock;
}
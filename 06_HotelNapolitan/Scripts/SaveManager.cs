using DG.Tweening.Core.Easing;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    EventSystem[] eventSystems;

    private void Start()
    {
        EventSystem[] mapEvents = GetComponentsInChildren<EventSystem>();
        eventSystems = GetComponentsInChildren<EventSystem>();

        Debug.Log(eventSystems.Length);

        if (GameSetting.Inst.isLoaded == true)
        {
            LoadGame();
            GameSetting.Inst.isLoaded = false;
        }

        GameManager.Inst.OpningTalk();
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData();

        saveData.eventCheck = new List<bool>();
        saveData.eventEnable = new List<bool>();

        foreach (var eventSystem in eventSystems)
        {
            saveData.eventCheck.Add(eventSystem.isCheck);
            saveData.eventEnable.Add(eventSystem.gameObject.activeSelf);
        }

        saveData.saveTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        saveData.sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        saveData.countValue = GameManager.Inst.countValue;

        saveData.isStartEvent = GameManager.Inst.talkManager.startTalk == -1;
        saveData.playerPosition = GameManager.Inst.respawnPoint;

        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(GameSetting.Inst.path, json);

        Debug.Log("Game Saved");
    }

    public void LoadGame()
    {
        string json = File.ReadAllText(GameSetting.Inst.path);

        SaveData saveData = new SaveData();
        saveData = JsonUtility.FromJson<SaveData>(json);

        int num = 0;

        foreach (EventSystem events in eventSystems)
        {
            events.Setup(saveData.eventCheck[num], saveData.eventEnable[num]);
            num++;
        }

        GameManager.Inst.countValue = saveData.countValue;

        GameManager.Inst.talkManager.startTalk = saveData.isStartEvent == true ? -1 : GameManager.Inst.talkManager.startTalk;
        GameManager.Inst.player.transform.position = saveData.playerPosition;

        Debug.Log("Game Loaded");
    }
}

[System.Serializable]
public class SaveData
{
    public string saveTime;
    public string sceneName;

    public int countValue = 0;

    public bool isStartEvent;
    public Vector2 playerPosition;
    public List<bool> eventCheck;
    public List<bool> eventEnable;
}

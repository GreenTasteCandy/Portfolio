using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueTable
{
    public List<Dialogue> datas;
}

public enum PortraitType { None = 0, Active, Deactive, Think }
public enum TalkMode { None = 0, Normal, Think, Flashback }

[System.Serializable]
public class PortraitData
{
    public Sprite[] portraits;

    public PortraitType[] portraitTypes;
}

[System.Serializable]
public class Dialogue
{
    public List<PortraitData> portraitData;
    public List<TalkMode> talkMode;
    public List<string> background;
    public List<int> nameNumber;
    public List<string> text_kr;
    public List<string> text_en;
}
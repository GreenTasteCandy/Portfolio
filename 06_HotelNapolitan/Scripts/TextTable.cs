using UnityEngine;

[CreateAssetMenu(fileName = "TextTable", menuName = "Scriptable Objects/TextTable")]
public class TextTable : ScriptableObject
{
    public TextData[] data;

}

[System.Serializable]
public class TextData
{
    public string[] lang_kr;
    public string[] lang_en;
}
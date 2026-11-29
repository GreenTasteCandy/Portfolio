using System.Text;
using UnityEngine;

public enum RuneType { None = 0, Gold, Reward, Recruit, Counter, Shopkeeper, Upgrade }

[CreateAssetMenu]
public class Rune : ScriptableObject
{
    public RuneState[] runes;
}

[System.Serializable]
public class RuneState
{
    public int num;
    public string name;
    public string desc;
    public int[] value = new int[5];
    public bool isRandom;
}
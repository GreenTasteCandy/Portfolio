using UnityEngine;

[CreateAssetMenu(fileName = "WallpaperTable", menuName = "Scriptable Objects/WallpaperTable")]
public class WallpaperTable : ScriptableObject
{
    public Wallpaper[] wallpapers;
}

[System.Serializable]
public class Wallpaper
{
    public int nameNum;
    public CardRank rank;
    public int price;
}
using UnityEngine;
public static class Save {
    public static readonly string[] Names = { "Falcon GT", "Viper RS", "Phantom X" };
    public static readonly int[] Prices = { 0, 3000, 8000 };
    public static int Coins { get => PlayerPrefs.GetInt("coins", 1000); set { PlayerPrefs.SetInt("coins", value); PlayerPrefs.Save(); } }
    public static int Car { get => PlayerPrefs.GetInt("car", 0); set => PlayerPrefs.SetInt("car", value); }
    public static int ColorIndex { get => PlayerPrefs.GetInt("color", 0); set => PlayerPrefs.SetInt("color", value); }
    public static bool Owns(int i) => i == 0 || PlayerPrefs.GetInt("own" + i, 0) == 1;
    public static int Level(string kind) => PlayerPrefs.GetInt(kind + Car, 0);
    public static bool Spend(int cost) { if (Coins < cost) return false; Coins -= cost; return true; }
}

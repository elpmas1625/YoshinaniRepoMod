using BepInEx;
using HarmonyLib;
using BepInEx.Logging;


namespace YoshinaniRepoMod
{
    [BepInPlugin(
        "com.yoshinani.repo.mod",
        "YoshinaniRepoMod",
        "1.0.0"
    )]
    public class YoshinaniRepoMod : BaseUnityPlugin
    {
        // プラグイン共有のロガーを公開（パッチから参照するため）
        public static ManualLogSource Log;

        private readonly Harmony harmony = new Harmony("com.yoshinani.repo.mod");

        private void Awake()
        {
            // BaseUnityPlugin の Logger を静的フィールドに設定
            Log = Logger;

            Log.LogInfo("YoshinaniRepoMod loaded!");

            harmony.PatchAll();
        }
    }
}

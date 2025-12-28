using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BepInEx.Logging;

namespace YoshinaniRepoMod.Patches
{
    [HarmonyPatch(typeof(StatsManager), "ItemPurchase")]
    internal class YoshinaniShop
    {
        static bool Prefix(StatsManager __instance, string itemName)
        {
            if (SemiFunc.IsMasterClientOrSingleplayer())
            {
                YoshinaniRepoMod.Log?.LogInfo($"YoshinaniShop: Prefix executed — itemName = '{itemName ?? "<null>"}'");

                // itemName が "Item Upgrade" で始まるかの条件式
                if (itemName != null && itemName.StartsWith("Item Upgrade"))
                {
                    // 必要ならここでアップグレード用の特別処理を行う
                    var players = SemiFunc.PlayerGetAll();

                    __instance.itemsPurchased[itemName] += players.Count - 1;
                    __instance.itemsPurchasedTotal[itemName] += players.Count - 1;
                }
            }

            return true;
        }
    }
}

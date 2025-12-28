using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoshinaniRepoMod.Patches
{
    [HarmonyPatch(typeof(StatsManager), "RunStartStats")]
    internal class AddCartSmall
    {

        static void Postfix(StatsManager __instance)
        {
            if (SemiFunc.IsMasterClientOrSingleplayer())
            {
                YoshinaniRepoMod.Log?.LogInfo("AddCartSmall: Postfix executed — adding 'Cart Small' to starting items.");

                __instance.itemsPurchased["Item Cart Small"] = 1;
                __instance.itemsPurchasedTotal["Item Cart Small"] = 1;
            }
        }
    }
}

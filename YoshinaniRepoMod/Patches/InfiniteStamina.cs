using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HarmonyLib;

namespace YoshinaniRepoMod.Patches
{
    [HarmonyPatch(typeof(PlayerController))]
    internal class InfiniteStamina
    {
        //[HarmonyPatch("Update")]
        //[HarmonyPatch("FixedUpdate")]
        //[HarmonyPostfix]
        //private static void InfiniteStaminaPatch(PlayerController __instance)
        //{
        //    if (__instance.sprinting)
        //    {
        //        __instance.EnergyCurrent = __instance.EnergyStart;
        //    }
        //    else if (__instance.Sliding)
        //    {
        //        __instance.EnergyCurrent = __instance.EnergyStart;
        //    }
        //}
    }
}
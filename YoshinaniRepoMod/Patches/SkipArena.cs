using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BepInEx.Logging;

namespace YoshinaniRepoMod.Patches
{
    [HarmonyPatch(typeof(Arena), "Awake")]
    class SkipArena
    {
        static bool Prefix(Arena __instance)
        {
            if (SemiFunc.IsMasterClientOrSingleplayer())
            {
                YoshinaniRepoMod.Log?.LogInfo("SkipArena: Prefix executed — skipping ArenaInit.");
                RunManager.instance.ChangeLevel(_completedLevel: false, _levelFailed: true);
            }

            return true;
        }
    }
}

using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;
using Silksong.FsmUtil;
using static Silksong.FishingQoL.FishingQoLPlugin;

namespace Silksong.FishingQoL;

[HarmonyPatch(typeof(ReelbugGroup), nameof(ReelbugGroup.GetReelbug))]
static class ProbabilityPatch
{
    [HarmonyPrefix]
    static void Prefix(ReelbugGroup __instance, out ReelbugGroup.ReelbugProbability[] __state)
    {
        __state = null!;

        if (OnlyFish.Value == FishingMode.Vanilla)
            return;

        ReelbugGroup.ReelbugProbability[] filtered = [];

        if (OnlyFish.Value == FishingMode.UndiscoveredOnly)
            filtered = [.. __instance.reelbugGroup.Where(r =>
            {
                var item = r.Reelbug.GetCollectibleItem();
                return item != null && item.GetSavedAmount() < 1;
            })];
        else
            filtered = [.. __instance.reelbugGroup.Where(r => !r.Reelbug.name.StartsWith("Junk"))];

        /*
        if (filtered.Length == 0)
            return; */

        __state = __instance.reelbugGroup;
        __instance.reelbugGroup = filtered;
    }

#pragma warning disable HARMONIZE004 // Undefined patch type ???

    [HarmonyFinalizer]
    static void Finalizer(ReelbugGroup __instance, ReelbugGroup.ReelbugProbability[] __state)
    {
        if (__state != null)
            __instance.reelbugGroup = __state;
    }
    
#pragma warning restore HARMONIZE004 // Undefined patch type
}


[HarmonyPatch(typeof(PlayMakerFSM), nameof(PlayMakerFSM.Awake))]
static class FSMPatch
{
    [HarmonyPostfix]
    static void Postfix(PlayMakerFSM __instance)
    {
        if (__instance is { name: "Linecaster Lure(Clone)", FsmName: "Control" } fsm)
        {
            var state = fsm.Fsm.GetState("Tool Attraction Check - Interest");
            
            if (FasterFishing.Value < 0.7f)
                fsm.GetLastActionOfType<SetFloatValue>("Low Interest")?.floatValue = 20f; // 24

            var waitMin = fsm.FindFloatVariable("Wait Min");
            var waitMax = fsm.FindFloatVariable("Wait Max");

            state.InsertMethod(0, () =>
            {
                waitMin?.Value *= FasterFishing.Value;
                waitMax?.Value *= FasterFishing.Value;
            });

            if (!SkipNibbles.Value)
                return;

            // Disable fake nibbles
            fsm.GetFirstActionOfType<WaitRandom>("Wait For Reelbug")!.Enabled = false;

            // Disable real nibbles
            var compare = fsm.GetFirstActionOfType<IntCompare>("Nibble");
            compare!.greaterThan = compare.equal;
        }
    }
}
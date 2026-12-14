namespace Silksong.FishingQoL.Patches;

[HarmonyPatch(typeof(PlayMakerFSM), nameof(PlayMakerFSM.Awake))]
static class SpeedAndNibbles
{
    [HarmonyPostfix]
    static void Postfix(PlayMakerFSM __instance)
    {
        if (__instance is not { name: "Linecaster Lure(Clone)", FsmName: "Control" } fsm)
            return;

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

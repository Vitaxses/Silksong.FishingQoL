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

        bool IsJunk(Reelbug reelbug) => reelbug.name.StartsWith("Junk") && reelbug.behaviour is Reelbug.ReelbugBehaviour.Junk or Reelbug.ReelbugBehaviour.Currency;

        ReelbugGroup.ReelbugProbability[] filtered = [];
        
        if (OnlyFish.Value == FishingMode.UndiscoveredOnly)
            filtered = [.. __instance.reelbugGroup.Where(r => !IsJunk(r.Reelbug) && (r.Reelbug.GetCollectibleItem() is not CollectableItemReelbug cir || !cir.IsListedInCollection()))];
        else
            filtered = [.. __instance.reelbugGroup.Where(r => !IsJunk(r.Reelbug))];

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

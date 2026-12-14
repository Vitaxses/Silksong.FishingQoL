using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

namespace Silksong.FishingQoL;

[BepInDependency(FsmUtil.Plugin.Id)]
[BepInAutoPlugin(id: "io.github.vitaxses.fishingqol")]
public partial class FishingQoLPlugin : BaseUnityPlugin
{
    public static ConfigEntry<FishingMode> OnlyFish;
    public static ConfigEntry<float> FasterFishing;
    public static ConfigEntry<bool> SkipNibbles;
    public static ConfigEntry<bool> ChangeLureAnytime;

    private void Awake()
    {
        new Harmony(Id).PatchAll();

        OnlyFish = Config.Bind("General", "Mode", FishingMode.NoJunk);
        FasterFishing = Config.Bind("General", "Wait Time Multiplier", 0.5f);
        SkipNibbles = Config.Bind("General", "Skip Nibbles", false);
        ChangeLureAnytime = Config.Bind("General", "Change Lure Anytime", true);

        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }

    public enum FishingMode
    {
        Vanilla,
        NoJunk,
        UndiscoveredOnly
    }
}

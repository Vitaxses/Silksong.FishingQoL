using TeamCherry.Localization;

namespace Silksong.FishingQoL.Patches;

[HarmonyPatch(typeof(InventoryItemToolBase), nameof(InventoryItemToolBase.DoExtraPress))]
static class ChangeLureAnytimePatch
{
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Callvirt && instruction.operand is MethodInfo m && m.Name == nameof(InventoryItemToolManager.CanChangeEquips))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0, null);
                yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ChangeLureAnytimePatch), nameof(CanChangeEquips)));
            }
            else yield return instruction;
        }
    }

#pragma warning disable HARMONIZE004 // Undefined patch type

    public static bool CanChangeEquips(InventoryItemToolManager manager, ToolItemType type, InventoryItemToolManager.CanChangeEquipsTypes changeType, LocalisedString benchMsgOverride, InventoryItemToolBase instance)
    {
        if (instance.ItemData is ToolItemCycleState item && item.name == "Linecaster" && ChangeLureAnytime.Value)
            return true;

        return manager.CanChangeEquips(type, changeType, benchMsgOverride);  
    }
    
#pragma warning restore HARMONIZE004 // Undefined patch type
}

[HarmonyPatch(typeof(InventoryItemToolManager), nameof(InventoryItemToolManager.SetDisplay), [typeof(InventoryItemSelectable)])]
static class SetPromptAlpha
{
    [HarmonyPostfix]
    static void Postfix(InventoryItemToolManager __instance, InventoryItemSelectable selectable)
    {
		if (!__instance.showCustomTogglePrompt || selectable is not InventoryItemToolBase invToolBase)
            return;

        if (invToolBase.ItemData is ToolItemCycleState item && item.name == "Linecaster" && ChangeLureAnytime.Value)
            __instance.customTogglePrompt.AlphaSelf = 1f;
    }
}
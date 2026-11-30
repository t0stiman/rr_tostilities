using HarmonyLib;

namespace tostilities.Patches;

[HarmonyPatch(typeof(UI.GameInput))]
class GameInput_Patches
{
	[HarmonyPrefix]
	[HarmonyPatch(nameof(UI.GameInput.Update))]
	static void Update_Prefix()
	{
		DamageRegistrar.Instance.Update();
	}
	
	/// <summary>
	/// Bunny hop
	/// </summary>
	[HarmonyPrefix]
	[HarmonyPatch(nameof(UI.GameInput.JumpDown), MethodType.Getter)]
	static bool JumpDown_Prefix(UI.GameInput __instance, ref bool __result)
	{
		if (!ModEntryPoint.MySettings!.EnableBunnyHopping)
		{
			return Constants.EXECUTE_ORIGINAL;
		}

		__result = __instance._jumpAction.IsPressed();
		
		return Constants.SKIP_ORIGINAL;
	}
}
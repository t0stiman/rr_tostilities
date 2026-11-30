using System;
using HarmonyLib;
using Network;

namespace tostilities.Patches;

[HarmonyPatch(typeof(Model.Car))]
class Car_Patches
{
	/// <summary>
	/// Disable damage, report damage
	/// </summary>
	[HarmonyPrefix]
	[HarmonyPatch(nameof(Model.Car.ApplyConditionDelta))]
	static bool ApplyConditionDelta_Prefix(float delta, Model.Car __instance)
	{
		//delta > 0 means repairing, < 0 means damaging
		if (delta >= 0.0) // repair
		{
			return Constants.EXECUTE_ORIGINAL;
		}

		if (ModEntryPoint.MySettings!.DisableDamage)
		{
			return Constants.SKIP_ORIGINAL;
		}

		if (ModEntryPoint.MySettings.ReportDamage)
		{
			DamageRegistrar.Instance.AddDamageEntry(__instance.id, __instance.DisplayName, DateTime.Now, Math.Abs(delta));
		}
		
		return Constants.EXECUTE_ORIGINAL;
	}
	
	/// <summary>
	/// Disable derailments, report derailments
	/// </summary>
	[HarmonyPrefix]
	[HarmonyPatch(nameof(Model.Car.ApplyDerailmentDelta))]
	static bool ApplyDerailmentDelta_Prefix(float delta, Model.Car __instance)
	{
		// delta > 0 means derailment, < 0 means rerailment
		if (delta <= 0.0) // re-rail
		{
			return Constants.EXECUTE_ORIGINAL;
		}

		if (ModEntryPoint.MySettings!.DisableDerailing)
		{
			return Constants.SKIP_ORIGINAL;
		}

		if (ModEntryPoint.MySettings.ReportDamage && !__instance.IsDerailed)
		{
			Multiplayer.Broadcast($"{__instance.DisplayName} derailed!");
		}

		return Constants.EXECUTE_ORIGINAL;
	}
}



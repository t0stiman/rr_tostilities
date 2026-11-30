using HarmonyLib;
using Model;
using Model.Physics;

namespace tostilities.Patches;

[HarmonyPatch(typeof(PGSIntegrationSet))]
class PGSIntegrationSet_Patches
{
	/// <summary>
	/// Super-human strength
	/// </summary>
	[HarmonyPrefix]
	[HarmonyPatch(nameof(PGSIntegrationSet.AddVelocityToCar))]
	static void AddVelocityToCar_Prefix(PGSIntegrationSet __instance, Car car, ref float velocity, ref float maxVelocity)
	{
		if (ModEntryPoint.MySettings!.DisablePushSpeedDistanceLimiter)
		{
			maxVelocity = 9999;
		}
		
		velocity *= ModEntryPoint.MySettings.PushForceMultiplier;
	}
}
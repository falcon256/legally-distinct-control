using System;
using HarmonyLib;
using UnityEngine;

namespace GroundControlRts;

[HarmonyPatch]
internal static class CommanderSupplyHeliPatches
{
    [HarmonyPatch(typeof(CameraStateManager), "LateUpdate")]
    [HarmonyPostfix]
    private static void CameraLateUpdatePostfix(CameraStateManager __instance)
    {
        CommanderCameraFollowService.ApplyCommanderLatePose(__instance);
    }

    [HarmonyPatch(typeof(FactionHQ), nameof(FactionHQ.RegisterFactionUnit))]
    [HarmonyPostfix]
    private static void RegisterFactionUnitPostfix(FactionHQ __instance, Unit unit)
    {
        CommanderSupplyHeliService.NotifyFactionUnitRegistered(__instance, unit);
    }


    [HarmonyPatch(typeof(AIHeloTransportState), nameof(AIHeloTransportState.FixedUpdateState))]
    [HarmonyPrefix]
    private static void TransportFixedUpdatePrefix(AIHeloTransportState __instance)
    {
        CommanderSupplyHeliService.TryOverrideTransportTarget(__instance);
        CommanderSupplyHeliService.TickHoverUnload(__instance);
    }

    [HarmonyPatch(typeof(AIHeloTransportState), "ChooseMission")]
    [HarmonyPrefix]
    private static bool ChooseMissionPrefix(AIHeloTransportState __instance, Aircraft ___aircraft, ref WeaponStation ___cargoWeaponStation)
    {
        return !CommanderSupplyHeliService.BeginAssignedRun(__instance, ___aircraft, ref ___cargoWeaponStation);
    }

    [HarmonyPatch(typeof(AIHeloTransportState), "ChooseTransportMode")]
    [HarmonyPrefix]
    private static bool ChooseModePrefix(AIHeloTransportState __instance, Aircraft ___aircraft)
    {
        return ___aircraft == null || ___aircraft.disabled
            || !CommanderSupplyHeliService.TryOverrideTransportTarget(__instance);
    }

    [HarmonyPatch(typeof(AIHeloTransportState), "RunTransportMode")]
    [HarmonyPrefix]
    private static bool RunModePrefix(AIHeloTransportState __instance, Aircraft ___aircraft, ref float ___targetAlt)
    {
        return !CommanderSupplyHeliService.FlyAssignedRoute(__instance, ___aircraft, ref ___targetAlt);
    }

    [HarmonyPatch(typeof(AIHeloTransportState), "EjectionCheck")]
    [HarmonyPrefix]
    private static bool EjectionCheckPrefix(AIHeloTransportState __instance)
    {
        return !CommanderSupplyHeliService.ShouldSuppressAssignedEjection(__instance);
    }

    [HarmonyPatch(typeof(AIHeloTransportState), nameof(AIHeloTransportState.LeaveState))]
    [HarmonyPostfix]
    private static void LeaveStatePostfix(AIHeloTransportState __instance)
    {
        CommanderSupplyHeliService.NotifyTransportStateLeft(__instance);
    }

    [HarmonyPatch(typeof(AIHeloTransportState), "DeployCargo")]
    [HarmonyPrefix]
    private static bool DeployCargoPrefix(AIHeloTransportState __instance)
    {
        return !CommanderSupplyHeliService.TryDeployAssignedCargo(__instance);
    }

    [HarmonyPatch(typeof(Pilot), nameof(Pilot.SwitchState))]
    [HarmonyPrefix]
    private static bool SwitchStatePrefix(Pilot __instance, PilotBaseState state)
    {
        return !CommanderSupplyHeliService.ShouldDelayCargoTakeoff(__instance, state);
    }

    [HarmonyPatch(typeof(Aircraft), nameof(Aircraft.ReturnToInventory))]
    [HarmonyPostfix]
    private static void ReturnToInventoryPostfix(Aircraft __instance)
    {
        CommanderSupplyHeliService.NotifyAircraftReturned(__instance);
    }

    [HarmonyPatch(typeof(AIHeloLandingState), nameof(AIHeloLandingState.EnterState))]
    [HarmonyPostfix]
    private static void HeloLandingEnterStatePostfix(AIHeloLandingState __instance)
    {
        CommanderSupplyHeliService.TryOverrideAssignedReturnAirbase(__instance);
    }

    [HarmonyPatch(typeof(AIHeloCombatState), nameof(AIHeloCombatState.EnterState))]
    [HarmonyPostfix]
    private static void HeloCombatEnterStatePostfix(AIHeloCombatState __instance)
    {
        CommanderSupplyHeliService.TryOverrideAssignedNearestAirbase(__instance);
    }

    [HarmonyPatch(typeof(PilotBaseState), "FindNearestAirbase")]
    [HarmonyPostfix]
    private static void FindNearestAirbasePostfix(PilotBaseState __instance)
    {
        CommanderSupplyHeliService.TryOverrideAssignedNearestAirbase(__instance);
    }

    [HarmonyPatch(typeof(Spawner), nameof(Spawner.SpawnUnit), new[] { typeof(UnitDefinition), typeof(Vector3), typeof(Quaternion), typeof(Vector3), typeof(Unit), typeof(NuclearOption.Networking.Player) })]
    [HarmonyPostfix]
    private static void CargoSpawned(Unit __4, Unit __result)
    {
        if (__4 is Aircraft aircraft && (__result is GroundVehicle || __result is Container))
        {
            CommanderSupplyHeliService.NotifyCargoActivated(aircraft, __result);
        }
    }

    [HarmonyPatch(
        typeof(AutopilotHelo),
        nameof(AutopilotHelo.AutoAim),
        new Type[] { typeof(GlobalPosition), typeof(float), typeof(Vector3), typeof(Vector3), typeof(bool) })]
    [HarmonyPrefix, HarmonyPriority(Priority.Last)]
    private static void HeloAutoAimPrefix(
        AutopilotHelo __instance,
        ref GlobalPosition __0,
        ref float altitudeHold,
        ref bool followTerrain)
    {
        CommanderSupplyHeliService.PrepareAssignedTerrainFlight(
            __instance,
            ref __0,
            ref altitudeHold,
            ref followTerrain);
    }

    [HarmonyPatch(
        typeof(AutopilotTiltwing),
        nameof(AutopilotTiltwing.AutoAim),
        new Type[] { typeof(GlobalPosition), typeof(float), typeof(Vector3), typeof(Vector3), typeof(bool) })]
    [HarmonyPrefix, HarmonyPriority(Priority.Last)]
    private static void TiltwingAutoAimPrefix(
        AutopilotTiltwing __instance,
        ref GlobalPosition __0,
        ref float altitudeHold,
        ref bool followTerrain)
    {
        CommanderSupplyHeliService.PrepareAssignedTerrainFlight(
            __instance,
            ref __0,
            ref altitudeHold,
            ref followTerrain);
    }

    [HarmonyPatch(typeof(Autopilot), nameof(Autopilot.Hover))]
    [HarmonyPrefix]
    private static void HoverPrefix(Autopilot __instance, GlobalPosition __0, ref float altitudeHold)
    {
        CommanderSupplyHeliService.HoldCargoRunHoverClearance(__instance, __0, ref altitudeHold);
    }

    [HarmonyPatch(typeof(SwivelDuctSystem), "FixedUpdate")]
    [HarmonyPrefix]
    private static void SwivelDuctFixedUpdatePrefix(SwivelDuctSystem __instance)
    {
        CommanderSupplyHeliService.ForceAssignedVerticalTakeoff(__instance);
    }
}

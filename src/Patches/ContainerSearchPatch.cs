// Copyright (c) 2026 moon11yy
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using Comfort.Common;
using EFT.InventoryLogic.Operations;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using SPTushonka.Reflection.Patching;

namespace LootSearchSpeed.Patches;

internal static class ContainerSearchPatch
{
    private const int VanillaOpeningDelayMs = 2000;

    [ThreadStatic]
    private static bool _openingDelayPending;

    [ThreadStatic]
    private static bool _revealDelayPending;

    internal static void Apply()
    {
        new InitialDelayPatch().Enable();
        new SearchStartPatch().Enable();
        new RevealDelayPatch().Enable();
        new DiscoverItemPatch().Enable();
        new SinglePlayerDiscoverItemPatch().Enable();
        new UnknownItemPatch().Enable();
    }

    private static int ScaleDelay(int milliseconds, float setting)
    {
        if (milliseconds <= 0 || setting == ModConfig.VanillaDelaySetting)
            return milliseconds;

        // Positive game delays keep their asynchronous boundary even at a setting of zero.
        return (int)Math.Clamp(milliseconds * ((double)setting / ModConfig.VanillaDelaySetting), 1, int.MaxValue);
    }

    // The single-player override calls the base method, which starts Open on the same
    // stack. Scope the timing hook here so IL2CPP owns the async state and cancellation.
    private sealed class SearchStartPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(ActiveSearchContentOperation).GetMethod(
                nameof(ActiveSearchContentOperation.ExecuteInternal), [typeof(Callback)])!;

        [PatchPrefix]
        private static void Prefix(out bool __state)
        {
            __state = _openingDelayPending;
            _openingDelayPending = true;
        }

        [PatchFinalizer]
        private static void Finalizer(bool __state) => _openingDelayPending = __state;
    }

    // SearchContent checks for an unknown item before starting its timer and again
    // before revealing the item. Both paths consume this marker within the same stack.
    private sealed class UnknownItemPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(ActiveSearchContentOperation).GetMethod(nameof(ActiveSearchContentOperation.TryFindUnknownItem))!;

        [PatchPostfix]
        private static void Postfix(ActiveSearchContentOperation __instance, bool __result)
        {
            _openingDelayPending = false;
            _revealDelayPending = __result && !__instance.Instant;
        }
    }

    private sealed class DiscoverItemPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(ActiveSearchContentOperation).GetMethod(nameof(ActiveSearchContentOperation.DiscoverItem))!;

        [PatchPrefix]
        private static void Prefix() => _revealDelayPending = false;
    }

    private sealed class SinglePlayerDiscoverItemPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(SinglePlayerSearchContentOperation).GetMethod(nameof(SinglePlayerSearchContentOperation.DiscoverItem))!;

        [PatchPrefix]
        private static void Prefix() => _revealDelayPending = false;
    }

    private sealed class InitialDelayPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(Task).GetMethod(nameof(Task.Delay), [typeof(int)])!;

        [PatchPrefix]
        private static void Prefix(ref int __0)
        {
            if (_openingDelayPending && __0 == VanillaOpeningDelayMs)
            {
                _openingDelayPending = false;
                __0 = ScaleDelay(__0, ModConfig.InitialSearchDelayMultiplier.Value);
            }
        }
    }

    private sealed class RevealDelayPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(Task).GetMethod(nameof(Task.Delay), [typeof(int), typeof(CancellationToken)])!;

        [PatchPrefix]
        private static void Prefix(ref int __0)
        {
            if (!_revealDelayPending)
                return;

            _revealDelayPending = false;
            __0 = ScaleDelay(__0, ModConfig.ItemRevealDelayMultiplier.Value);
        }
    }
}

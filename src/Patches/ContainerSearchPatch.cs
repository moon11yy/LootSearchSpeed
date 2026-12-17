// Copyright (c) 2026 moon11yy
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic.Operations;
using HarmonyLib;
using LootSearchSpeed.Core;
using LootSearchSpeed.Utils;

namespace LootSearchSpeed.Patches;

internal sealed class ContainerSearchPatch : BasePatch
{
    private const int VanillaInitialSearchDelayMs = 2000;
    private const float MillisecondsPerSecond = 1000f;

    private static readonly MethodInfo Delay = typeof(Task).GetMethod(nameof(Task.Delay), new[] { typeof(int) })!;

    public ContainerSearchPatch(Harmony harmony) : base(harmony)
    {
    }

    internal override void Apply()
    {
        PatchAsyncMethod(nameof(ActiveSearchContentOperation.Open), nameof(InitialDelayTranspiler));
        PatchAsyncMethod(nameof(ActiveSearchContentOperation.SearchContent), nameof(ItemRevealDelayTranspiler));
    }

    private void PatchAsyncMethod(string methodName, string transpilerName)
    {
        Type operation = typeof(ActiveSearchContentOperation);
        MethodInfo? method = operation.GetMethod(methodName, Type.EmptyTypes);
        Type? stateMachine = method?.GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType;
        MethodInfo? moveNext = stateMachine?.GetMethod(
            "MoveNext", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (moveNext == null)
        {
            Log.Warning($"Could not find the async search target {operation.Name}.{methodName}.");
            return;
        }

        Harmony.Patch(moveNext, transpiler: new HarmonyMethod(typeof(ContainerSearchPatch), transpilerName));
    }

    private static IEnumerable<CodeInstruction> InitialDelayTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return ReplaceDelayConstant(
            instructions,
            delayIndexOffset: 1,
            matches: (code, i) => code[i].opcode == OpCodes.Ldc_I4 &&
                code[i].operand is int value && value == VanillaInitialSearchDelayMs,
            replacementName: nameof(GetInitialSearchDelayMs),
            phase: "Initial search");
    }

    private static IEnumerable<CodeInstruction> ItemRevealDelayTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        return ReplaceDelayConstant(
            instructions,
            delayIndexOffset: 3,
            matches: (code, i) => code[i].opcode == OpCodes.Ldc_R4 &&
                code[i].operand is float value && value == MillisecondsPerSecond &&
                code[i + 1].opcode == OpCodes.Mul && code[i + 2].opcode == OpCodes.Conv_I4,
            replacementName: nameof(GetItemRevealMillisecondsPerSecond),
            phase: "Item reveal");
    }

    private static IEnumerable<CodeInstruction> ReplaceDelayConstant(
        IEnumerable<CodeInstruction> instructions,
        int delayIndexOffset,
        Func<IReadOnlyList<CodeInstruction>, int, bool> matches,
        string replacementName,
        string phase)
    {
        var code = instructions.ToList();
        int matchIndex = -1;
        int matchCount = 0;
        for (int i = 0; i < code.Count - delayIndexOffset; i++)
        {
            CodeInstruction delayCall = code[i + delayIndexOffset];
            if (delayCall.opcode == OpCodes.Call && Equals(delayCall.operand, Delay) && matches(code, i))
            {
                matchIndex = i;
                matchCount++;
            }
        }

        if (matchCount != 1)
        {
            Log.Warning($"{phase} timing patch skipped. Expected one matching delay, found {matchCount}.");
            return code;
        }

        // Change the instruction in place to preserve its branch labels and exception block markers.
        CodeInstruction constant = code[matchIndex];
        constant.opcode = OpCodes.Call;
        constant.operand = typeof(ContainerSearchPatch).GetMethod(replacementName, BindingFlags.Static | BindingFlags.NonPublic);
        Log.Info($"{phase} timing patch applied.");
        return code;
    }

    private static int GetInitialSearchDelayMs()
    {
        return (int)(VanillaInitialSearchDelayMs * ModConfig.InitialSearchDelayMultiplier.Value);
    }

    private static float GetItemRevealMillisecondsPerSecond()
    {
        return MillisecondsPerSecond * ModConfig.ItemRevealDelayMultiplier.Value;
    }
}

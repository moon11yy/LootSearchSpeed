using System;
using BepInEx.Configuration;

namespace LootSearchSpeed;

internal static class ModConfig
{
    internal const float VanillaDelaySetting = 0.5f;

    internal static ConfigEntry<float> InitialSearchDelayMultiplier = null!;
    internal static ConfigEntry<float> ItemRevealDelayMultiplier = null!;

    internal static void Init(ConfigFile config)
    {
        InitialSearchDelayMultiplier = config.Bind(
            "Search Speed",
            "InitialSearchDelayMultiplier",
            VanillaDelaySetting,
            new ConfigDescription(
                "Controls the initial 'Searching...' delay. 0.5 = vanilla, 0.0 = no perceptible wait, 2.0 = four times the vanilla delay. Step: 0.1.",
                new TenthStepRange()));

        ItemRevealDelayMultiplier = config.Bind(
            "Search Speed",
            "ItemRevealDelayMultiplier",
            VanillaDelaySetting,
            new ConfigDescription(
                "Controls the delay before each item is revealed. 0.5 = vanilla, 0.0 = no perceptible wait, 2.0 = four times the vanilla delay. Step: 0.1.",
                new TenthStepRange()));
    }

    private sealed class TenthStepRange() : AcceptableValueRange<float>(0f, 2f)
    {
        public override object Clamp(object value) =>
            MathF.Round((float)base.Clamp(value), 1, MidpointRounding.AwayFromZero);
    }
}

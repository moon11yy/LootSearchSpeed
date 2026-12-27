// Copyright (c) 2026 moon11yy
// SPDX-License-Identifier: MIT

using BepInEx;
using BepInEx.Unity.IL2CPP;
using LootSearchSpeed.Patches;
using SPTushonka.Reflection.Patching;

namespace LootSearchSpeed;

[BepInPlugin(
    PluginInfo.Guid,
    PluginInfo.Name,
    PluginInfo.Version)]
[BepInDependency("com.sptushonka.core")]
public sealed class Plugin : BasePlugin
{
    public override void Load()
    {
        Utils.Log.Init(Log);
        ModConfig.Init(Config);
        ContainerSearchPatch.Apply();
        ModulePatch.Summarise(PluginInfo.Name);
        Log.LogInfo($"{PluginInfo.Name} v{PluginInfo.Version} loaded.");
    }
}

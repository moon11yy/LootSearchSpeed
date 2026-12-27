

<p align="center">
  <img src="docs/images/logo.png" width="256">
</p>

<h1 align="center">
Loot Search Speed
</h1>

<p align="center">
by <strong>moon11yy</strong>
</p>

---

![SPT](https://img.shields.io/badge/SPT-5.0.0-blue)
![License](https://img.shields.io/badge/License-MIT-green)
![C#](https://img.shields.io/badge/C%23-.NET%2010-purple)

## ✨ Features

- Adjustable **container & corpse search speed**
- Adjustable **item reveal speed** inside searched containers
- Preserves vanilla search mechanics
- Supports **Configuration Manager (F12)**
- Client patches through SPT's `ModulePatch`
- Open source

---

## ❌ What this mod does NOT change

- Unknown item examination speed
- Trader search
- Flea Market search
- Loot generation
- Search animations

---

## ⚙️ Configuration

Both sliders range from **0.0 to 2.0** in **0.1** steps and default to **0.5** (vanilla).

### InitialSearchDelayMultiplier

Controls the initial **Searching...** delay for containers and corpses.

---

### ItemRevealDelayMultiplier

Controls how quickly items appear inside an already opened container.

| Value | Delay |
|---|---|
| 0.0 | No perceptible delay |
| 0.2 | 40% of the vanilla delay |
| 0.5 | Vanilla |
| 1.0 | Twice the vanilla delay |
| 2.0 | Four times the vanilla delay |

The table applies to both settings. Existing config values round to the nearest tenth.

---

## 📦 Installation

1. Extract the release ZIP into the SPT game folder. The DLL goes in `BepInEx/plugins/LootSearchSpeed/`.
2. Remove any older copy of `moon11yy.LootSearchSpeed.dll` from `BepInEx/plugins/`.
3. Launch SPT.
4. Configure the mod through **F12** (Configuration Manager).

---

## ✅ Compatibility

- SPT **5.0.0** (EFT **1.3.5.1.48982**, IL2CPP)
- Client-side only
- Works with existing saves

---

## 🛠 Development

The project is open source and uses:

- C#
- .NET 10
- BepInEx 6 (BepInXDX)
- SPT `ModulePatch`

Build with the .NET 10 SDK. Give `SPT_DIR` the path to an SPT 5.0.0 installation that has generated its `BepInEx/interop` assemblies. The project uses its parent directory by default.

```powershell
dotnet build -c Release -p:SPT_DIR="C:\Games\SPT"
```

The plugin DLL is built into `bin/Release/net10.0/`.

---

## 📄 License

Licensed under the MIT License.

Copyright © 2026 moon11yy

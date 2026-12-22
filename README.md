<div align="center">

# Make Meds Great Again!

Better healing for SPT 5.0.0: walk during surgery, sprint on painkillers, stronger medical kits and a new painkiller.

![Version](https://img.shields.io/badge/version-1.4.0-orange?style=flat)
![SPT](https://img.shields.io/badge/SPT-5.0.0-blue?style=flat)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat&logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green?style=flat)

[Features](#features) · [Install](#install) · [Paracetamol](#paracetamol) · [Configuration](#configuration) · [Build](#build-from-source)


</div>

---

## Features

- **Walk during surgery**: move slowly while using the CMS or Surv12 kits.
- **Sprint on meds**: painkillers and other meds no longer block sprinting.
- **Stronger medical kits**: Grizzly, AI-2, Car kit, Salewa, IFAK and AFAK get more HP and can treat heavy and light bleeding, fractures and destroyed limbs (surgery).
- **Adjustable surgery penalty**: choose how much maximum HP a limb keeps after surgery.
- **More uses** for Caloc-B, Army bandage, Analgin, Augmentin, Ibuprofen, Vaseline, Golden Star, Aluminum splint, Surv12 and CMS.
- **New medication**: [Paracetamol](#paracetamol), sold by Therapist and found in raids.

Every server change is set in `config.jsonc`, and the client options can be switched in the `F12` menu.

---

## Install

Extract `Make-Meds-Great-Again.zip` into your SPT game folder:

```
<game folder>/
├── BepInEx/plugins/Make-Meds-Great-Again.dll
└── SPT_Runtime/user/mods/Make-Meds-Great-Again/
    ├── Make-Meds-Great-Again.dll
    └── config.jsonc
```

The server part changes the items; the client part handles movement while healing. Each part works without the other.

> Upgrading from the SPT 4.0 version? Delete the old `SPT/user/mods/MakeMedsGreatAgainServer/` folder and `BepInEx/plugins/makeMedsGreatAgain.dll`. Your `F12` settings are kept.

---

## Paracetamol

| | |
|---|---|
| Effect | Relieves pain for 60 seconds (15 second fade-out) |
| Uses | 4, same as Analgin |
| Sold by | **Therapist**, loyalty level 1, 5,532 ₽ |
| Found in | Every container that holds Analgin, at half its chance. Bots carry it wherever they carry Analgin |
| Flea price | 6,005 ₽ |

---

## Configuration

### Client (`F12` menu)

| Setting | Default | Description |
|---|---|---|
| Can walk in surgery | `true` | Move while using the CMS or Surv12 |
| Can sprint using meds | `true` | Sprint while using painkillers and other meds |

### Server (`config.jsonc`)

The file is in `SPT_Runtime/user/mods/Make-Meds-Great-Again/` and opens in any text editor. Restart the server after editing it. A field you leave out uses the mod's default.

| Section | Field | Description |
|---|---|---|
| | `debug` | Log every change to the server console |
| `paracetamol` | `price` | Price at Therapist, in roubles |
| | `lootMultiplier` | Loot chance relative to Analgin. `0` keeps it out of containers |
| `uses` | one per item | Number of uses. `0` keeps the game's value |
| `limbMaxHp` | `cms`, `surv12`, `medKits` | Maximum HP a limb keeps after surgery |
| `medKits` | one block per kit | HP and treatments of each kit |

**Uses**

| Item | Field | Game | Mod |
|---|---|---|---|
| Caloc-B | `calocB` | 3 | 5 |
| Army bandage | `armyBandage` | 2 | 4 |
| Analgin | `analgin` | 4 | 10 |
| Augmentin | `augmentin` | 1 | 15 |
| Ibuprofen | `ibuprofen` | 8 | 20 |
| Vaseline | `vaseline` | 3 | 10 |
| Golden Star | `goldenStar` | 5 | 15 |
| Aluminum splint | `aluminumSplint` | 3 | 10 |
| CMS | `cms` | 3 | 10 |
| Surv12 | `surv12` | 9 | 15 |

**Surgery**. A restored limb keeps only part of its maximum HP until the end of the raid. `limbMaxHp` sets how much, in percent: each surgery rolls a value between `min` and `max`. Higher is better, and `100` for both removes the penalty. The Surgery skill still improves the result.

| Used for | Field | Default (same as the game) |
|---|---|---|
| CMS | `cms` | 25 to 45 |
| Surv12 | `surv12` | 60 to 72 |
| Medical kits with surgery | `medKits` | 25 to 45, like the CMS |

**Medical kits** (`grizzly`, `ai2`, `carKit`, `salewa`, `ifak`, `afak`)

| Field | Description |
|---|---|
| `enabled` | `false` leaves the kit untouched |
| `hp` | Total HP of the kit. `0` keeps the game's value |
| `heavyBleeding`, `lightBleeding`, `fracture`, `surgery` | `enabled` turns the treatment on or off, `cost` is the HP it takes from the kit |

Default values:

| Kit | HP (game → mod) | Heavy bleeding | Light bleeding | Fracture | Surgery |
|---|---|---|---|---|---|
| Grizzly | 1800 → 2250 | 200 | 100 | 200 | 550 |
| AI-2 | 100 → 200 | 100 | 30 | 100 | 200 |
| Car kit | 220 → 250 | 100 | 50 | 100 | 200 |
| Salewa | 400 → 450 | 175 | 40 | 100 | 400 |
| IFAK | 300 → 400 | 175 | 30 | 180 | 350 |
| AFAK | 400 → 420 | 175 | 30 | 180 | 370 |

Kits with changes also treat contusions and radiation exposure.

---

## Build from Source

**Requirements:** .NET 10 SDK and an SPT 5.0.0 install to test on.

```sh
dotnet build Make-Meds-Great-Again.sln -c Release
```

The server project builds the client first and creates `Make-Meds-Great-Again.zip` in the solution folder with both DLLs and `config.jsonc`.

> The NuGet packages for the client come from the SP-Tushonka feed set in `nuget.config`. Both projects copy their build output into `D:\Jogos\SPT5` for testing when that folder exists: change `SptPluginsDir` (client) and `SptModsDir` (server) to your own SPT folder. Close the game and the SPT server before building, or the copy fails because the DLLs are in use.

### Project Structure

```
Make-Meds-Great-Again/
├── Make-Meds-Great-Again.sln
├── nuget.config                    package feeds
├── Server/                         .NET 10 server mod
│   ├── Mod.cs                      mod metadata
│   ├── ModConfig.cs                config.jsonc model and loader
│   ├── MedIds.cs                   item ids of the game's meds
│   ├── MedicalChanges.cs           uses, HP and treatments of the game's meds
│   ├── ParacetamolLoader.cs        creates Paracetamol and adds it to Therapist, loot and bots
│   └── config.jsonc
└── Client/                         BepInEx 6 plugin (.NET 10, IL2CPP)
    ├── Plugin.cs                   F12 settings
    └── Patches/
        └── PhysicalConditionPatch.cs   movement while healing
```

---

## Credits

- Jehree for the client modding [Quick Start Guide](https://github.com/Jehree/SPTClientModExamples)
- Kobrakon for his [examples](https://github.com/kobrakon/ClientModdingExamples)
- Lacyway and Cj for help with the code
- NoNeedName

---

## Resources

| Resource | URL |
|---|---|
| SPT Server C# | https://github.com/SP-Tushonka/server-csharp |
| Server Mod Examples | https://github.com/SP-Tushonka/server-mod-examples |
| SPT Wiki — Modding Resources | https://wiki.sp-tushonka.com/en/modding/Modding_Resources |
| SPT Scaffold | https://github.com/viniHNS/spt-scaffold |

# OpenHPSDR Thetis HL2 Modifications — VA2CST

This repository contains modifications to [MI0BOT's OpenHPSDR-Thetis](https://github.com/mi0bot/OpenHPSDR-Thetis/releases/tag/v2.10.3.15) **v2.10.3.15**, for Hermes-Lite 2 users with an automatic antenna tuner (LDG AT-1000 Pro II or other Icom AH-4 compatible tuner) connected through the [N2ADR HL2 IO Board](https://github.com/jimahlstrom/HL2IOBoard) running my firmware [HL2IOBoard-LDG-AT1000-ProII](https://github.com/Aleziss/HL2IOBoard-LDG-AT1000-ProII).

> [!IMPORTANT]
> **Users: you only need the zip file from the [Releases](../../releases) page (3 files: `Thetis.exe`, `CATStructs.xml`, `Midi2Cat.dll`).** See [Installation](#installation).
> The `Project Files` folder of this repository is the **source code**, provided for transparency and for developers. **Do not copy it into your Thetis installation.**

> [!NOTE]
> You do not need this modded version of Thetis to use the [HL2IOBoard-LDG-AT1000-ProII](https://github.com/Aleziss/HL2IOBoard-LDG-AT1000-ProII) firmware. With the standard Thetis v2.10.3.15 from MI0BOT, `CTRL+TUN` auto tuning works (up to ~20 s), but the features listed below are not available.

> [!NOTE]
> The previous version, based on Thetis v2.10.3.14, is still available in the release [v2.10.3.14_va2cst_2](../../releases/tag/v2.10.3.14_va2cst_2).

## Table of Contents
- [What this version adds](#what-this-version-adds)
- [Requirements](#requirements)
- [Installation](#installation)
- [How to use](#how-to-use)
  - [TUNE button on the tuner](#tune-button-on-the-tuner)
  - [SHIFT+TUN — tuner reset/bypass](#shifttun--tuner-resetbypass)
  - [Custom CAT commands](#custom-cat-commands)
  - [MIDI commands](#midi-commands)
- [Testing without extra hardware](#testing-without-extra-hardware)
- [Changes in the source code](#changes-in-the-source-code)
- [Reapplying the changes to a new version of Thetis](#reapplying-the-changes-to-a-new-version-of-thetis)
- [Video demonstration](#video-demonstration)
- [Based on](#based-on)

---

## What this version adds

| Feature | Standard Thetis v2.10.3.15 | This version |
|---|---|---|
| Auto tune with `CTRL+TUN` | ✅ | ✅ |
| Auto tune time limit | ~20 s | **~35 s** (longer than the IO Board firmware safety timeout of 30 s) |
| **TUNE button on the tuner** starts the tune (no `CTRL+TUN` needed) — for tuners that have one, like the LDG; the Icom AH-4 has no controls | ❌ | ✅ |
| **`SHIFT+TUN`** sends the tuner reset/bypass command | ❌ | ✅ |
| **CAT commands** `ZZTT` (auto tune) and `ZZTY` (tuner reset/bypass) | ❌ | ✅ |
| **MIDI commands** "HL2 Auto Tune" and "HL2 Tuner Reset/Bypass" | ❌ | ✅ |

The CAT and MIDI commands were added following a request from a user with reduced mobility, so the tuner can be controlled from a MIDI controller, a Stream Deck, a script, or any software that can send CAT commands.

Everything else in Thetis is unchanged. All modifications are marked with `// VA2CST:` in the source code.

---

## Requirements

- Hermes-Lite 2 (HL2)
- [N2ADR HL2 IO Board](https://github.com/jimahlstrom/HL2IOBoard) with the firmware [HL2IOBoard-LDG-AT1000-ProII](https://github.com/Aleziss/HL2IOBoard-LDG-AT1000-ProII) **v1.6 or later** (needed for `SHIFT+TUN` / `ZZTY`, which uses the bypass command added in v1.6)
- LDG AT-1000 Pro II (tested), or another Icom AH-4 compatible tuner (not tested)
- KEY line connected to J8 pin 2 (GPIO18 / In2) with a **4.7 kΩ pull-up resistor to 5 V (P3 on the IO Board)**
- START line connected to J6 pin 6 (GPIO22 / Out6)
- MI0BOT's **Thetis v2.10.3.15** installed

> [!IMPORTANT]
> The pull-up resistor on J8 In2 (KEY line) is required for the TUNE button detection. Without it, In2 floats LOW and Thetis never sees KEY go from HIGH to LOW, so the TUNE button on the tuner is ignored. This is a safety feature: it prevents Thetis from transmitting if the KEY line is not wired correctly.

---

## Installation

1. Install MI0BOT's [Thetis v2.10.3.15](https://github.com/mi0bot/OpenHPSDR-Thetis/releases/tag/v2.10.3.15) and check that it starts normally.
2. **Close Thetis.**
3. Download the zip file from the [Releases](../../releases) page of this repository and extract it. It contains **three files**:
   - `Thetis.exe`
   - `CATStructs.xml`
   - `Midi2Cat.dll`
4. Open your Thetis installation folder (usually `C:\Program Files\OpenHPSDR\Thetis\`; right-click the Thetis shortcut → *Open file location* if you are not sure).
5. Rename the three original files as a backup:
   ```
   Thetis.exe     → Thetis.exe.original
   CATStructs.xml → CATStructs.xml.original
   Midi2Cat.dll   → Midi2Cat.dll.original
   ```
6. Copy the three files from the zip into the installation folder.
7. Launch Thetis normally.

> [!IMPORTANT]
> **All three files are needed.** `CATStructs.xml` describes the CAT commands (Thetis rejects `ZZTT` and `ZZTY` without it), and `Midi2Cat.dll` contains the list of MIDI commands.

> [!NOTE]
> Your settings should be kept, since this version uses the same settings database as the standard v2.10.3.15. However, some visual settings may change (for example the title bar color, or buttons such as TX FL being enabled), similar to a new install even though it is not one. To be safe, **back up your settings database before installing** (copy the folder `%APPDATA%\OpenHPSDR`, or export the database from Thetis), so you can restore it if needed.
>
> To go back to the standard version, delete the three modified files and remove `.original` from the backups.

> [!NOTE]
> Your antivirus may flag an unsigned executable. You may need to add an exception. The source code of every modified file is provided in this repository for full transparency.

---

## How to use

### TUNE button on the tuner

Press the TUNE button on the LDG tuner: TUN changes to **AUTO** in Thetis, Thetis transmits the tune carrier while the tuner needs it, and stops when the tuner is done. No `CTRL+TUN` needed.

This applies to tuners that have their own TUNE button, like the LDG. The Icom AH-4 is a remote tuner with no controls: it is always started by the radio, here with `CTRL+TUN`, `ZZTT` or the MIDI command.

If a tune fails, the LDG gives up by itself after about 22 s (measured on 80 m with a 40 m antenna) and Thetis stops transmitting. The LDG does not report a failed tune on its radio port: only its front panel LEDs show it.

| Who stops a tune | After | Message in Thetis |
|---|---|---|
| The tuner (finished or gave up) | LDG: a few seconds when successful, ~22 s when it fails | none |
| IO Board firmware safety timeout | ~30 s | `I/O Board: Auto Tune Fault Code 0xFD` |
| Thetis time limit | ~35 s | none |

### SHIFT+TUN — tuner reset/bypass

Hold **SHIFT** and click **TUN**. Thetis does **not** transmit: it sends the reset/bypass command to the IO Board, which makes the 70 ms START pulse of the Icom protocol. TUN is released immediately.

The command is always the same, but each tuner interprets it differently:

| | Icom AH-4 (from K9EQ's AH-4 documentation, not tested) | LDG AT-1000 Pro II (tested) |
|---|---|---|
| 70 ms START pulse | **"Reset Tuner"**: always goes to pass-thru (tuning network out of circuit). No tuning memory | **Toggles** between bypass and the last tuning stored in memory |
| Leaving bypass | Tune again (the AH-4 also returns to pass-thru when the band is changed) | Send the command again, or tune again |

The protocol has only this one pulse, and the LDG does not report its state on the radio port, so Thetis cannot force a specific state (bypass or active).

### Custom CAT commands

| Command | Action |
|---|---|
| `ZZTT1;` | Starts an auto tune (same as `CTRL+TUN`) |
| `ZZTT0;` | Stops an auto tune in progress (same as releasing TUN) |
| `ZZTT;` | Answers `ZZTT1;` while an auto tune is in progress, otherwise `ZZTT0;` |
| `ZZTY1;` | Tuner reset/bypass (same as `SHIFT+TUN`) |
| `ZZTY;` | Always answers `ZZTY0;` (there is no state to read) |

> [!NOTE]
> These commands only exist in this modded version of Thetis. They are ignored when they cannot be done safely: radio not a Hermes-Lite 2, no IO Board, radio off, TUN already active, or a tune already in progress. This prevents a CAT command from starting a normal TUN carrier by mistake.

`ZZTT` and `ZZTY` were chosen in the `ZZT·` family (next to `ZZTU` = TUN and `ZZTO` = tune power) after checking that they are not used anywhere in Thetis v2.10.3.15.

### MIDI commands

Two commands are added to the MIDI command list of Thetis (*Setup → Serial/Network/Midi CAT → MIDI*):

| MIDI command | Action |
|---|---|
| **HL2 Auto Tune** | Starts an auto tune (same as `CTRL+TUN` / `ZZTT1;`) |
| **HL2 Tuner Reset/Bypass** | Tuner reset/bypass (same as `SHIFT+TUN` / `ZZTY1;`) |

Assign them to a button or a key of your MIDI controller. They react to **any press**, whatever the force: a controller button (value 127) or a keyboard key pressed softly (low velocity) both work. Releasing the button or key is ignored.

---

## Testing without extra hardware

**CAT commands:** Thetis has a built-in CAT tester: *Setup → Serial/Network/Midi CAT → Options → CAT Testing → Test CAT Commands*. Type `ZZTT1;` and the command goes directly to Thetis, no COM port needed. You can also use the TCP/IP CAT server of Thetis (for example with PuTTY in Raw mode on `localhost`), or send the raw command with Hamlib (`rigctl`, command `w ZZTT1;`).

**MIDI commands without a MIDI controller:**
1. Install [loopMIDI](https://www.tobias-erichsen.de/software/loopmidi.html) (virtual MIDI port) and create a port (default name: *loopMIDI Port*). Keep loopMIDI open.
2. Install [VMPK](https://vmpk.sourceforge.io/) (Virtual MIDI Piano Keyboard). In *Edit → MIDI Connections*, set the MIDI OUT driver to *Windows MM* and the output connection to *loopMIDI Port*.
3. **Start Thetis after loopMIDI** (Thetis reads the list of MIDI devices when it starts). In *Setup → Serial/Network/Midi CAT → MIDI*, add *loopMIDI Port*, then assign a VMPK key to "HL2 Auto Tune" and another one to "HL2 Tuner Reset/Bypass".

> [!NOTE]
> On some recent Windows 11 versions with the new Windows MIDI Services, loopMIDI ports may no longer be visible. Microsoft provides a built-in replacement (MIDI loopback endpoints in Windows MIDI Services).

A web control surface such as [Open Stage Control](https://openstagecontrol.ammd.net/) can also send MIDI through loopMIDI, for example to get large on-screen buttons on a tablet or a touch screen.

---

## Changes in the source code

This section is for developers. The modified source files are provided in the same folder structure as MI0BOT's repository, so each file can be found and compared with the original of v2.10.3.15. They are **not** needed to install this version (see [Installation](#installation)).

> [!TIP]
> **[CODE_CHANGES.md](CODE_CHANGES.md) shows only the modified parts of each file**, with a short explanation, so you do not have to search through the complete files (`console.cs` alone has more than 55,000 lines).

| File | Changes |
|---|---|
| `Project Files/Source/Console/console.cs` | Auto tune time limit; TUNE button detection; `SHIFT+TUN` reset/bypass; entry points for CAT and MIDI requests |
| `Project Files/Source/Console/CAT/CATCommands.cs` | `ZZTT` and `ZZTY` methods |
| `Project Files/Source/Console/CAT/CATParser.cs` | `case "ZZTT"` and `case "ZZTY"` |
| `Project Files/Source/Console/CAT/CATStructs.xml` | Description of `ZZTT` and `ZZTY` |
| `Project Files/Source/Console/Midi2CatCommands.cs` | `HL2AutoTune` and `HL2TunerResetBypass` MIDI methods |
| `Project Files/Source/Midi2Cat/Midi2Cat.Data/CatCmdDb.cs` | MIDI commands 802 "HL2 Auto Tune" and 803 "HL2 Tuner Reset/Bypass" |

Details of `console.cs`:

- **Auto tune time limit:** `TUNE_TIMEOUT` raised from 125 (~20 s) to **225** (~35 s). The auto tune routine is called about every 160 ms, and the constant is a `byte` (maximum 255, about 40 s). The fault message display time (`FAULT_TIMEOUT = 50`, ~8 s) is unchanged.
- **TUNE button on the tuner:** a new variable `key_was_high` tracks the KEY line (In2, bit 2 of `REG_INPUT_PINS`). In the IO Board polling loop, when In2 goes from HIGH to LOW while auto tune is idle, Thetis starts the tune and keeps the carrier while KEY stays LOW. A new `case AutoTuneState.Idle` in `ProtocolEvent.RequestRF` handles the RF request in that situation.
- **`SHIFT+TUN`:** a new state `Bypass` is added at the end of `AutoTuneState`. On `SHIFT+TUN`, Thetis writes **2** to `REG_ANTENNA_TUNER` on the next I2C cycle (no RF), then releases TUN. The IO Board firmware makes the 70 ms START pulse.
- **CAT and MIDI:** `HL2TunerRequest(bool bypass)` follows exactly the same path as a click on TUN with `CTRL` or `SHIFT`, after checking that the IO Board auto tune is ready. `HL2TunerStop()` releases TUN during a tune, and `HL2AutoTuneActive` tells if a tune is in progress.

---

## Reapplying the changes to a new version of Thetis

1. Download the source code of the new Thetis version and reapply each change shown in [CODE_CHANGES.md](CODE_CHANGES.md). Every addition is marked `// VA2CST:` in the files of this repository.
2. Before reusing `ZZTT`, `ZZTY` and the MIDI numbers 802 / 803, check that the new version does not already use them, in **all three** CAT files (`CATParser.cs`, `CATCommands.cs` **and** `CATStructs.xml`) and in `CatCmdDb.cs`. Some CAT methods exist in `CATCommands.cs` without being declared in `CATParser.cs` (for example `ZZQA` / `ZZQB`).
3. Build the solution `Project Files\Source\Thetis_VS2026.sln` in **Release / x64** with Visual Studio (".NET desktop development" and "Desktop development with C++" workloads). The WiX installer project can be ignored. The build copies `CATStructs.xml` to `Project Files\bin\x64\Release\` with `Thetis.exe` and `Midi2Cat.dll`.

---

## Video Demonstration

You can see a demonstration of the TUNE button with the previous version [HERE](https://youtu.be/9eE7b4Y-6QY?si=WgPXGFOQaXzIzFvE).

---

## Based On

- [mi0bot/OpenHPSDR-Thetis](https://github.com/mi0bot/OpenHPSDR-Thetis) v2.10.3.15
- [jimahlstrom/HL2IOBoard](https://github.com/jimahlstrom/HL2IOBoard)
- K9EQ, *AH-4 Design and Operation* (Icom AH-4 protocol)

## Author

Claude Perreault, VA2CST — 2026

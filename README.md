# OpenHPSDR Thetis HL2 Modifications — VA2CST

A modified build of [MI0BOT's OpenHPSDR-Thetis](https://github.com/mi0bot/OpenHPSDR-Thetis/releases/tag/v2.10.3.15) **v2.10.3.15** for the Hermes-Lite 2, with:

- **HL2 IO Board / ATU improvements** — TUNE button on the tuner, `SHIFT+TUN` reset/bypass, longer auto tune time limit, CAT and MIDI tuner commands (LDG AT-1000 Pro II or other Icom AH-4 compatible tuner, through the [N2ADR HL2 IO Board](https://github.com/jimahlstrom/HL2IOBoard))
- **AM transmit features** — asymmetric modulation, carrier control (AMC / DCC)
- **Stereo AM / DSB receive** — SAS (synchronous AM stereo), ISB (DSB without wobble), independent SAM/DSB filters
- **TX monitor improvements** — mono monitor, pre-PureSignal monitor
- **RAC (Canada) HF band plan** — optional, with the Canadian 60 m channels

The title bar shows **"HL2 (MI0BOT) + Mods 2 (VA2CST)"**, so you always know which version is running.

> [!IMPORTANT]
> **Users: you only need the zip file from the [Releases](../../releases) page.** See [Installation](#installation).
> The `Project Files` folder of this repository is the **complete source code** of Thetis with the mods, for developers. **Do not copy it into your Thetis installation.**

> [!NOTE]
> **Design rule:** nothing here changes the normal behaviour of Thetis unless you turn the new option on. The signal sent to the HL2 is never modified by the monitor features, and PureSignal keeps working as before. Every change in the source is marked with `VA2CST` comments.

---

## Why one repository

This repository started with the HL2 IO Board / ATU changes only. The AM, receive, monitor and band plan features were developed in a separate repository, now archived ([OpenHPSDR-Thetis-HL2-AM](https://github.com/Aleziss/OpenHPSDR-Thetis-HL2-AM)). **Everything is now here**, with the complete Thetis source. The ATU features work as before; the new features are optional.

- [CHANGELOG.md](CHANGELOG.md) lists what changed in each version.
- The earlier ATU-only versions are still available in the [Releases](../../releases).

> [!NOTE]
> You do not need this modded version of Thetis to use the [HL2IOBoard-LDG-AT1000-ProII](https://github.com/Aleziss/HL2IOBoard-LDG-AT1000-ProII) firmware. With the standard Thetis v2.10.3.15 from MI0BOT, `CTRL+TUN` auto tuning works (up to ~20 s), but the features below are not available.

---

## Table of Contents

- [Installation](#installation)
- [HL2 IO Board / ATU](#hl2-io-board--atu)
  - [What it adds](#what-it-adds)
  - [Requirements](#requirements)
  - [TUNE button on the tuner](#tune-button-on-the-tuner)
  - [SHIFT+TUN — tuner reset/bypass](#shifttun--tuner-resetbypass)
  - [Custom CAT commands](#custom-cat-commands)
  - [MIDI commands](#midi-commands)
  - [Testing without extra hardware](#testing-without-extra-hardware)
- [AM transmit features](#am-transmit-features)
  - [The AM/SAM/DSB setup page](#the-amsamdsb-setup-page)
  - [AM Transmit Asymmetry](#am-transmit-asymmetry)
  - [AM Transmit Carrier Control (AMC / DCC)](#am-transmit-carrier-control-amc--dcc)
  - [AM with PureSignal](#am-with-puresignal)
- [Receive: SAS, ISB and independent filters](#receive-sas-isb-and-independent-filters)
- [TX monitor improvements](#tx-monitor-improvements)
- [RAC (Canada) HF band plan](#rac-canada-hf-band-plan)
- [Operating notes](#operating-notes)
- [Roadmap](#roadmap)
- [For developers](#for-developers)
- [Video demonstration](#video-demonstration)
- [Credits and license](#credits-and-license)

---

## Installation

This build replaces files in an existing installation of Thetis HL2 by MI0BOT, version **2.10.3.15**.

### Before you start

1. Install MI0BOT's [Thetis v2.10.3.15](https://github.com/mi0bot/OpenHPSDR-Thetis/releases/tag/v2.10.3.15) and check that it starts normally.
2. **Back up your settings database**: copy the folder `%APPDATA%\OpenHPSDR`, or export the database from Thetis.
3. Download the zip file from the [Releases](../../releases/latest) page and **extract all of it** into a folder.
4. **Close Thetis.**

### With the setup file (recommended)

1. Double-click **`VA2CST-Mods-Setup.bat`**. Windows asks for permission to change the Thetis folder: answer **Yes**.
2. Choose **1** to install the mods.
3. Start Thetis as usual. The title bar shows **"+ Mods 2 (VA2CST)"**.

The setup checks the version of Thetis, saves the original files in the folder `VA2CST_backup` of Thetis, and checks every file it copies. If your Thetis is not in `C:\Program Files\OpenHPSDR\Thetis-HL2`, a window asks you to choose its folder.

**To go back to the original Thetis**, close Thetis, run the same file again and choose **2**.

### By hand

1. Open your Thetis folder (usually `C:\Program Files\OpenHPSDR\Thetis-HL2\`; right-click the Thetis shortcut → *Open file location* if you are not sure).
2. Rename the original files as a backup: add `.original` to `Thetis.exe`, `wdsp.dll`, `ChannelMaster.dll`, `Midi2Cat.dll` and `CATStructs.xml`.
3. Copy these six files from the zip into the Thetis folder: the five files above and `Thetis_RAC_BP.xml` (a new file, there is no original).

To go back, delete the six files and remove `.original` from the backups.

> [!IMPORTANT]
> **Replace the files together.** Replacing only `Thetis.exe` will not work: the new options call functions that only exist in the new `wdsp.dll` and `ChannelMaster.dll`. `CATStructs.xml` describes the CAT commands (Thetis rejects `ZZTT` and `ZZTY` without it), and `Midi2Cat.dll` contains the list of MIDI commands.

> [!NOTE]
> The new options are off by default, except the two monitor options. Your settings should be kept, since this version uses the same settings database as the standard v2.10.3.15. Some visual settings may change (for example the title bar color, or buttons such as TX FL being enabled), similar to a new install even though it is not one.

> [!NOTE]
> Windows or your antivirus may warn about these files, because they are not signed. The complete source code is in this repository.

---

## HL2 IO Board / ATU

### What it adds

| Feature | Standard Thetis v2.10.3.15 | This version |
|---|---|---|
| Auto tune with `CTRL+TUN` | ✅ | ✅ |
| Auto tune time limit | ~20 s | **~35 s** (longer than the IO Board firmware safety timeout of 30 s) |
| **TUNE button on the tuner** starts the tune (no `CTRL+TUN` needed) — for tuners that have one, like the LDG; the Icom AH-4 has no controls | ❌ | ✅ |
| **`SHIFT+TUN`** sends the tuner reset/bypass command | ❌ | ✅ |
| **CAT commands** `ZZTT` (auto tune) and `ZZTY` (tuner reset/bypass) | ❌ | ✅ |
| **MIDI commands** "HL2 Auto Tune" and "HL2 Tuner Reset/Bypass" | ❌ | ✅ |

The CAT and MIDI commands were added following a request from a user with reduced mobility, so the tuner can be controlled from a MIDI controller, a Stream Deck, a script, or any software that can send CAT commands.

### Requirements

- Hermes-Lite 2 (HL2)
- [N2ADR HL2 IO Board](https://github.com/jimahlstrom/HL2IOBoard) with the firmware [HL2IOBoard-LDG-AT1000-ProII](https://github.com/Aleziss/HL2IOBoard-LDG-AT1000-ProII) **v1.6 or later** (needed for `SHIFT+TUN` / `ZZTY`, which uses the bypass command added in v1.6)
- LDG AT-1000 Pro II (tested), or another Icom AH-4 compatible tuner (not tested)
- KEY line connected to J8 pin 2 (GPIO18 / In2) with a **4.7 kΩ pull-up resistor to 5 V (P3 on the IO Board)**
- START line connected to J6 pin 6 (GPIO22 / Out6)

> [!IMPORTANT]
> The pull-up resistor on J8 In2 (KEY line) is required for the TUNE button detection. Without it, In2 floats LOW and Thetis never sees KEY go from HIGH to LOW, so the TUNE button on the tuner is ignored. This is a safety feature: it prevents Thetis from transmitting if the KEY line is not wired correctly.

### TUNE button on the tuner

Press the TUNE button on the LDG tuner: TUN changes to **AUTO** in Thetis, Thetis transmits the tune carrier while the tuner needs it, and stops when the tuner is done. No `CTRL+TUN` needed.

On the LDG AT-1000 Pro II, the length of the press chooses the action:

| Press | Action |
|---|---|
| Less than 250 ms | Toggle Bypass/Enable |
| 250 ms to 2.5 s | Normal tune (uses the tuning memory) |
| More than 2.5 s | Full retune (ignores the memory) |

See the [HL2IOBoard-LDG-AT1000-ProII](https://github.com/Aleziss/HL2IOBoard-LDG-AT1000-ProII) documentation for details. Thetis only follows the KEY line: it transmits when the tuner asks for RF.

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

### Testing without extra hardware

**CAT commands:** Thetis has a built-in CAT tester: *Setup → Serial/Network/Midi CAT → Options → CAT Testing → Test CAT Commands*. Type `ZZTT1;` and the command goes directly to Thetis, no COM port needed. You can also use the TCP/IP CAT server of Thetis (for example with PuTTY in Raw mode on `localhost`), or send the raw command with Hamlib (`rigctl`, command `w ZZTT1;`).

**MIDI commands without a MIDI controller:**
1. Install [loopMIDI](https://www.tobias-erichsen.de/software/loopmidi.html) (virtual MIDI port) and create a port (default name: *loopMIDI Port*). Keep loopMIDI open.
2. Install [VMPK](https://vmpk.sourceforge.io/) (Virtual MIDI Piano Keyboard). In *Edit → MIDI Connections*, set the MIDI OUT driver to *Windows MM* and the output connection to *loopMIDI Port*.
3. **Start Thetis after loopMIDI** (Thetis reads the list of MIDI devices when it starts). In *Setup → Serial/Network/Midi CAT → MIDI*, add *loopMIDI Port*, then assign a VMPK key to "HL2 Auto Tune" and another one to "HL2 Tuner Reset/Bypass".

> [!NOTE]
> On some recent Windows 11 versions with the new Windows MIDI Services, loopMIDI ports may no longer be visible. Microsoft provides a built-in replacement (MIDI loopback endpoints in Windows MIDI Services).

A web control surface such as [Open Stage Control](https://openstagecontrol.ammd.net/) can also send MIDI through loopMIDI, for example to get large on-screen buttons on a tablet or a touch screen.

---

## AM transmit features

### The AM/SAM/DSB setup page

Most new options are in **Setup → DSP → AM/SAM/DSB** (the tab was called "AM/SAM" in stock Thetis). Right-click on the **AM**, **SAM** or **DSB** mode button opens this page directly.

- **Receive** settings are in the **RX1** and **RX2 - AM / SAM / DSB Demodulation** groups (one set per receiver).
- **Transmit** settings are in the three **AM Transmit …** groups.

![AM/SAM/DSB setup page](docs/images/setup-dsp-am-sam.png)

### AM Transmit Asymmetry

Group **"AM Transmit Asymmetry"**

Lets the positive modulation peaks go above 100 % while the negative peaks stay limited, as broadcast and vintage AM transmitters often do. This gives a louder, fuller AM signal without over-modulating on the negative side (no carrier pinch-off, no splatter from it).

| Setting | Range | Default | What it does |
|---|---|---|---|
| Enable | on / off | off | Turns the feature on |
| Positive peak | 100 – 300 % | 150 % | Maximum positive modulation |
| Negative limit | 50 – 100 % | 95 % | Maximum negative modulation |

Verified on an oscilloscope, probe directly on the dummy load, 1 kHz tone: the negative side stayed at 3.6 V and the positive side went from 4.4 V to 6.6 V, exactly ×1.50 at the 150 % setting (both measured from the carrier level).

The pictures below were taken in a separate test at a lower tone level (1 V/div, 200 µs/div). They show the same behaviour: same troughs, higher positive peaks.

![Asymmetric AM on the scope](docs/images/scope-am-asymmetry.png)

> **Headroom:** keep the AM Carrier Level (Setup → Transmit → AM) at **100 %**, as in normal AM. The positive peaks are multiplied by *Positive peak* up to about 65 % positive modulation. Above that, they are **rounded smoothly** and never go past about 94 %, instead of being cut off flat. This is automatic, there is no setting. If you want more positive modulation, lower the Carrier Level: at 64 % it can reach about 140 %.
>
> ⚠️ **PEP:** PEP = (1 + positive modulation)² × carrier power. At Carrier Level 100 % it stays just under **4 × the carrier power**. With an external amplifier, set the carrier to about **¼ of its linear PEP rating** or less: flat-topped peaks on the scope mean something in the chain is saturating.

### AM Transmit Carrier Control (AMC / DCC)

Group **"AM Transmit Carrier Control"**

Changes the carrier level according to the audio level.

- **AMC (AM Companding):** reduces the carrier during loud audio, for more talk power at the same PEP.
- **DCC (Dynamic Carrier Control):** reduces the carrier during pauses and low audio, to save power and reduce amplifier heating.

| Setting | Range | Default |
|---|---|---|
| Mode | Off / AMC / DCC | Off |
| Depth | 1 – 6 dB | 3 dB |
| Attack | 1 – 100 ms | 5 ms |
| Release | 20 – 2000 ms | 300 ms |

AMC and DCC can be combined with the asymmetry. Note: in DCC mode, the carrier only returns to full level at about 100 % audio. A sensitivity setting may be added later.

### AM with PureSignal

PureSignal works in AM, with or without the asymmetry. A few things to know:

1. **Leave room in your amplifiers.** In AM the peaks are 4 times the carrier power. A drive level that is fine in SSB can saturate a driver or an amplifier in AM, and PureSignal cannot repair peaks that are cut off. If you hear random distortion, lower the Drive by 2 or 3 dB first.
2. **Calibrate with 2TON**, at about the same PEP as your AM signal: turn on **PS-A**, press **2TON** until *Correcting* is green in the PureSignal window (*Linearity* menu), then stop it. With voice only, the first calibration can take 30 seconds or more, because PureSignal must see every level up to the peak.
3. **Then choose:**
   - **PS-A left on:** PureSignal keeps calibrating while you talk.
   - **Single Cal**, pressed while 2TON is still on: the correction is calculated once and kept. PS-A turns off by itself, **but the correction stays on**. Do it again when you change band, power or antenna.

After a Single Cal, the bar under the spectrum shows a green **Correcting** when you transmit (stock Thetis leaves it grey). These are normal: *Feedback* stays grey because nothing is measured any more, `cor.cnt` no longer moves, and S-ATT may go to 31 on transmit (option *Force ATT on Tx to 31 when PS-A is off*; it only affects the feedback receiver).

`GetPk` is the highest peak seen, and it should stay close to `SetPk` or below. With the asymmetry on, it stays about 3 % below (0.226 for 0.233): this is normal.

---

## Receive: SAS, ISB and independent filters

The **Sideband Select (SAM/DSB)** group of each receiver has a new **Stereo** choice. The same choice applies to SAM and DSB:

| Sideband Select | SAM | DSB |
|---|---|---|
| LSB+USB | Normal SAM (stock) | Normal DSB (stock) |
| LSB | Lower sideband only (stock) | **New:** lower sideband only, no wobble |
| USB | Upper sideband only (stock) | **New:** upper sideband only, no wobble |
| **Stereo** | **SAS:** LSB left, USB right | **ISB:** LSB left, USB right, no wobble |

When Stereo is selected, the mode buttons show it: **SAM** becomes **SAS** and **DSB** becomes **ISB**. The mode itself is unchanged, so CAT, memories and filters work as before.

### SAS — synchronous AM stereo

SAM with the lower sideband in the left ear and the upper sideband in the right ear. The name comes from the KiwiSDR, which has the same mode.

- Your ears do part of the work: when selective fading or interference hits one sideband, you still hear the other one clearly.
- On an AM broadcast station, the programme sits in the centre (both sidebands carry it) and the noise is spread left and right.
- The fade leveler works on each side.

### ISB — independent sideband (DSB without wobble)

Each sideband is demodulated on its own, like SSB: LSB in the left ear, USB in the right ear. No carrier is needed.

**Why:** stock DSB keeps only the I channel, without phase recovery. If the other station is a few Hz off frequency, the phase between the two sidebands rotates, and they add up and cancel out in turn: the audio "wobbles". Separated, each sideband is demodulated like SSB, and a small offset only gives a slight change of pitch (a little higher on one side, a little lower on the other).

- With an offset, the sound image turns slowly from one ear to the other (a binaural beat at 2 × the offset). This is a tuning aid: one turn per second is about 0.5 Hz off.
- **LSB** or **USB** alone in DSB also removes the wobble (one sideband only, mono).
- For a station **with a carrier**, SAS is better: its PLL locks on the carrier.

*About the name:* ISB (Independent Sideband) is the term used on professional receivers (Racal, Watkins-Johnson) for "each sideband to its own output". Strictly speaking, ISB is a transmission with two different programmes on the two sidebands; on the receive side, "ISB mode" means demodulating the two sidebands separately.

### Noise reduction in stereo

NR, NR2, NR3, NR4, ANF and SNB process only one audio channel. While any of them is on, SAS and ISB automatically switch to **mono** (normal SAM, or LSB+USB), so the noise reduction still gets both sidebands. Stereo comes back as soon as they are turned off. The noise blankers (NB, NB2) work before the demodulator and stay in stereo.

### Independent filters (SAM/DSB)

Checkbox **"Independent filters (SAM/DSB)"**, one per receiver (default: off).

Stock Thetis already lets you move the two filter edges separately in AM, SAM and DSB, but only with **SHIFT + drag** on the panadapter. With this option checked, in **SAM and DSB** each edge moves on its own **without SHIFT**, and SHIFT + drag keeps the filter symmetric. Other modes are not changed.

Useful to cut an interfering station on one side only, or to make one sideband narrower than the other in SAS / ISB.

> Note: in **AM** (envelope detector), an asymmetric filter can add distortion. Use SAM for that.

---

## TX monitor improvements

Both options are in **Setup → Transmit → Monitor**. Right-clicking the **MON** button on the main window opens this page. They work whether you listen through the main audio output (cmASIO), VAC or TCI.

> [!NOTE]
> In Mods 1 and Mods 2, these options only work on the main audio output. VAC and TCI are added in Mods 3 (in progress).

![Monitor group](docs/images/setup-transmit-monitor.png)

### Mono monitor (I only)

Checkbox **"Mono (I only)"** (default: on)

The TX monitor plays the I channel in both ears, in every mode. Before, the monitor was I in one ear and Q in the other, which sounds strange in headphones. Only the monitor buffer is changed; the TX signal is not touched. In CW, the sidetone is also the same in both ears.

### Pre-PureSignal monitor

Checkbox **"Pre-PS"** (default: on)

With PureSignal active, the normal monitor plays the **predistorted** signal, which sounds rough or crackly. With this option, the monitor listens to the signal **before** the PureSignal correction, so you hear clean audio, while the HL2 still receives the corrected signal.

- Same latency and same TX→RX ramp as the original monitor, so no added click.
- Not used in CW: it has no effect on the sidetone.

---

## RAC (Canada) HF band plan

Checkbox **"Use RAC HF band plan"** in **Setup → General → H/W Select → Region** (default: off). Available only with the **United States** region: Canada and the US are both in IARU Region 2, with the same band edges and the same 60 m rules (USB / CW / digital only, 2.8 kHz maximum). Only the band plan inside the bands and the 60 m channels are different.

When checked:

- The band labels (CW, Digital, Phone, SSTV…) follow the [Radio Amateurs of Canada band plans](https://www.rac.ca/operating/bandplans/), from 2200 m to 10 m.
- The **60 m channels** (blue areas on the panadapter) follow the [Canadian allocation](https://www.rac.ca/60metres/) of July 2022: 5332, 5348, 5373 and 5405 kHz, plus the **5351.5 – 5366.5 kHz** segment.
- All other bands, broadcast and time-signal labels (WWV, CHU…) stay as in the US band plan.
- Uncheck the box to go back to the standard US band plan.

The band plan is read from `Thetis_RAC_BP.xml`, next to `Thetis.exe` (included in the release zip). Your settings database is never edited by hand. The file is fully checked before it is used; if it is missing or has an error, Thetis keeps the US band plan and shows a message that names the problem.

> [!NOTE]
> The band plan only changes the labels and the 60 m channels. It does not change where Thetis allows you to transmit: transmit limits are the same as the US region. As always, you are responsible for following your licence conditions.

Advanced: a copy of `Thetis_RAC_BP.xml` placed next to `database.xml` (`%APPDATA%\OpenHPSDR\…`) takes priority over the one next to `Thetis.exe`. The source of the band plan file is in [Thetis-RAC-Band-Plan](https://github.com/Aleziss/Thetis-RAC-Band-Plan).

---

## Operating notes

- **PureSignal in AM:** see [AM with PureSignal](#am-with-puresignal).
- **Checking PureSignal after changes:** "Correcting" status, feedback between 128 and 181, AmpView unchanged.
- **Monitor latency:** can be reduced in Setup → DSP → Options (Low Latency filter type, filter size, TX buffer size) and in the ASIO buffer settings.
- A low "thump" can be heard in the monitor at RX/TX transitions in AM. This also exists in stock Thetis (the carrier is DC in the I channel).
- **Reading the RF envelope on a scope:** an AM signal looks like a mirror image above and below the centre line; look at the top half only. Flat tops mean saturation somewhere in the chain. An envelope that changes shape with the trigger level is a sampling effect of the scope (use Peak Detect if available).

---

## Roadmap

- [x] HL2 IO Board / ATU: TUNE button, SHIFT+TUN, CAT and MIDI commands
- [x] AM Transmit Asymmetry
- [x] AM Transmit Carrier Control (AMC / DCC)
- [x] Mono monitor
- [x] Pre-PureSignal monitor
- [x] SAS (synchronous AM stereo)
- [x] ISB / single-sideband DSB receive (no wobble)
- [x] Independent sideband filters in SAM and DSB
- [x] RAC (Canada) HF band plan
- [ ] Noise reduction on both channels in SAS / ISB
- [ ] Coherent DSB (Costas loop): mono DSB without wobble and without the binaural rotation
- [ ] DCC sensitivity setting

---

## For developers

This repository holds the **complete source** of MI0BOT's Thetis v2.10.3.15 with the mods, ready to build, in [`Project Files/Source`](Project%20Files/Source). It is **not** needed to install this version (see [Installation](#installation)).

- Every change is marked with `VA2CST` comments (`// VA2CST - ... - begin` / `// VA2CST - ... - end`). Search the source for `VA2CST` to see all of them.
- [CODE_CHANGES.md](CODE_CHANGES.md) shows the HL2 IO Board / ATU changes with a short explanation.
- [DEVELOPERS.md](DEVELOPERS.md) explains how and why the AM, receive and monitor code was changed.

### Modified files

| File | Features |
|---|---|
| `Console/console.cs` | ATU (time limit, TUNE button, `SHIFT+TUN`, CAT/MIDI entry points); AM / receive / monitor options; RAC 60 m channels |
| `Console/console.Designer.cs` | Mode button labels (SAS / ISB), right-click on mode and MON buttons |
| `Console/setup.cs`, `Console/setup.designer.cs` | AM/SAM/DSB page, Monitor options, RAC band plan checkbox |
| `Console/dsp.cs`, `Console/radio.cs`, `Console/cmaster.cs` | Links between Thetis and the new WDSP / ChannelMaster functions |
| `Console/database.cs` | RAC band plan loader |
| `Console/ucInfoBar.cs`, `Console/PSForm.cs` | "Correcting" in the bar after a Single Cal |
| `Console/titlebar.cs`, `Thetis.csproj` | "+ Mods N (VA2CST)" in the title bar, build date, branch and commit |
| `Console/HPSDR/IoBoardHl2.cs` | A "busy" answer from the HL2 is not taken as register data |
| `Console/CAT/CATCommands.cs`, `CATParser.cs`, `CATStructs.xml` | `ZZTT` and `ZZTY` CAT commands |
| `Console/Midi2CatCommands.cs` | `HL2AutoTune` and `HL2TunerResetBypass` MIDI methods |
| `Midi2Cat/Midi2Cat.Data/CatCmdDb.cs` | MIDI commands 802 "HL2 Auto Tune" and 803 "HL2 Tuner Reset/Bypass" |
| `wdsp/ammod.c`, `ammod.h`, `TXA.c` | AM asymmetry and carrier control (AMC / DCC) |
| `wdsp/amd.c`, `amd.h`, `RXA.c`, `patchpanel.c`, `patchpanel.h`, `main.c`, `iobuffs.c` | SAS, ISB, independent sidebands, stereo output |
| `ChannelMaster/cmaster.c`, `cmaster.h`, `pipe.c`, `sidetone.h` | Mono monitor and pre-PureSignal monitor |

### HL2 IO Board / ATU details (`console.cs`)

- **Auto tune time limit:** `TUNE_TIMEOUT` raised from 125 (~20 s) to **225** (~35 s). The auto tune routine is called about every 160 ms, and the constant is a `byte` (maximum 255, about 40 s). The fault message display time (`FAULT_TIMEOUT = 50`, ~8 s) is unchanged.
- **TUNE button on the tuner:** a new variable `key_was_high` tracks the KEY line (In2, bit 2 of `REG_INPUT_PINS`). In the IO Board polling loop, when In2 goes from HIGH to LOW while auto tune is idle, Thetis starts the tune and keeps the carrier while KEY stays LOW. A new `case AutoTuneState.Idle` in `ProtocolEvent.RequestRF` handles the RF request in that situation.
- **`SHIFT+TUN`:** a new state `Bypass` is added at the end of `AutoTuneState`. On `SHIFT+TUN`, Thetis writes **2** to `REG_ANTENNA_TUNER` on the next I2C cycle (no RF), then releases TUN. The IO Board firmware makes the 70 ms START pulse.
- **CAT and MIDI:** `HL2TunerRequest(bool bypass)` follows exactly the same path as a click on TUN with `CTRL` or `SHIFT`, after checking that the IO Board auto tune is ready. `HL2TunerStop()` releases TUN during a tune, and `HL2AutoTuneActive` tells if a tune is in progress.

**Making the release zip:** after *Rebuild Solution* on the branch `main`, run `packaging\make-release.bat`. The list of files is in `VA2CST-Mods-Setup.bat` only (`REPLACE` and `ADD`).

**Building:** open `Project Files\Source\Thetis_VS2026.sln` and build **Release / x64** with Visual Studio (".NET desktop development" and "Desktop development with C++" workloads). The WiX installer project can be ignored. Built and tested with Visual Studio 2026 Community (version 18.13.0). The build copies `CATStructs.xml` to `Project Files\bin\x64\Release\` with `Thetis.exe` and `Midi2Cat.dll`.

**Reapplying the changes to a new version of Thetis:** reapply each `VA2CST` block. Before reusing `ZZTT`, `ZZTY` and the MIDI numbers 802 / 803, check that the new version does not already use them, in **all three** CAT files (`CATParser.cs`, `CATCommands.cs` **and** `CATStructs.xml`) and in `CatCmdDb.cs`. Some CAT methods exist in `CATCommands.cs` without being declared in `CATParser.cs` (for example `ZZQA` / `ZZQB`).

---

## Video Demonstration

A demonstration of the TUNE button with a previous version: [YouTube](https://youtu.be/9eE7b4Y-6QY?si=WgPXGFOQaXzIzFvE).

---

## Credits and license

- **Thetis** — Richard Samphire MW0LGE and contributors
- **HL2 fork** — Reid Campbell MI0BOT
- **WDSP** — Warren Pratt NR0V
- Original **PowerSDR** — FlexRadio Systems
- [N2ADR HL2 IO Board](https://github.com/jimahlstrom/HL2IOBoard) — Jim Ahlstrom N2ADR
- K9EQ, *AH-4 Design and Operation* (Icom AH-4 protocol)
- Band plan — [Radio Amateurs of Canada](https://www.rac.ca/operating/bandplans/)
- Modifications — **Claude Perreault, VA2CST / VA2HZ** — 2026

This project is distributed under the same license as Thetis (GNU GPL). See [LICENSE](LICENSE).

This is an experimental, unofficial build. Use at your own risk, and always check your transmitted signal.

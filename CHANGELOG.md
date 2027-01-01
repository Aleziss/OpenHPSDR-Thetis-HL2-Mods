# Changelog - VA2CST Mods

The version is shown in the Thetis title bar, for example `+ Mods 1 (VA2CST)`.
`dev` means a version in progress; the name in brackets is the git branch and commit it was built from.

## Mods 4 (in progress)

- **Modern controls (option, off by default):** the drop-down lists, number boxes, text boxes and frames of the main window use the buttons and the colours of the skin, instead of the white Windows look. Works with all skins, nothing to add to them. Setup > Appearance > Skins.
- **Grouped layout (option, off by default):** the groups of controls of the main window stay together instead of spreading when the window gets larger, so the room for containers is always in the same place. The left and right columns no longer move when RX2 is turned on. Spread (original), Left, Center or Right, and "Extend S-meter" to let the RX1 meter fill the room up to VFO B. Setup > Appearance > General > Main Window Layout.

## Mods 3 - 2026-12-31 (`v2.10.3.15_va2cst_mods_3`, based on Thetis 2.10.3.15 HL2 by MI0BOT)

- **TX monitor:** the "Mono (I only)" and "Pre-PS" options now also work when you listen through VAC or TCI. In Mods 1 and 2 they only worked on the main audio output (cmASIO).

## Mods 2 - 2026-12-29 (`v2.10.3.15_va2cst_mods_2`, based on Thetis 2.10.3.15 HL2 by MI0BOT)

- **IO Board:** a "busy" answer from the HL2 is no longer taken as register data. It could look like the TUNE button of the tuner, or like a fault ([MI0BOT issue 153](https://github.com/mi0bot/OpenHPSDR-Thetis/issues/153)).
- **AM Transmit Asymmetry:** loud positive peaks are now rounded instead of cut off sharply. The sharp cut made peaks go past the PureSignal calibration range. Automatic, no setting; nothing changes when asymmetry is off.
- **PureSignal bar:** after a Single Cal (or Restore), the bar under the spectrum shows a green "Correcting" on transmit. It stayed grey, as if PureSignal was off, although the correction was applied.
- **Title bar:** shows the mod version, and the branch and commit for versions in progress. The build date is correct again on recent versions of Windows.
- **Installation:** the zip now contains `VA2CST-Mods-Setup.bat`, which installs the mods or puts the original Thetis back (backup of the original files, version check).
- **Source:** the repository now holds the complete Thetis source, ready to build. License file corrected to GPL v2, the license of Thetis.

## Mods 1 - 2026-12-16 (pre-release `v2.10.3.15_va2cst_mods_1`)

- AM Transmit Asymmetry and Carrier Control (AMC / DCC)
- SAS (synchronous AM stereo), ISB (DSB without wobble), independent SAM/DSB filters
- Mono monitor and pre-PureSignal monitor
- Optional RAC (Canada) HF band plan, with the Canadian 60 m channels
- All the HL2 IO Board / ATU features of the previous releases

## Earlier releases (HL2 IO Board / ATU only)

### ATU 3 - 2026-12-04 (`v2.10.3.15_va2cst_1`, based on Thetis 2.10.3.15)

- Auto tune time limit raised to about 35 s
- `SHIFT+TUN`: tuner reset/bypass (needs IO Board firmware v1.6)
- CAT commands `ZZTT` (auto tune) and `ZZTY` (tuner reset/bypass)
- MIDI commands "HL2 Auto Tune" and "HL2 Tuner Reset/Bypass"

### ATU 2 - 2026-05-30 (`v2.10.3.14_va2cst_2`, based on Thetis 2.10.3.14)

- Protection against an unwanted TX when Thetis starts without the pull-up resistor on J8 In2: the line must go from HIGH to LOW

### ATU 1 - 2026-05-29 (`v2.10.3.14_va2cst_1`, based on Thetis 2.10.3.14)

- Auto tune time limit raised to about 20 s
- Auto tune can be started from the TUNE button of the tuner

## Version numbers

- **Mods N** goes up by one at each release and never restarts, even when the Thetis version changes.
- Release tag: `v<Thetis version>_va2cst_mods_<N>`, for example `v2.10.3.15_va2cst_mods_2`.
- "ATU 1" to "ATU 3" are names given afterwards to the releases made before Mods 1. Their tags are unchanged.

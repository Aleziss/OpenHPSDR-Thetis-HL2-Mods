# Changelog - VA2CST Mods

The version is shown in the Thetis title bar, for example `+ Mods 1 (VA2CST)`.
`dev` means a version in progress; the name in brackets is the git branch and commit it was built from.

## Mods 2 (in progress, based on Thetis 2.10.3.15 HL2 by MI0BOT)

- **IO Board:** a "busy" answer from the HL2 is no longer taken as register data. It could look like the TUNE button of the tuner, or like a fault ([MI0BOT issue 153](https://github.com/mi0bot/OpenHPSDR-Thetis/issues/153)).
- **Title bar:** shows the mod version, and the branch and commit for versions in progress. The build date is correct again on recent versions of Windows.
- **Source:** the repository now holds the complete Thetis source, ready to build. License file corrected to GPL v2, the license of Thetis.

## Mods 1 - 2026-12-16 (pre-release `v2.10.3.15_va2cst_mods_1`)

- AM Transmit Asymmetry and Carrier Control (AMC / DCC)
- SAS (synchronous AM stereo), ISB (DSB without wobble), independent SAM/DSB filters
- Mono monitor and pre-PureSignal monitor
- Optional RAC (Canada) HF band plan, with the Canadian 60 m channels
- All the HL2 IO Board / ATU features of the previous releases

## Earlier releases (HL2 IO Board / ATU only)

See the [Releases](https://github.com/Aleziss/OpenHPSDR-Thetis-HL2-Mods/releases) page.

# Changelog

All notable changes to this project will be documented in this file.

## [Unreleased]

### Added

- Optional audio-synchronized haptics in Full39 mode, with a live toggle and adjustable vibration strength (0–127) in the Audio Studio interface.
- Stereo downmix for 48 kHz 7.1 Windows audio outputs.

### Fixed

- Publish the WPF interface after the engine so the self-contained package retains the correct WindowsBase.dll.

## [0.0.1] - 2026-08-01

### Added

- DualSense Audio Studio WPF interface.
- Bluetooth audio streaming to the DualSense speaker and headset jack.
- WASAPI loopback capture, Opus encoding, ClockFix, and SendQueue.
- Audio device selection, real-time volume control, and integrated diagnostics.
- Real DualSense image and vector XAML icons.
- RGB lighting controller clearly identified as BETA.
- DSX and HidHide compatibility notices.
- Self-contained builds for Windows x64 and x86.
- Automated GitHub Actions builds.
- English interface, engine output, scripts, and public documentation.

# Microphone Mute Indicator

I often forgot to press the "Unmute" button on calls or meetings because there was no visual indicator on my laptop. This project provides an indicator for the "Muted" state, which is only shown when an application is using the microphone.

[![Latest build artifacts](https://img.shields.io/badge/build-latest-blue)](https://github.com/jerapiblaze/micmute-indicator/actions/workflows/build.yml?query=branch%3Amaster%20event%3Apush)
[![Latest stable release](https://img.shields.io/github/v/release/jerapiblaze/micmute-indicator?label=stable%20release)](https://github.com/jerapiblaze/micmute-indicator/releases/latest/download/micmute-indicator-win-x64.zip)

![demo2](docs/img/demo2.png)

Features:

- Right-click to toggle OSD
- Left-click to toggle `Muted` state.

Currently, the build binaries are not signed, so you may have a Windows SmartScreen warning. You can ignore it and run the application anyway.

> The build binaries have GitHub attested signatures, so you can verify the integrity of the binaries by checking the signature.

> Hopefully one day I will get a code signing certificate and have the ability to sign the binaries.

Toast notification design from [G-Helper](https://github.com/seerge/g-helper).

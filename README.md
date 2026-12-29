# Touhou Compat Tool
A tool to easily install compatibility patches for Touhou games.

## Background
This tool attempts to streamline & simplify using compatibility patches.
- These patches resolve various issues relating to framerate & latency.
- Additionally allowing older titles to run on modern hardware with ease.

<div align='center'>
  <img width="482" height="383" src="https://github.com/user-attachments/assets/40fc5bdb-e56c-4f21-842c-bf2adde10925" />
</div>

## Patches
> [!NOTE]
> - All patches mentioned here are compatible with [thcrap](https://github.com/thpatch/thcrap).
> - This tool fetches game support metadata for the patches from [here](https://github.com/Aetopia/touhou-compat-tool/metadata).

> [!IMPORTANT]
> When using THBP or OILP, [d3d8to9](https://github.com/crosire/d3d8to9) will be implicitly installed.
> - For THBP, it is required for functioning with D3D8 titles.
> - For OILP, this is an optional component but recommended.

### [neopatch](https://github.com/astral4/neopatch)
A mod for end-to-end latency reductions, optimizations and other fixes.
- Leverages modern operating system features.
- Backports various features from vpatch & OILP.

### [OpenInputLagPatch (OILP)](https://github.com/khang06/OpenInputLagPatch)
> [!IMPORTANT]
> This patch is deprecated & superseded by neopatch.

>[!NOTE]
> - Download links may be found [here](https://maribelhearn.com/tools#OILP).

> [!CAUTION]
> - The tool installs OILP as `dinput8.dll`.

An alternative to vpatch which aims to reduce latency & fix framerate issues.
- Aims to be a drop in replacement for vpatch itself.
- Doesn't provide any windowing features like vpatch.

### [Touhou Borderless Patch (THBP)](https://github.com/Aetopia/touhou-borderless-patch)
> [!IMPORTANT]
> This patch is primitive & superseded by neopatch.

Provides proper borderless fullscreen & resizable window support.
- Attempts to address certain quirks with the games' engine.
- Isn't meant to be a replacement for vpatch, OILP or neopatch.

## Usage

> [!CAUTION]
> The tool will always perform a "clean" install or uninstall.
> - This means all patch related files will be removed beforehand.

### Basic

- [Download](https://github.com/Aetopia/touhou-compat-tool/releases/latest) the latest release of the tool.
- Click on <kbd>Search</kbd> & specify where to look.
- Click on <kbd>Install</kbd> to install the patches. 

### Advanced
By default, the tool will auto-select a preferred patch for a game.

This is done via various checks:
- Check if the game is an original or modified build.
- Check if the game was sourced from a disk or Steam.
- Check if the game has been updated to its latest version.

#### Customization
Once a game has been resolved & detected, you may customize it.

- Expand the dropdown to check what patches are supported.

  <img width="482" height="383" src="https://github.com/user-attachments/assets/705aa0a3-0a29-473b-a232-0c61beae8105" />

Click on <kbd>...</kbd> for options such as:

- Check where a game is located on disk.
  
  <img width="1013" height="383" src="https://github.com/user-attachments/assets/b4036960-e496-42ae-b26e-c4eb6447451d" />

- Inspect a game's installation properties.
  
  <img width="760" height="383" src="https://github.com/user-attachments/assets/4c621f27-fc2c-40f3-8291-34c0fd2bdf8d" />

## Credits
- [thpatch](https://github.com/thpatch) for providing [game executable metadata & information](https://mirrors.thpatch.net/nmlgc/base_tsa/versions.js).
- [https://maribelhearn.com](https://maribelhearn.com) for providing compiled binaries of OILP.

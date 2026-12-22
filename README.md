# GooberHelper ≽^•⩊•^≼
[![GooberHelper build test](https://github.com/zuccanium/GooberHelper/actions/workflows/run-tests.yaml/badge.svg)](https://github.com/zuccanium/GooberHelper/actions/workflows/run-tests.yaml)

GooberHelper is a helper mod for Celeste that adds variant-like physics and visual options to the game. both mappers and players can control these options to expand what's possible to do in Celeste.

## demos
<details>
  <summary>demo of earliest features with a tool assisted speedrun of a vanilla Celeste segment (expand me)</summary>

  https://github.com/user-attachments/assets/aacd5766-405d-44a9-a13a-38e68e802a77

</details>

<details>
  <summary>demo of new features recorded in august 2025 (expand me too)</summary>

  https://github.com/user-attachments/assets/94643343-9d08-46db-8b67-1592fd643b6e
  
</details>

<details>
  <summary>swimming demo recorded by <a href="https://gamebanana.com/members/3097622">Nebulae</a> (expand me three)</summary>

  https://github.com/user-attachments/assets/f5e17e78-cd5e-4562-959a-cfab2161d781
  
</details>

## features
below is a very high level overview of what this mod does. the in-game options menu has short descriptions for each option, and each entity should have a basic labeling for the [Lönn editor](https://github.com/CelestialCartographers/Loenn). in the future, [the wiki](https://github.com/zuccanium/GooberHelper/wiki) will have further documentation, but for now, feel free to ask me about stuff personally.

### options
- **physics options**: modify the physics engine of the game to make some really weird/cool/esoteric stuff possible.
- **visual options**: provide supplementary visual effects for options and random other visual modifications.
- **miscellaneous optiosn**: utilities and game modifications that don't quite qualify for the physics category.

### settings
- **debug map physics**: adds a rigid body simulation to the debug map, with individual rooms as the bodies to be simulated. also adds a rudimentary fluid simulation within individual rooms (you can flood rooms you dont like with water).
- **mouse joystick**: allows you to use your mouse as a mock-joystick in Celeste, letting keyboard players do analog-only gameplay (like weird feather stuff).
- **fast menuing**: increases the speed you can move through menus in Celeste. also speeds up animations like the pre-chapter postcard. (this one should really be its own mod; feel free to steal my code for that!)

### important entities
- **fluid simulation**: implements a [GPU-based Navier-Stokes solver](https://developer.nvidia.com/gpugems/gpugems/part-vi-beyond-triangles/chapter-38-fast-fluid-dynamics-simulation-gpu) as a Celeste entity for visual decoration. provides options to customize player/entity interaction and fluid parameters.
- **waterfall**: water-based entity that forces the player downwards. designed for a specific map with CustomSwimming and put into here because why not.

### important triggers
- **GooberHelper options**: provides an interface for mappers to control which options are active in parts of a modded map.
- **zero frame protector**: provides basic support for protecting players from zero-frames (where the discrete physics update invervals of the game skip over all possible frames where an input is possible).

## installation
GooberHelper is available to download on its [GameBanana page](https://gamebanana.com/mods/513512) and through [the Olympus mod manager](https://everestapi.github.io/). i also plan to create Github releases at some point in the future.

if you want to build it yourself, you can clone this repository into your Celeste mods folder and run the following command:
```bash
dotnet publish -c Release
```

## why is it called that
i thought of the name in late 2023 and it just stuck.

## license
### MIT license
do what you want with this project; just don't do anything evil idk.

![buh](https://media1.tenor.com/m/ITa81jyIccYAAAAd/rinmya-gleep-glorp.gifmya-gleep-glorp.gif "hi")

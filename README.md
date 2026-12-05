# Lonely

A **third-person 3D game prototype** developed with **Unity and C#**, combining character animation, environmental exploration, terrain, camera systems, and gameplay-oriented 3D assets.

<!-- MÍDIA: inserir GIF ou vídeo curto em docs/media/lonely-gameplay.gif mostrando exploração, movimentação e animações do personagem. -->
<!-- MÍDIA: inserir captura do ambiente 3D em docs/media/lonely-environment.png. -->

## Overview

Lonely is a Unity game-development project centered on a 3D character and environment. The repository contains a complete Unity project together with a Windows build, 3D modeling resources, references, and animation assets.

The project includes a dedicated animation collection with character actions such as **idle, crouching, jumping, falling, flying, aiming, reloading, weapon idle, and grenade throwing**, indicating a prototype focused on a character with a broad movement and interaction animation set. fileciteturn41file0

## Character and Animation

Character animation is an important part of the project. The Unity project contains imported FBX animation assets covering locomotion and action states, including crouching, jumping, falling, aiming, weapon handling, reloading, and throwing. fileciteturn41file0

The project also includes Unity's **Animation Rigging** package, providing tooling for character rigging and procedural animation workflows. fileciteturn54file0

## Camera and Presentation

The project uses **Cinemachine 2.8.9** for camera systems and **Timeline 1.6.4** for timeline-based sequences. These technologies provide the foundation for controlled third-person camera behavior and cinematic or scripted sequences. fileciteturn54file0

## Environment and 3D Production

The repository contains dedicated resources for 3D models and environmental construction. Unity's **Polybrush** and **Terrain Tools** packages are included, indicating the use of Unity tools for editing geometry and creating or shaping terrain directly inside the engine. fileciteturn54file0

The project also maintains a separate `ModelosBlender` directory, connecting external 3D asset creation with the Unity production workflow.

## Build

The repository includes a Windows build named `LonelyGame.exe` together with its Unity runtime data in `Bildings/`. This build demonstrates that the prototype was packaged as a standalone Windows application. Keep the executable, `LonelyGame_Data/`, `MonoBleedingEdge/` and the Unity runtime files together when running it.

## Running the project

**Windows build:** open the [`Bildings/` directory](https://github.com/PietroRodrigues/Lonely/tree/main/Bildings) and run `LonelyGame.exe`. Do not move the executable away from its companion data and runtime files.

**Unity Editor:** install **Unity 2021.3.13f1** and open the `LonelyGame/` directory through Unity Hub.

<!-- ARTEFATO: se uma versão distribuível for publicada futuramente, adicionar aqui o link para a GitHub Release. A build atualmente versionada está na pasta Bildings/. -->

## Technologies

- **Unity 2021.3.13f1** — game engine and project framework
- **C#** — gameplay and game-system programming
- **Cinemachine 2.8.9** — camera management
- **Animation Rigging 1.1.1** — character rigging and animation systems
- **Universal Render Pipeline 12.1.7** — rendering pipeline
- **Polybrush 1.1.2** — mesh and environment editing
- **Terrain Tools 4.0.3** — terrain creation and editing
- **Timeline 1.6.4** — timeline and sequence authoring
- **TextMeshPro 3.0.6** — text rendering
- **Unity Recorder 3.0.3** — recording and capture tools
- **Unity Physics** — collision and physical interaction systems
- **FBX** — imported 3D models and animation assets
- **Blender** — external 3D modeling workflow

The project's Unity version is explicitly configured as **2021.3.13f1**, while its package configuration confirms the use of Cinemachine, Animation Rigging, Polybrush, Terrain Tools, URP, Timeline, TextMeshPro, and Recorder. fileciteturn40file0 fileciteturn54file0

## Project Structure

```text
Lonely/
├── LonelyGame/       # Main Unity project
├── ModelosBlender/   # 3D modeling resources
├── Referencias/      # Development references
├── Bildings/         # Windows build artifacts
└── README.md
```

## Development Focus

Lonely demonstrates a broader 3D game-development workflow, combining:

- Character animation and rigging
- Third-person camera systems
- 3D environment construction
- Terrain editing
- External 3D asset production
- Unity asset integration
- Animation and cinematic tooling
- Standalone game builds

## Status

Personal game-development prototype. The repository represents an experimental project and development study rather than a finished commercial game.
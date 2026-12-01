# Procedural Terrain Generator

A procedural generation library built in **Unity (C#)** that synthesizes detailed mountain environments and populates them with procedurally generated houses using multi-layered noise signals and diverse generation algorithms.

## Overview

Designing large-scale, believable 3D natural environments manually is time-consuming and limits rapid iteration. Developed as a Bachelor's Degree Thesis (*Trabajo de Fin de Grado*), this project provides a modular library for Unity to automate the creation of cohesive mountain landscapes and settlements.

By combining multiple noise signals with distinct procedural generation techniques, the system constructs realistic elevation profiles and populates them with varied architectural structures, enabling the automated creation of high-detail environments.

## Key Features

* **Multi-Noise Terrain Synthesis:** Combines different noise signals to sculpt organic mountain ranges, valleys, and natural elevation variations.
* **Procedural House Generation:** Generates diverse building variations using dedicated procedural generation techniques, avoiding repetitive environment assets.
* **Terrain-Aware Placement:** Integrates architectural structures into the generated mountain landscape for cohesive scene composition.
* **Reusable Unity C# Library:** Structured as a clean, extensible library ready to be imported and configured within Unity projects.

## Architecture

The project is organized into modular components within Unity:

* **Noise & Terrain Pipeline:** Evaluates and blends multiple noise functions to generate terrain height data, surface contours, and environmental relief.
* **Procedural Structure Generator:** Implements rule-based and procedural algorithms to assemble varied house geometries and distribute them across the terrain.

## Demo & Thesis

https://github.com/otapogit/TFG_Procedural/raw/main/demo_video.mp4

* **Bachelor's Thesis:** [Read the full thesis document (Spanish)]((https://github.com/otapogit/TFG_Procedural/blob/main/Thesis_carlos_turro.pdf))

# Asteroid Survival 🚀

**Unity 6000.3.10f1 · C#**

Rotate, thrust and survive a field of incoming asteroids. A Unity 2D arcade project exploring physics-based movement and a score-and-life gameplay loop.

[Portfolio](https://github.com/ArushiNaik) · [Browse source](https://github.com/ArushiNaik/Asteroids_Game)

## What to explore

- Physics-based ship movement and screen wrapping.
- Projectile shooting and asteroid spawning.
- Collision handling and explosion effects.
- Score, lives and respawn invincibility.

## A guide to the code

- `Assets/ShipController.cs` — movement, shooting and collisions
- `Assets/Asteroid.cs` — asteroid behavior
- `Assets/GameManager.cs` — game state
- `Assets/Bullet.cs` — projectiles

## Run locally

Clone the repository and add its root in Unity Hub. Install **Unity 6000.3.10f1**, matching `ProjectSettings/ProjectVersion.txt`, then let packages and assets import.

Open `Assets/Scenes/SampleScene.unity` and press Play. Keep the checked-in package configuration when opening the project rather than upgrading the editor automatically.

### Controls

Horizontal input rotates the ship; **Up Arrow** applies thrust; **Space** fires. See `Assets/ShipController.cs` for the implementation.

## Project notes

This README describes the checked-in game project. Editor import and gameplay were not retested during the documentation update. Third-party assets, packages and sample content retain their original attribution and licensing; inclusion does not imply original authorship of every asset.

## Context

A project in [Arushi Naik’s portfolio](https://github.com/ArushiNaik).

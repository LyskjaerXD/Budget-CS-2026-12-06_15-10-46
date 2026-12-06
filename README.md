# BUDGET CS – Mini Project

![Gameplay Screenshot](Images/gameplay.png)

## Overview of the Game

BUDGET CS is a simple first-person shooter inspired by Counter-Strike, developed in Unity as part of the Mini-Project.

The player explores a 3D environment, equipped with a weapon that can shoot bullets at targets and enemy characters. The main objective is to aim and shoot at enemies while interacting with the environment.

The game combines first-person movement, physics-based shooting mechanics, enemy AI and 3D level design.

**Genre:** First-Person Shooter (FPS)

### Main Parts of the Game

- **Player** – Controlled using keyboard and mouse inputs. The player can move around the environment and look in different directions.
- **Camera** – A first-person camera that follows the player's movement and mouse input.
- **Weapon** – Allows the player to shoot bullets using the mouse.
- **Bullets** – Physical projectiles using Rigidbody physics and collision detection.
- **Bullet Impacts** – Particle effects and bullet holes are created when bullets collide with walls and targets.
- **Enemies** – Enemy characters have a health system and can take damage from the player's bullets.
- **Enemy AI** – Enemies use NavMesh pathfinding to navigate the environment and follow the player.
- **Environment** – A 3D level created using ProBuilder, containing walls, stairs, obstacles and lighting.

### Game Features

- First-person player movement and camera controls.
- Physics-based shooting mechanics using Rigidbody.
- Bullet impact particle effects.
- Bullet holes on walls and targets.
- Enemy health and damage system.
- AI-controlled enemies using NavMesh pathfinding.
- Navigation around obstacles and stairs.
- Custom lighting using Spot Lights and other light sources.

## Running It

1. Download and install Unity 6.5.
2. Clone or download the project from GitHub.
3. Open the project using Unity Hub.
4. Open the main game scene.
5. Press Play to start the game.

**Controls:**

| Input | Action |
|---|---|
| WASD | Move |
| Mouse | Look around |
| Left Mouse Button | Shoot |

The game is designed to be played using a keyboard and mouse.

## Project Parts

### Scripts

- **Weapon** – Handles the weapon functionality, including shooting, bullet instantiation and firing mechanics.
- **Bullet** – Handles bullet physics, collision detection, bullet impact effects and bullet holes.
- **EnemyHealth** – Manages enemy health and damage. Enemies are destroyed when their health reaches zero.
- **BotAI** – Controls enemy movement and navigation using the NavMesh Agent. The enemy follows the player's position.
- **GlobalReference** – Provides shared references to objects used throughout the game, including bullet impact effects.

### Models & Prefabs

- **Environment** – The 3D game level, built using Unity ProBuilder.
- **EnemyBot** – An enemy character created using Unity 3D objects.
- **Bullet** – A projectile prefab used by the weapon system.
- **Bullet Impact Effect** – Particle effects used when bullets collide with objects.
- **Bullet Hole** – A visual impact prefab placed on walls and targets.
- **Wall Lamps** – Lighting objects used to illuminate the environment.

### Technologies Used

- Unity 6.5
- C#
- Unity AI Navigation (NavMesh)
- ProBuilder
- Rigidbody Physics
- Particle System
- Universal Render Pipeline (URP)

## Time Management

| **Task** | **Time it Took (in hours)** |
|---|---:|
| Setting up Unity project and initial project configuration | 0.5 |
| Installing and creating the 3D level using ProBuilder | 1 |
| Implementing player movement and camera controls | 1 |
| Creating weapon system and bullet shooting mechanics | 3 |
| Implementing bullet physics using Rigidbody and collisions | 0.5 |
| Creating bullet impact particle effects | 0.5 |
| Implementing bullet holes on walls and targets | 0.5 |
| Creating enemy target and health/damage system | 1 |
| Implementing wall lighting using Spot Lights | 0.5 |
| Setting up NavMesh Surface and baking the navigation mesh | 1 |
| Collisions and bugfixing errors with multiple collisions at once | 0.5 |
| Implementing enemy AI using NavMesh Agent and BotAI | 1.5 |
| Playtesting, debugging and fixing implementation errors | 1 |
| Code documentation | 0.5 |
| Creating README | 1 |
| **All** | **14** |

## References

Add references to external assets, packages, tutorials and other resources used during development.

- Unity AI Navigation documentation: https://docs.unity3d.com/Packages/com.unity.ai.navigation@latest
- Unity ProBuilder documentation: https://docs.unity3d.com/Packages/com.unity.probuilder@latest
- FPS full game tutorial: https://youtube.com/playlist?list=PLtLToKUhgzwm1rZnTeWSRAyx9tl8VbGUE&si=zQMBhbhEKPjHeCHp

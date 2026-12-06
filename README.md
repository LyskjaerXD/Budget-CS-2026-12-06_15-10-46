# BUDGET CS – Mini Project

![Gameplay Screenshot](Images/gameplay.png)

## Overview of the Game

BUDGET CS is a (very) simple first-person shooter inspired by Counter-Strike.

The player is set in a a 3D environment, where they are equipped with a weapon that can shoot bullets at targets and enemy characters. The main objective is to aim and shoot at enemies while interacting with the environment.

The game combines first-person movement, physics-based shooting mechanics, enemy AI and 3D level design.

**Genre:** First-Person Shooter (FPS)

### Main Parts of the Game

- **Player** – Controlled using keyboard and mouse inputs.
- **Camera** – A first-person camera that follows the player's movement.
- **Weapon** – Allows the player to shoot bullets using left-click.
- **Bullets** – Physical projectiles using Rigidbody physics and collision detection.
- **Bullet Impacts** – Particle effects and bullet holes are created when bullets collide with walls.
- **Enemies** – Enemy characters have a health system and can take damage from the player's bullets.
- **Enemy AI** – Enemies use NavMesh pathfinding to navigate the environment and follow the player with a slower speed.
- **Environment** – A 3D level created using ProBuilder containing walls, stairs and lighting.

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
5. The game requires a computer with a mouse and keyboard.

## Project Parts

### Scripts

- **Weapon** – Handles the weapon functionality - including shooting and firing mechanics.
- **Bullet** – Handles bullet physics, collision detection, bullet impact effects and bullet holes.
- **EnemyHealth** – Manages enemy health and damage taken.
- **BotAI** – Controls enemy movement and navigation using NavMesh Agent and NavMesh Surface. 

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
- Unity AI Navigation documentation: https://docs.unity3d.com/Packages/com.unity.ai.navigation@latest
- Unity ProBuilder documentation: https://docs.unity3d.com/Packages/com.unity.probuilder@latest
- FPS full game tutorial: https://youtube.com/playlist?list=PLtLToKUhgzwm1rZnTeWSRAyx9tl8VbGUE&si=zQMBhbhEKPjHeCHp

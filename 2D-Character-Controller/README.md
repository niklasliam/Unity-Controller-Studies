[Unity Fundamentals](../README.md) / 2D

# 2D Character Controller

Cross a series of stone platforms using a second jump to reach the high ledge. I built the movement controller in C# using Unity's 2D physics system.

![The player in midair on the approach to a high ledge](docs/jump.png)

[Watch gameplay (MP4)](docs/gameplay.mp4?raw=true) · [Main menu](docs/menu.png) · [Ground view](docs/landing.png)

## Controls

| Action | Key |
| --- | --- |
| Move | A / D or left / right arrow |
| Jump | Space |
| Double jump | Press Space again in midair |
| Pause or resume | Esc |

## How the second jump works

The [player controller](Assets/Scripts/Player%20Movement.cs) reads input in Update and applies horizontal movement in FixedUpdate. Changing direction mirrors the character by reversing its horizontal scale.

For the second jump, I reset only the vertical component of the Rigidbody2D velocity before applying an upward impulse. That keeps the character moving sideways while giving the second jump a consistent starting point, even when the character is already falling.

[Pause menu](Assets/Scripts/Game%20Menu.cs) · [Both prototypes](../README.md)

## Credits

I implemented the controller and game logic. The artwork and textures came from course materials on Udemy. Audio came from [Freesound](https://freesound.org/).

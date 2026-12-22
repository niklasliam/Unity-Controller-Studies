[Unity Fundamentals](../README.md) / 3D

# 3D Ball Kicker

Guide a ball through an obstacle course. A collision with a red obstacle sends the ball back to its starting point. Reaching the flag plays a victory sound.

![The green ball at the entrance to a narrow obstacle course](docs/obstacles.png)

[Obstacle course (32 s)](docs/obstacle-run.mp4?raw=true) · [Goal approach (16 s)](docs/gameplay.mp4?raw=true) · [Course overview](docs/overview.png) · [Target area](docs/goal.png)

## Controls

| Action | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Move | WASD | Left stick |
| Look | Mouse | Right stick |
| Jump | Space | South face button |
| Pause | Esc | Start |

## How movement and collisions work

**Camera-relative movement.** The [player controller](Assets/Scripts/Player%20Movement.cs) rotates the movement vector by the camera's yaw. Turning the camera changes which way forward points. Looking up leaves horizontal movement unchanged. A downward ray checks for ground before a jump.

**Ball reset.** In [Ball Logic](Assets/Scripts/Ball%20Logic.cs), I check the collision tag to distinguish an obstacle from the target. An obstacle hit plays a sound and clears both linear and angular velocity before moving the ball back to its starting point. This prevents a spinning ball from rolling away immediately after a reset.

[Camera code](Assets/Scripts/Camera%20Behavior.cs) · [Input bindings](Assets/Scripts/Player%20Controls.inputactions) · [Both prototypes](../README.md)

## Credits

I implemented the movement and gameplay systems. The project includes LowlyPoly's Stylized Grass Texture and audio from [Freesound](https://freesound.org/).

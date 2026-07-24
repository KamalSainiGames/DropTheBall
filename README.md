# Ball Launcher Game: Drop The Ball

A simple 2D physics-based ball launcher game made in Unity. The player drags the mouse to launch the ball toward the target while avoiding failure conditions. The game contains multiple levels, score tracking, and automatic level progression.

---

## Controls

- **Left Mouse Button (Hold & Drag)** – Aim the ball
- **Release Left Mouse Button** – Launch the ball
- **Also for Mobile**
---

## Gameplay

- Drag and release to launch the ball.
- The ball must touch the **Curve Platform** before entering the **Target Box**.
- If the ball falls into the **Fall** area, the player loses that attempt.
- Completing a level awards **+100 points**.
- Failing deducts **10-20 points**.
- The game automatically loads the next level after a successful attempt.

---

## Implementation Approach

The project is divided into three main scripts:

### BallLauncher
- Handles drag input.
- Draws the predicted trajectory.
- Launches the ball using Unity's Rigidbody2D physics.

### BallResetController
- Detects win and fail conditions.
- Resets the ball after each attempt.
- Ensures the player touches the required platform before winning.

### GameManager
- Manages game flow.
- Handles score updates.
- Controls level loading and progression.
- Displays Win and Fail UI panels.

---

## Surface Interaction Logic

The game uses Unity's collision and trigger system.

- **CurvePlatform** → Sets a flag indicating the required surface has been touched.
- **TargetBox** → Player wins only if the Curve Platform was touched first.
- **Fall** → Triggers the fail state and resets the ball.

This logic prevents players from directly launching the ball into the target without interacting with the required surface.

---

## Challenges Faced

- Preventing players from directly entering the target box.
- Resetting the ball correctly after win or fail.
- Managing level progression.
- Handling physics-based launches consistently.

---

## Future Improvements

If given more time, I would add:

- More challenging levels
- Sound effects and background music
- Better UI animations
- Particle effects
- Pause menu
- Mobile touch controls
- Save high scores
- Improved trajectory visualization

---

## Engine

- Unity
- C#

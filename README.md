# 🌙 Lua Lander

**Lua Lander** is a 2D physics-based lunar landing game developed with Unity and C#. Inspired by the classic Lunar Lander gameplay, the game challenges players to control a spacecraft, manage fuel, collect coins, and land safely on designated landing pads.

The project was created as a personal game development project to practice Unity fundamentals, C# programming, and game architecture.

## 🎮 Gameplay

Your mission is to navigate the lunar lander through each level and land safely without crashing.

- 🚀 **Spacecraft Control** — Apply thrust and rotate the lander to control its movement.
- 🌍 **2D Physics** — Manage gravity, momentum, and rotation while navigating the terrain.
- ⛽ **Fuel Management** — Use fuel carefully and collect fuel pickups to continue flying.
- 🪙 **Coin Collection** — Collect coins to increase your score.
- 🎯 **Landing Challenges** — Land on designated landing pads with a safe speed and angle.
- 🏆 **Scoring System** — Earn points based on landing performance and landing pad score multipliers.
- 🗺️ **Multiple Levels** — Progress through levels with different landing challenges.

## 🕹️ Controls

| Key | Action |
|---|---|
| ↑ Up Arrow | Apply thrust |
| ← Left Arrow | Rotate left |
| → Right Arrow | Rotate right |

*Controls are based on the current project implementation and may change as development continues.*

## 🛬 Landing System

A successful landing requires careful control of both speed and spacecraft orientation.

- **Landing Speed:** Touch down without exceeding the safe landing speed.
- **Landing Angle:** Keep the lander upright when touching the landing pad.
- **Landing Score:** Earn points based on landing accuracy and speed.
- **Score Multipliers:** Different landing pads can provide different score multipliers.

Landing too fast or at an excessive angle can cause the spacecraft to crash.

## 🛠️ Built With

- **Game Engine:** Unity
- **Programming Language:** C#
- **Rendering:** Universal Render Pipeline (URP) — 2D
- **Physics:** Unity 2D Physics (`Rigidbody2D`, collision detection)
- **Input:** Unity Input System
- **UI:** Unity UI / TextMeshPro

## 🧩 Technical Highlights

This project focuses on building maintainable gameplay systems using Unity and C#.

- **Event-Driven Architecture:** Use C# events and `EventHandler` to communicate between gameplay components without tightly coupling them.
- **Game Management:** Manage scores, level progression, and game states.
- **Physics-Based Movement:** Apply forces and torque to control spacecraft movement.
- **Landing Evaluation:** Use vector calculations to evaluate the lander's orientation and landing performance.
- **Fuel and Coin Systems:** Handle collectible objects, fuel consumption, and score updates.
- **Object-Oriented Programming:** Practice encapsulation, component-based design, and communication between MonoBehaviour scripts.

## 📚 What I Learned

- Working with Unity's 2D physics system.
- Implementing movement and collision detection in C#.
- Designing event-based communication between game systems.
- Managing gameplay states, scores, and level progression.
- Organizing a Unity project and preparing builds for distribution.
- Using Git and GitHub for version control.

## 🚀 Getting Started

### Requirements

- Unity Hub
- A compatible Unity Editor version for this project

### Run the Project

1. Clone the repository:

   ```bash
   git clone https://github.com/fujimaru18/Lua-Lander.git
   ```

2. Open Unity Hub.
3. Select **Add project from disk** and choose the cloned project folder.
4. Open the project with a compatible Unity version.
5. Open the game's main scene and press **Play**.

## 📸 Screenshots

_Add screenshots or a gameplay GIF to showcase the game._

<!-- Example:
![Gameplay](Screenshots/gameplay.png)
-->

## 📦 Download

Check the [GitHub Releases](https://github.com/fujimaru18/Lua-Lander/releases) page for available builds.

If no release is available yet, clone the repository and run the project in Unity.

## 🙏 Credits

This project was developed for learning and practice, inspired by the Lunar Lander game concept.

Third-party assets and learning resources should be credited to their respective creators.

## 👨‍💻 Author

**GitHub:** [@fujimaru18](https://github.com/fujimaru18)

**Repository:** [Lua Lander](https://github.com/fujimaru18/Lua-Lander)

---

⭐ If you find this project interesting, feel free to explore the source code!

# 🎲 Ludo Game — Unity

A fully featured **Ludo board game** built in Unity, supporting **4 players** (Red, Blue, Green, Yellow) with smooth dice rolling animations, turn-based gameplay, and polished UI. Designed to replicate the classic Ludo experience on desktop.

---

## 🎬 Demo Video

[![Watch the Demo](https://img.shields.io/badge/▶%20Watch%20Demo-Google%20Drive-blue?style=for-the-badge&logo=google-drive)](https://drive.google.com/file/d/1BiujNRXfEyqjMNYndfnq-MMtVsk96zFV/view?usp=sharing)

> Click the badge above to watch a full gameplay demonstration.

---

## 📸 Screenshots

| Gameplay View |
|---|
| ![Ludo Game Screenshot](58da5b3d-e4ed-453a-b9f7-5aac4147d3f1.png) |

---

## 🕹️ Features

- 🎲 **Animated Dice Rolling** — Realistic 3D dice roll with physics-based animation
- 👥 **4-Player Support** — Red, Blue, Green, and Yellow players
- 🏠 **Home Base System** — Each player has a dedicated home zone with proper piece spawning
- 🛣️ **Path Navigation** — Accurate Ludo path logic including safe zones and home columns
- 🏆 **Win Detection** — Detects when all 4 pieces of a player reach the center
- 🎨 **Clean UI** — Turn indicators, player panels, and in-game HUD
- 🔁 **Turn Management** — Automatic turn switching with six-roll bonus handling

---

## 🧱 Project Structure

```
Ludo Game/
├── Assets/
│   ├── Animations/         # Dice and piece animations
│   ├── Assets UIs/         # UI sprites and textures
│   ├── Dice Assets/        # 3D dice mesh and materials
│   ├── Prefabs/            # Player pieces and board prefabs
│   ├── Scenes/             # Game scenes
│   ├── Scripts/
│   │   ├── GameManager.cs              # Core game loop & turn management
│   │   ├── RollingDice.cs              # Dice roll logic & animation
│   │   ├── PathPoint.cs                # Board path node system
│   │   ├── PathObjects.cs              # Path container references
│   │   ├── UIManager.cs                # UI updates and player panels
│   │   ├── Ludo Homes/
│   │   │   ├── LudoHome.cs             # Base home class
│   │   │   ├── LudoHomeGameObjectHolder.cs  # Home piece slot management
│   │   │   ├── RedHome.cs              # Red player home
│   │   │   ├── BlueHome.cs             # Blue player home
│   │   │   ├── GreenHome.cs            # Green player home
│   │   │   └── YellowHome.cs           # Yellow player home
│   │   └── Player Scripts/
│   │       ├── PlayerPieces.cs         # Base piece movement logic
│   │       ├── RedPlayerPieces.cs      # Red piece controller
│   │       ├── BluePlayerPieces.cs     # Blue piece controller
│   │       ├── GreenPlayerPieces.cs    # Green piece controller
│   │       └── YellowPlayerPieces.cs   # Yellow piece controller
│   ├── TextMesh Pro/       # Font & text rendering assets
│   └── Textures/           # Board and UI textures
├── Packages/               # Unity package dependencies
└── ProjectSettings/        # Unity project configuration
```

---

## 🚀 Getting Started

### Prerequisites

- **Unity** `2021.3 LTS` or later
- **TextMeshPro** package (included via Package Manager)

### Installation

1. **Clone the repository:**
   ```bash
   git clone https://github.com/mhuzaifabilal01-byte/Ludo-Game.git
   ```

2. **Open in Unity Hub:**
   - Launch **Unity Hub**
   - Click **"Open"** → select the cloned `Ludo Game` folder

3. **Open the Scene:**
   - In the Project window, navigate to `Assets/Scenes/`
   - Double-click the main scene to open it

4. **Press Play** to start the game!

---

## 🎮 How to Play

1. **Roll the Dice** — Click the dice button on your turn to roll
2. **Move a Piece** — Click one of your highlighted pieces to move it by the rolled number
3. **Enter the Board** — A piece can only leave home on rolling a **6**
4. **Capture Opponents** — Land on an opponent's piece to send it back home
5. **Reach the Center** — Be the first to bring all 4 pieces to the center to **WIN!**

### 🎯 Special Rules
- Rolling a **6** grants an extra turn
- **Safe zones** (star tiles) protect pieces from capture
- A piece must travel the full path before entering the home column

---

## 🛠️ Technical Details

| Property        | Value                     |
|-----------------|---------------------------|
| Engine          | Unity                     |
| Language        | C#                        |
| Render Pipeline | Built-in Render Pipeline  |
| Platform        | PC (Windows/Mac/Linux)    |
| Players         | 4 (local multiplayer)     |

---

## 📁 Key Scripts Overview

| Script | Description |
|--------|-------------|
| `GameManager.cs` | Controls turn order, game state, and win conditions |
| `RollingDice.cs` | Handles dice animation, random number generation, and turn triggers |
| `PathPoint.cs` | Defines each tile on the board and manages piece occupancy |
| `PlayerPieces.cs` | Base class for all player piece movement and capture logic |
| `UIManager.cs` | Manages all HUD elements and player UI panels |
| `LudoHome.cs` | Controls each player's home base logic |

---

## 👨‍💻 Author

**Muhammad Huzaifa Bilal**

- GitHub: [@mhuzaifabilal01-byte](https://github.com/mhuzaifabilal01-byte)

---

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).

---

<p align="center">
  Made with ❤️ using Unity | Roll the dice and conquer the board! 🎲
</p>

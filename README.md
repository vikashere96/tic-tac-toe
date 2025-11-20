# 🎮 Tic Tac Toe - Modern Mobile Game

A beautiful, modern Tic Tac Toe game built with Unity 2022.3 featuring glassmorphism UI, smooth animations, and AI opponent.

## ✨ Features

- 🎨 **Modern UI Design** - Glassmorphism effects with smooth animations
- 🤖 **AI Opponent** - Three difficulty levels (Easy, Medium, Hard)
- 👥 **Multiplayer** - Play with friends on the same device
- 🎵 **Sound & Music** - Complete audio system with background music
- 📊 **Score Tracking** - Keep track of wins, losses, and draws
- 📱 **Mobile Optimized** - Touch controls and responsive design
- ⚙️ **Settings** - Customizable sound, music, particles, and haptics
- ✨ **Smooth Animations** - 60 FPS animations with DOTween

## 🎯 Game Modes

### Two Player Mode
- Play with a friend on the same device
- Take turns placing X and O
- First to get 3 in a row wins!

### VS AI Mode
- **Easy**: Random moves, perfect for beginners
- **Medium**: Balanced challenge with strategic moves
- **Hard**: Expert AI that's very difficult to beat

## 📱 Screenshots

### Main Menu
![Main Menu](Screenshots/main-menu.png)

### Game Mode Selection
![Mode Selection](Screenshots/mode-selection.png)

### Gameplay
![Gameplay](Screenshots/gameplay.png)

### Settings
![Settings](Screenshots/settings.png)

### Game Over
![Game Over](Screenshots/game-over.png)

## 🛠️ Built With

- **Unity 2022.3 LTS** - Game engine
- **UI Toolkit** - Modern UI system
- **DOTween** - Smooth animations
- **C#** - Game logic

## 🎨 Design Features

- **Color Scheme**: 
  - Player X: Blue (#64C8FF)
  - Player O: Pink (#FF6496)
  - Background: Dark blue gradient
  
- **Animations**:
  - Smooth panel transitions (300ms)
  - Cell bounce effects on click
  - Win celebration with pulsing cells
  - Game over panel zoom-in

- **UI Elements**:
  - iOS-style toggle switches
  - Glassmorphism panels
  - Rounded corners and smooth shadows
  - Touch-friendly buttons

## 🚀 Getting Started

### Prerequisites
- Unity 2022.3 LTS or later
- DOTween (Free from Asset Store or Package Manager)

### Installation

1. Clone the repository:
```bash
git clone https://github.com/vikashere96/tic-tac-toe.git
```

2. Open the project in Unity 2022.3 or later

3. Install DOTween:
   - Window > Package Manager
   - Add package from git URL: `https://github.com/Demigiant/dotween.git`

4. Open MainMenu scene from `Assets/Scenes/MainMenu.unity`

5. Press Play!

## 📂 Project Structure

```
Assets/
├── Scenes/
│   ├── MainMenu.unity      # Main menu scene
│   └── GameScene.unity     # Game board scene
├── Scripts/
│   ├── UIToolkitMenuController.cs
│   ├── UIToolkitGameController.cs
│   ├── GameSettings.cs
│   ├── AIPlayer.cs
│   └── ...
├── UI/
│   ├── MainMenu.uxml       # Main menu layout
│   ├── MainMenu.uss        # Main menu styles
│   ├── GameBoard.uxml      # Game board layout
│   └── GameBoard.uss       # Game board styles
└── Sounds/                 # Audio files (add your own)
```

## 🎵 Adding Audio

1. Import your audio files to `Assets/Sounds/` or `Assets/Resources/Sounds/`
2. Assign them in the Inspector:
   - **UIToolkitMenuController**: Click sound
   - **UIToolkitGameController**: Click, Win, Draw, Background Music

## 📱 Building for Mobile

### Android
1. File > Build Settings
2. Switch Platform to Android
3. Player Settings:
   - Minimum API Level: 22 (Android 5.1)
   - Target API Level: Automatic
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64
4. Build and Run

### iOS
1. File > Build Settings
2. Switch Platform to iOS
3. Player Settings:
   - Target iOS Version: 12.0
   - Architecture: ARM64
4. Build and open in Xcode

## 🎮 How to Play

1. Launch the game
2. Choose game mode (Multiplayer or VS AI)
3. If VS AI, select difficulty
4. Tap cells to place your mark
5. Get 3 in a row to win!
6. Use settings to customize audio and effects

## 🤝 Contributing

Contributions are welcome! Feel free to:
- Report bugs
- Suggest new features
- Submit pull requests

## 📄 License

This project is open source and available under the MIT License.

## 👤 Author

**Vikas**
- GitHub: [@vikashere96](https://github.com/vikashere96)

## 🙏 Acknowledgments

- DOTween for smooth animations
- Unity UI Toolkit for modern UI
- Free sound effects from various sources

## 📸 Adding Screenshots

To add screenshots to this README:

1. Create a `Screenshots` folder in the root directory
2. Take screenshots of:
   - Main menu
   - Mode selection
   - Gameplay
   - Settings panel
   - Game over screen
3. Save them as PNG files with descriptive names
4. The README will automatically display them!

---

Made with ❤️ using Unity

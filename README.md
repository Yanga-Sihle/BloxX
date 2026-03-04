Blox Battle – Strategy Block Removal Game

Overview
Blox Battle is a turn-based strategy game developed with Xamarin.Forms and C#. Players compete against the computer to remove the last block from three rows, with multiple difficulty levels, sound effects, and a cosmic leaderboard.

Features

Gameplay
3 Rows of Blocks: Starting with 3, 4, and 5 blocks respectively
Turn-Based Strategy: Player and computer alternate removing blocks
Last Block Wins: Remove the final block to claim victory
Difficulty Levels: Easy (30s), Intermediate (20s), Difficult (10s)

Competitive Elements
Cosmic Leaderboard: Tracks fastest players and best times
Score Tracking: Persistent win/loss records
Timer System: Countdown adds pressure and strategy

User Experience
Galactic Theme: Deep blues, purples, and neon accents
Animations: Smooth block selections and removals
Sound Effects: Click, block select, win/lose sounds with haptic feedback
Tutorial System: First-time player guidance

Technical Implementation
Xamarin.Forms: Cross-platform (Android and iOS)
C# and XAML: Clean separation of UI and logic
Local Storage: Persistent leaderboard using Application.Properties
Custom Animations: Entrance, selection, and removal effects

Technologies Used
Xamarin.Forms
C# / .NET Standard
XAML for UI design
Plugin.SimpleAudioPlayer for sound
Xamarin.Essentials for vibration
Custom ResourceDictionary for theming

How to Play
1. Enter your warrior name
2. Select difficulty (affects timer)
3. On your turn, select blocks from ONE row
4. Click REMOVE to confirm your move
5. Computer automatically takes its turn
6. First to take the last block wins!

Project Structure
BloxX/
  BloxX.sln                    Solution file
  MainPage.xaml                 Home screen
  GamePage.xaml                  Main gameplay screen
  LeaderboardPage.xaml           Leaderboard screen
  SettingsPage.xaml              Settings screen
  TutorialPage.xaml              Tutorial screen
  SoundService.cs                Sound management
  LeaderboardService.cs          Leaderboard persistence
  Assets/                        Sound files and resources

Screenshots
<img width="900" height="925" alt="image" src="https://github.com/user-attachments/assets/7e3ec7d5-744c-44f6-b5ee-571b82dff9d4" />

<img width="900" height="996" alt="image" src="https://github.com/user-attachments/assets/cf7483ea-1a25-4656-a850-055d3ef9076b" />
<img width="623" height="1350" alt="image" src="https://github.com/user-attachments/assets/b9bdd76f-eb7a-49ba-8907-71557d5baeee" />


Educational Value
This project demonstrates:
Mobile game development with Xamarin
Complex game logic implementation
State management and turn-based systems
Custom UI/UX design with animations
Data persistence and leaderboard systems
Sound integration and haptic feedback

Getting Started

Prerequisites
Visual Studio 2022 with Xamarin workload
.NET Standard 2.0 or higher
Android SDK / iOS SDK (for mobile deployment)

Installation
1. Clone the repository
2. Open BloxX.sln in Visual Studio
3. Restore NuGet packages
4. Build and run on emulator or device

Future Improvements
Multiplayer support
More block themes
Online leaderboard
Achievement system

Author
Yanga Letseng - Information Systems Graduate
Macheal Zukisile - Information Systems Graduate

GitHub: github.com/Yanga-Sihle
LinkedIn: linkedin.com/in/yanga-letseng-4388a8386

Acknowledgments
University of Fort Hare - Information Systems Department
Xamarin Community
Open-source sound libraries


This project is for educational purposes as part of my Information Systems degree.

Made with C# and Xamarin

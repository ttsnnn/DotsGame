# DotsGame

A two-player networked implementation of the classic Dots game, built with C# and Windows Forms. Players take turns placing dots on a grid, forming closed polygons around their opponent's dots to capture them and earn points.

The project was developed as Laboratory Work No. 2 for the Computer Networks course.

## Features

- TCP multiplayer using a client–server architecture
- Turn-based gameplay with synchronized moves and player statistics
- Closed polygon detection and opponent dot capture
- Normal Game and Tournament modes
- Four board levels: 10×10, 15×15, 20×20, and 25×25
- Player statistics and an in-game event log
- Configurable server IP address and port

## Tech Stack

- C# and .NET Framework
- Windows Forms — graphical user interface
- System.Drawing — rendering the board, dots, and polygons
- System.Net.Sockets — TCP communication
- System.Threading — background network message handling
- Visual Studio

## How to Play

Players take turns placing dots at grid intersections. Dots of the same player can form a closed polygon using horizontal, vertical, and diagonal connections. Each opponent's dot captured inside a polygon earns 10 points.

### Normal Game

The game ends when a player reaches 100 points or the board is full. If the board is full, the player with the higher score wins.

### Tournament Mode

The host can start a tournament. The tournament target is 200 points, and wins are recorded in the player statistics table. Players can return to Normal Game mode after the tournament.

## Network Setup

1. Open the solution in Visual Studio and run the application on both devices.
2. On the host device, enter the IP address and port, save the settings, and select **Create Server**.
3. On the second device, enter the host's IP address and the same port, save the settings, and select **Join as Client**.
4. The host makes the first move. Players then take turns placing dots.

The host controls the board level and tournament mode. Both players receive synchronized game updates over TCP.

## Game Logic

- **Depth-First Search (DFS):** finds simple cycles formed by a player's dots.
- **Cycle normalization:** removes duplicate representations of the same cycle.
- **Ray Casting:** determines whether an opponent's dot lies inside a polygon.
- **Game state synchronization:** exchanges moves, turn information, game state, and player statistics between the host and client.

## Player Statistics

The statistics table displays:

| Metric | Description |
| --- | --- |
| Score | Points earned by capturing opponent dots |
| Steps | Number of dots placed during the round |
| Distance | Cumulative movement value, incremented by one per move |
| Normal Wins | Number of normal games won |
| Tournament Wins | Number of tournaments won |
| Level | Current board level |

## Testing

The application was tested on two devices connected over a network. Testing covered:

- Server creation and client connection
- Turn exchange and dot placement
- Polygon formation and scoring
- Normal game completion and win statistics
- Tournament mode
- Board level changes
- Synchronization of player statistics

## Academic Context

- **Course:** Computer Networks
- **Assignment:** Laboratory Work No. 2 — Dots
- **University:** Oles Honchar Dnipro National University
- **Year:** 2025

# Retro Pong Clone

A classic arcade game reborn! This is a complete mini-clone of Pong, created from scratch in the Unity Engine. This project serves as a comprehensive example of a simple game loop, including player input, basic AI, UI management, and a multi-scene setup.

## ► Play the Game!

You can play the final version of the game directly in your browser on itch.io:

**[Play Retro Pong Clone on itch.io!](https://kaustuvmohapatra.itch.io/retro-pong-clone)**

## Features

*   **Classic Pong Gameplay**: Smooth, physics-based paddle and ball movement.
*   **Simple AI Opponent**: A reactive AI that tracks the ball's position.
*   **Difficulty Selection**: A main menu with Easy, Medium, and Hard modes that adjust the AI's speed.
*   **UI System**: On-screen scoring and a difficulty display.
*   **Complete Game Loop**: A main menu, the core game, and a scoring system that resets the round.
*   **WebGL Build**: Published and playable directly in a web browser.

## Project Structure & Technology

This game was built using **Unity** and written in **C#**.

The repository is structured for a standard Unity project and is configured with:
*   `.gitignore`: A robust Unity-specific gitignore file to exclude unnecessary library files, logs, and temporary files.
*   `.gitattributes`: Configured to use **Git LFS (Large File Storage)** for handling binary assets like fonts and images, keeping the core repository lightweight.

Key scripts and their roles:
*   `GameManager.cs`: A singleton that manages the game state, score, and UI updates.
*   `BallController.cs`: Controls the ball's movement, collision detection, and reset logic.
*   `PlayerPaddle.cs`: Handles player input to move the left paddle.
*   `AIPaddle.cs`: A simple AI script that moves the right paddle based on the ball's Y-position.
*   `MenuController.cs`: Manages the main menu UI, difficulty selection using `PlayerPrefs`, and scene loading.

## How to Run This Project Locally

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/KaustuvMohapatra/RetroPongClone.git
    ```
2.  **Ensure Git LFS is installed:**
    *   If you don't have it, download and install it from [git-lfs.github.com](https://git-lfs.github.com/).
    *   Run `git lfs install` once to set it up.
3.  **Open the project in Unity Hub:**
    *   Open Unity Hub.
    *   Click "Open" > "Add project from disk".
    *   Navigate to the cloned repository folder and select it.
    *   The project should open in the Unity Editor.

## Development Journey

This project was created as a step-by-step learning exercise to demonstrate the fundamentals of game development in Unity. The entire process, from initial setup to the final WebGL build, was guided with the assistance of a generative AI.

Key learning points included:
*   Setting up a 2D physics environment.
*   Handling player input with Unity's Input Manager.
*   Scripting basic AI behavior.
*   Building a multi-scene architecture with a main menu.
*   Using `PlayerPrefs` to pass data between scenes.
*   Configuring and publishing a WebGL build to itch.io.
*   Properly setting up a Unity project for version control with Git.

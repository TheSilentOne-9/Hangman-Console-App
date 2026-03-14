# Hangman-Console-App
Hangman Console App: A ground-up remake of one of my very first coding projects, now updated with clean code and modern C# practices.

## 📌 Overview
This is a text-based, console application remake of the classic Hangman game, themed around popular movie titles. Originally created as an early amateur project, it has been entirely rewritten from the ground up to demonstrate modern C# programming principles, clean code, and efficient data structures.

## 🚀 Features
* **Classic Gameplay:** Guess the hidden movie titles letter by letter.
* **Lives System:** Players start with 10 lives, adding a fail-state and challenge to the game.
* **Smart Input Handling:** Built-in protection against invalid inputs, multiple characters, and duplicate letter guesses.
* **Dynamic UI:** Real-time console updates showing remaining lives, previous guesses, and the current state of the hidden word.
* **Continuous Loop:** Option to instantly replay upon winning or losing without restarting the application.

## 🧠 Technical Highlights
As a refactoring project, several core engineering improvements were made to the original codebase:
* **Optimized Lookups:** Replaced basic arrays with `HashSet<char>` for tracking guessed letters, ensuring `O(1)` time complexity and automatic duplicate prevention.
* **RNG Safety:** Implemented a `static readonly Random` instance at the class level to prevent seed duplication and ensure true randomness during rapid loop execution.
* **Algorithmic Efficiency:** Streamlined the core guessing logic from complex nested `IndexOf` loops into a clean, single-pass character matching algorithm.

## 💻 Installation & Usage

1. Clone the repository to your local machine:
   `git clone https://github.com/yourusername/hangman-console-app.git`
2. Open the `.sln` (Solution) file using Visual Studio.
3. Press `F5` or click the **Start** button to run the game.


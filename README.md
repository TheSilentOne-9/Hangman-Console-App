# Hangman-Console-App
Hangman Console App: A text-based game developed with clean code and modern C# practices.

## 📌 Overview
This is a text-based console application of the classic Hangman game, themed around popular movie titles. The project is built to demonstrate modern C# programming principles, clean code architecture, and efficient data structures.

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

1. Clone the repository to your local machine.
2. Open the `.sln` file using Visual Studio.
3. Press `F5` to run the game.


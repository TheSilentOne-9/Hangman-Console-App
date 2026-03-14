using System;
using System.Collections.Generic;

namespace hangman
{
    class Program
    {
        static readonly Random rnd = new Random();

        static void Main(string[] args)
        {
            string[] words = { "interstellar", "fury", "inception", "avengers", "drive",
                               "zootopia", "prisoners", "annihilation", "vanhelsing", "avatar",
                               "ironman", "braveheart", "gladiator", "thegodfather", "scarface",
                               "harrypotter", "mazerunner", "draculauntold", "cars", "toystory",
                               "ghostbusters", "hungergames" };

            bool again = true;

            do
            {
                // Selecting a random word
                string word = words[rnd.Next(words.Length)];

                // Initializing an array of underscores matching the word's length
                char[] wordForGame = new string('_', word.Length).ToCharArray();

                // Using a HashSet to keep track of entered characters
                HashSet<char> enteredChars = new HashSet<char>();
                int correctGuesses = 0;

                // Setting the initial lives to 10
                int lives = 10;

                // The loop continues as long as the word is not fully guessed AND the player has lives left
                do
                {
                    Console.WriteLine("\n" + new string(wordForGame));
                    Console.WriteLine($"Lives remaining: {lives}"); // Displaying remaining lives
                    Console.Write("Enter your guess: ");

                    string input = Console.ReadLine();

                    // Ensuring the input is a single letter
                    if (!string.IsNullOrEmpty(input) && input.Length == 1)
                    {
                        char guess = input[0];

                        // Checking if the letter has already been guessed
                        if (enteredChars.Add(guess))
                        {
                            if (word.Contains(guess))
                            {
                                // Revealing the matched letters in the hidden word
                                for (int i = 0; i < word.Length; i++)
                                {
                                    if (word[i] == guess)
                                    {
                                        wordForGame[i] = guess;
                                        correctGuesses++;
                                    }
                                }
                            }
                            else
                            {
                                // Decrementing lives for an incorrect guess
                                lives--;
                                Console.WriteLine("Incorrect guess!");
                            }

                            // Checking the win condition (all letters revealed)
                            if (correctGuesses == word.Length)
                            {
                                Console.WriteLine("\n" + word + "     Congratulations! You won!");
                                break;
                            }

                            // Checking the lose condition (out of lives)
                            if (lives == 0)
                            {
                                Console.WriteLine($"\nGame Over! The word was: {word}");
                                break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("You've already entered this character. Please try another one.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a single letter.");
                    }

                } while (correctGuesses != word.Length && lives > 0);

                Console.WriteLine("\nPlay again? (1 to play again, another key to exit..)");
                string choice = Console.ReadLine();
                if (choice != "1")
                {
                    again = false;
                }

            } while (again);
        }
    }
}
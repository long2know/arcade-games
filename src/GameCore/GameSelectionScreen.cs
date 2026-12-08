using System;
using System.Collections.Generic;
using GamePortal.Graphics;
using GamePortal.Input;

namespace GamePortal.GameCore
{
    /// <summary>
    /// Handles game selection screen and menu
    /// </summary>
    public class GameSelectionScreen
    {
        private List<string> _availableGames;
        private int _selectedGameIndex;
        private bool _isMenuActive;

        public GameSelectionScreen()
        {
            _availableGames = new List<string> 
            { 
                "Galaga", 
                "Space Invaders", 
                "Arkanoid",
                "Pac-Man",
                "Donkey Kong"
            };
            _selectedGameIndex = 0;
            _isMenuActive = true;
        }

        public void Update()
        {
            // In a real implementation, this would handle input for navigation
            // For now, we'll just simulate game selection after a delay
        }

        public void Render(Renderer renderer)
        {
            // Simple menu rendering - in a real implementation this would use actual graphics
            Console.WriteLine("=== ARCADE GAME SELECTION ===");
            Console.WriteLine("Use arrow keys to navigate, ENTER to select:");
            Console.WriteLine();
            
            for (int i = 0; i < _availableGames.Count; i++)
            {
                if (i == _selectedGameIndex)
                {
                    Console.WriteLine($"> {_availableGames[i]} <");
                }
                else
                {
                    Console.WriteLine($"  {_availableGames[i]}");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Press ESC to exit");
        }

        public void HandleInput(InputManager inputManager)
        {
            // Handle input for menu navigation
            if (inputManager.IsKeyPressed("Up") && _selectedGameIndex > 0)
            {
                _selectedGameIndex--;
            }
            else if (inputManager.IsKeyPressed("Down") && _selectedGameIndex < _availableGames.Count - 1)
            {
                _selectedGameIndex++;
            }
            else if (inputManager.IsKeyPressed("Enter"))
            {
                _isMenuActive = false; // Select game and exit menu
            }
        }

        public string SelectedGame => _availableGames[_selectedGameIndex];
        public bool IsMenuActive => _isMenuActive;
    }
}
using System;
using System.Collections.Generic;
using GamePortal.Graphics;
using GamePortal.Assets;
using GamePortal.Input;
using GamePortal.Audio;
using GamePortal.Physics;

namespace GamePortal.GameCore
{
    /// <summary>
    /// Manages multiple games and game selection
    /// </summary>
    public class GameManager
    {
        private Dictionary<string, Func<GameEngine>> _gameFactories;
        private GameEngine _currentGame;
        private GameState _currentGameState;
        private string _selectedGame;
        private bool _isInitialized;

        public GameManager()
        {
            _gameFactories = new Dictionary<string, Func<GameEngine>>();
            _currentGameState = GameState.Menu;
            _isInitialized = false;
            InitializeGameFactories();
        }

        private void InitializeGameFactories()
        {
            // Register available games with obfuscated names
            _gameFactories["game1"] = () => new ArcadeGameEngine(); // Will implement this
            _gameFactories["game2"] = () => new StrategicGameEngine(); // Will implement this
            _gameFactories["game3"] = () => new TacticalGameEngine(); // Will implement this
        }

        public void Initialize()
        {
            if (_isInitialized) return;
            
            // Initialize core systems
            _currentGameState = GameState.Menu;
            _isInitialized = true;
        }

        public void SelectGame(string gameName)
        {
            if (_gameFactories.ContainsKey(gameName))
            {
                _selectedGame = gameName;
                _currentGameState = GameState.Playing;
            }
        }

        public void StartGame()
        {
            if (string.IsNullOrEmpty(_selectedGame)) return;
            
            if (_gameFactories.TryGetValue(_selectedGame, out var factory))
            {
                _currentGame = factory();
                _currentGame.Initialize();
                _currentGame.Start();
            }
        }

        public void Update()
        {
            if (_currentGame != null && _currentGameState == GameState.Playing)
            {
                _currentGame.Update();
            }
        }

        public void Render(Renderer renderer)
        {
            if (_currentGame != null)
            {
                _currentGame.Render(renderer);
            }
        }

        public void HandleInput(InputManager inputManager)
        {
            if (_currentGame != null)
            {
                _currentGame.HandleInput(inputManager);
            }
        }

        public GameState CurrentGameState => _currentGameState;
        public string SelectedGame => _selectedGame;
    }
}
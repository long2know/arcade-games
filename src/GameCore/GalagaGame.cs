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
    /// Galaga-style arcade game implementation
    /// </summary>
    public class GalagaGame
    {
        private GameEngine _gameEngine;
        private PlayerShip _playerShip;
        private List<Enemy> _enemies;
        private List<Bullet> _bullets;
        private int _score;
        private int _level;
        private bool _gameOver;
        private bool _levelComplete;
        private GameState _currentGameState;
        private int _lives;
        private Random _random;
        private int _waveIndex;
        private int _waveEnemyCount;
        private int _enemiesKilled;
        private int _totalEnemies;
        private float _enemySpeed;
        private float _bulletSpeed;
        private int _waveTimer;
        private const int WAVE_DELAY = 1000; // milliseconds between waves
        private const int MAX_WAVES = 5;
        private const int ENEMIES_PER_WAVE = 10;
        private const int ENEMY_ROWS = 5;
        private const int ENEMY_COLS = 8;
        private int _lastWaveTime;
        private bool _waveInProgress;
        private bool _gameStarted;
        
        public GalagaGame()
        {
            _gameEngine = new GameEngine();
            _enemies = new List<Enemy>();
            _bullets = new List<Bullet>();
            _score = 0;
            _level = 1;
            _gameOver = false;
            _levelComplete = false;
            _currentGameState = GameState.Menu;
            _lives = 3;
            _random = new Random();
            _waveIndex = 0;
            _waveEnemyCount = 0;
            _enemiesKilled = 0;
            _totalEnemies = 0;
            _enemySpeed = 1.0f;
            _bulletSpeed = 5.0f;
            _waveTimer = 0;
            _lastWaveTime = 0;
            _waveInProgress = false;
            _gameStarted = false;
        }
        
        public void Initialize()
        {
            _gameEngine.Initialize();
            _currentGameState = GameState.Gameplay;
            _gameStarted = true;
            StartNewLevel();
        }
        
        public void Start()
        {
            _gameEngine.Start();
        }
        
        public void Stop()
        {
            _gameEngine.Stop();
        }
        
        public void SetGameState(GameState state)
        {
            _gameEngine.SetGameState(state);
        }
        
        public void Update()
        {
            if (!_gameStarted || _gameOver)
                return;
                
            if (_currentGameState == GameState.Gameplay)
            {
                UpdateGameplay();
            }
        }
        
        private void UpdateGameplay()
        {
            // Update player ship
            if (_playerShip != null)
            {
                _playerShip.Update();
            }
            
            // Update enemies
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                _enemies[i].Update();
            }
            
            // Update bullets
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                _bullets[i].Update();
            }
            
            // Handle enemy waves
            HandleEnemyWaves();
            
            // Handle collisions
            CheckCollisions();
        }
        
        private void HandleEnemyWaves()
        {
            if (!_waveInProgress && _enemiesKilled >= _totalEnemies)
            {
                // Start next wave if available
                if (_waveIndex < MAX_WAVES)
                {
                    StartNextWave();
                }
                else
                {
                    // Level complete
                    _levelComplete = true;
                    _currentGameState = GameState.Pause;
                }
            }
        }
        
        private void StartNextWave()
        {
            _waveInProgress = true;
            _waveEnemyCount = ENEMIES_PER_WAVE;
            _totalEnemies = _waveEnemyCount;
            _enemiesKilled = 0;
            _waveIndex++;
            
            // Create enemies in a formation
            CreateWaveFormation();
        }
        
        private void CreateWaveFormation()
        {
            int startX = 100;
            int startY = 50;
            int spacingX = 60;
            int spacingY = 50;
            int rows = ENEMY_ROWS;
            int cols = ENEMY_COLS;
            
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (_enemies.Count < _waveEnemyCount)
                    {
                        int x = startX + col * spacingX;
                        int y = startY + row * spacingY;
                        _enemies.Add(new Enemy(x, y, _enemySpeed));
                    }
                }
            }
        }
        
        private void CheckCollisions()
        {
            // Player bullets hitting enemies
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                var bullet = _bullets[i];
                if (bullet.IsPlayerBullet)
                {
                    for (int j = _enemies.Count - 1; j >= 0; j--)
                    {
                        var enemy = _enemies[j];
                        if (IsColliding(bullet, enemy))
                        {
                            // Remove bullet and enemy
                            _bullets.RemoveAt(i);
                            _enemies.RemoveAt(j);
                            _score += 100; // Points for killing enemy
                            _enemiesKilled++;
                            break;
                        }
                    }
                }
            }
            
            // Enemy bullets hitting player
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                var bullet = _bullets[i];
                if (!bullet.IsPlayerBullet)
                {
                    if (_playerShip != null && IsColliding(bullet, _playerShip))
                    {
                        // Remove bullet and handle player hit
                        _bullets.RemoveAt(i);
                        _lives--;
                        if (_lives <= 0)
                        {
                            _gameOver = true;
                            _currentGameState = GameState.GameOver;
                        }
                        break;
                    }
                }
            }
            
            // Enemies hitting player
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _enemies[i];
                if (_playerShip != null && IsColliding(enemy, _playerShip))
                {
                    // Handle player hit by enemy
                    _enemies.RemoveAt(i);
                    _lives--;
                    if (_lives <= 0)
                    {
                        _gameOver = true;
                        _currentGameState = GameState.GameOver;
                    }
                    break;
                }
            }
        }
        
        private bool IsColliding(GameEntity entity1, GameEntity entity2)
        {
            // Simple AABB collision detection
            return entity1.X < entity2.X + entity2.Width &&
                   entity1.X + entity1.Width > entity2.X &&
                   entity1.Y < entity2.Y + entity2.Height &&
                   entity1.Y + entity1.Height > entity2.Y;
        }
        
        private void StartNewLevel()
        {
            _waveIndex = 0;
            _totalEnemies = 0;
            _enemiesKilled = 0;
            _enemies.Clear();
            _bullets.Clear();
            _enemySpeed = 1.0f + (_level - 1) * 0.2f; // Increase speed each level
            _waveInProgress = false;
            StartNextWave();
        }
        
        public void FireBullet()
        {
            if (_playerShip != null)
            {
                _bullets.Add(new Bullet(_playerShip.X + _playerShip.Width / 2, _playerShip.Y, _bulletSpeed, true));
            }
        }
    }
}
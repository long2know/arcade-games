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
    /// Galaga-style arcade game engine implementation
    /// </summary>
    public class GalagaGameEngine : GameEngine
    {
        private PlayerShip _playerShip;
        private List<Enemy> _enemies;
        private List<Bullet> _bullets;
        private int _score;
        private int _level;
        private bool _gameOver;
        private bool _levelComplete;
        private Random _random;
        private int _waveIndex;
        private int _waveEnemyCount;
        private int _enemiesKilled;
        private int _totalEnemies;
        private float _enemySpeed;
        private float _bulletSpeed;
        private bool _gameStarted;

        public GalagaGameEngine()
        {
            _enemies = new List<Enemy>();
            _bullets = new List<Bullet>();
            _score = 0;
            _level = 1;
            _gameOver = false;
            _levelComplete = false;
            _random = new Random();
            _waveIndex = 0;
            _waveEnemyCount = 0;
            _enemiesKilled = 0;
            _totalEnemies = 0;
            _enemySpeed = 1.0f;
            _bulletSpeed = 5.0f;
            _gameStarted = false;
        }
        
        public override void Initialize()
        {
            base.Initialize();
            _gameStarted = true;
            StartNewLevel();
        }
        
        public override void Update()
        {
            if (!_gameStarted || _gameOver)
                return;
                
            base.Update();
            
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
        }
        
        private void StartNewLevel()
        {
            _waveIndex = 0;
            _totalEnemies = 0;
            _enemiesKilled = 0;
            _enemies.Clear();
            _bullets.Clear();
            _enemySpeed = 1.0f + (_level - 1) * 0.2f; // Increase speed each level
            CreateWaveFormation();
        }
        
        private void CreateWaveFormation()
        {
            int startX = 100;
            int startY = 50;
            int spacingX = 60;
            int spacingY = 50;
            int rows = 5;
            int cols = 8;
            
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (_enemies.Count < 40) // Limit to 40 enemies for demo
                    {
                        int x = startX + col * spacingX;
                        int y = startY + row * spacingY;
                        _enemies.Add(new Enemy(x, y, _enemySpeed));
                    }
                }
            }
        }
    }
}
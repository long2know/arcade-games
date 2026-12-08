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
    public class GalagaGame : GameEngine
    {
        private readonly PlayerShip _playerShip = new(384, 550);
        private List<Enemy> _enemies;
        private List<Bullet> _bullets;
        private int _score;
        private int _level;
        private int _lives;
        private int _waveIndex;
        private float _enemySpeed;
        private float _bulletSpeed;
        private const int MAX_WAVES = 5;
        private const int ENEMIES_PER_WAVE = 10;
        private const int ENEMY_ROWS = 5;
        private const int ENEMY_COLS = 8;
        public int Score => _score;
        public int Lives => _lives;
        public int Level => _level;
        
        public GalagaGame()
        {
            _enemies = new List<Enemy>();
            _bullets = new List<Bullet>();
            _score = 0;
            _level = 1;
            _lives = 3;
            _waveIndex = 0;
            _enemySpeed = 1.0f;
            _bulletSpeed = 5.0f;
        }
        
        public override void Initialize()
        {
            base.Initialize();
            StartNewLevel();
        }
        
        public override void HandleInput(InputManager input)
        {
            _playerShip.HandleInput(input);
            if (input.IsKeyDown("Space")) FireBullet();
        }
        
        public override void Render(Renderer renderer)
        {
            renderer.ClearScreen();
            _playerShip.Render(renderer);
            foreach (var enemy in _enemies) enemy.Render(renderer);
            foreach (var bullet in _bullets) bullet.Render(renderer);
        }
        
        public override void Update()
        {
            if (GetCurrentGameState() == GameState.Playing)
            {
                UpdateGameplay();
            }
        }
        
        private void UpdateGameplay()
        {
            // Update player ship
            _playerShip.Update();
            
            // Update enemies
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _enemies[i];
                enemy.Update();
                if (!enemy.IsAlive()) _enemies.RemoveAt(i);
                else if (enemy.ReadyToFire)
                    _bullets.Add(new Bullet(enemy.X + enemy.Width / 2, enemy.Y + enemy.Height, _bulletSpeed, false));
            }
            
            // Update bullets
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                _bullets[i].Update();
                if (!_bullets[i].IsActive) _bullets.RemoveAt(i);
            }
            
            CheckCollisions();
            if (GetCurrentGameState() == GameState.Playing) HandleEnemyWaves();
        }
        
        private void HandleEnemyWaves()
        {
            if (_enemies.Count == 0)
            {
                // Start next wave if available
                if (_waveIndex < MAX_WAVES)
                {
                    StartNextWave();
                }
                else
                {
                    // Level complete
                    _level++;
                    StartNewLevel();
                }
            }
        }
        
        private void StartNextWave()
        {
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
                    if (_enemies.Count < ENEMIES_PER_WAVE)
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
                    if (IsColliding(bullet, _playerShip))
                    {
                        // Remove bullet and handle player hit
                        _bullets.RemoveAt(i);
                        HitPlayer();
                        break;
                    }
                }
            }
            
            // Enemies hitting player
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _enemies[i];
                if (IsColliding(enemy, _playerShip))
                {
                    // Handle player hit by enemy
                    _enemies.RemoveAt(i);
                    HitPlayer();
                    break;
                }
            }
        }
        
        private void HitPlayer()
        {
            if (_playerShip.IsInvulnerable()) return;
            _playerShip.TakeDamage();
            if (--_lives == 0) SetGameState(GameState.GameOver);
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
            _enemies.Clear();
            _bullets.Clear();
            _enemySpeed = 1.0f + (_level - 1) * 0.2f; // Increase speed each level
            StartNextWave();
        }
        
        public void FireBullet()
        {
            if (_playerShip.Fire())
            {
                _bullets.Add(new Bullet(_playerShip.X + _playerShip.Width / 2, _playerShip.Y, _bulletSpeed, true));
            }
        }
    }
}
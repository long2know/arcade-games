using System;
using GamePortal.Graphics;

namespace GamePortal.GameCore
{
    /// <summary>
    /// Enemy class for Galaga-style game
    /// </summary>
    public class Enemy : GameEntity
    {
        private float _speed;
        private int _moveDirection; // 1 for right, -1 for left
        private int _moveDownCounter;
        private const int MOVE_DOWN_INTERVAL = 30; // Move down every N frames
        private bool _isAlive;
        private int _fireTimer;
        private const int FIRE_INTERVAL = 120; // Fire every N frames
        private int _patternTimer;
        private const int PATTERN_CHANGE_INTERVAL = 60; // Change movement pattern every N frames
        private int _movePattern; // 0: straight, 1: zigzag, 2: wave

        public Enemy(float x, float y, float speed) : base(x, y)
        {
            Width = 32;
            Height = 32;
            _speed = speed;
            _moveDirection = 1; // Start moving right
            _moveDownCounter = 0;
            _isAlive = true;
            _fireTimer = 0;
            _patternTimer = 0;
            _movePattern = 0;
        }

        public override void Update()
        {
            // Update movement pattern
            _patternTimer++;
            if (_patternTimer >= PATTERN_CHANGE_INTERVAL)
            {
                _movePattern = (_movePattern + 1) % 3; // Cycle through patterns
                _patternTimer = 0;
            }

            // Apply movement pattern based on current pattern
            switch (_movePattern)
            {
                case 0: // Straight movement
                    X += _speed * _moveDirection;
                    break;
                case 1: // Zigzag movement
                    X += _speed * _moveDirection * 0.5f; // Slower horizontal movement
                    Y += _speed * 0.2f; // Slow vertical movement
                    break;
                case 2: // Wave movement
                    X += _speed * _moveDirection * 0.7f; // Medium horizontal movement
                    Y += MathF.Sin(X * 0.05f) * 2; // Wave pattern
                    break;
            }

            // Move down periodically
            _moveDownCounter++;
            if (_moveDownCounter >= MOVE_DOWN_INTERVAL)
            {
                Y += 10; // Move down
                _moveDownCounter = 0;
                _moveDirection *= -1; // Change direction
            }

            // Simple boundary check - bounce off sides
            if (X <= 0 || X >= 800 - Width)
            {
                _moveDirection *= -1; // Change direction when hitting edges
            }

            // Update firing
            _fireTimer++;
            if (_fireTimer >= FIRE_INTERVAL)
            {
                _fireTimer = 0;
            }

            // Check if enemy should be removed (off screen)
            if (Y > 600)
            {
                _isAlive = false;
            }
        }

        public override void Render(Renderer renderer)
        {
            // Simple rendering - in a real implementation this would draw the sprite
            // For now, we'll just use a simple rectangle to represent the enemy
            renderer.DrawRectangle((int)X, (int)Y, Width, Height, 0xFF0000); // Red enemy
        }

        public bool IsAlive()
        {
            return _isAlive;
        }

        public bool ReadyToFire => _fireTimer == 0;

        public void SetAlive(bool alive)
        {
            _isAlive = alive;
        }
    }
}
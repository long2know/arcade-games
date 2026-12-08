using System;
using GamePortal.Graphics;
using GamePortal.Input;

namespace GamePortal.GameCore
{
    /// <summary>
    /// Player ship class for Galaga-style game
    /// </summary>
    public class PlayerShip : GameEntity
    {
        private const int MOVE_SPEED = 5;
        private const int BULLET_SPEED = 7;
        private bool _isMovingLeft;
        private bool _isMovingRight;
        private bool _isMovingUp;
        private bool _isMovingDown;
        private int _fireCooldown;
        private const int FIRE_COOLDOWN_TIME = 10; // Frames between shots
        private int _invulnerableTime;
        private const int INVULNERABLE_TIME = 120; // Frames of invulnerability after hit

        public PlayerShip(float x, float y) : base(x, y)
        {
            Width = 32;
            Height = 32;
            _fireCooldown = 0;
            _invulnerableTime = 0;
        }

        public override void Update()
        {
            // Update invulnerability
            if (_invulnerableTime > 0)
            {
                _invulnerableTime--;
            }

            // Handle movement
            if (_isMovingLeft)
            {
                X -= MOVE_SPEED;
            }
            if (_isMovingRight)
            {
                X += MOVE_SPEED;
            }
            if (_isMovingUp)
            {
                Y -= MOVE_SPEED;
            }
            if (_isMovingDown)
            {
                Y += MOVE_SPEED;
            }

            // Boundary checking
            if (X < 0)
                X = 0;
            if (X > 800 - Width)
                X = 800 - Width;
            if (Y < 0)
                Y = 0;
            if (Y > 600 - Height)
                Y = 600 - Height;

            // Update fire cooldown
            if (_fireCooldown > 0)
            {
                _fireCooldown--;
            }
        }

        public override void Render(Renderer renderer)
        {
            // Simple rendering - in a real implementation this would draw the sprite
            // For now, we'll just use a simple rectangle to represent the ship
            renderer.DrawRectangle((int)X, (int)Y, Width, Height, 0x00FF00); // Green ship
        }

        public void MoveLeft()
        {
            _isMovingLeft = true;
        }

        public void MoveRight()
        {
            _isMovingRight = true;
        }

        public void MoveUp()
        {
            _isMovingUp = true;
        }

        public void MoveDown()
        {
            _isMovingDown = true;
        }

        public void StopMovingLeft()
        {
            _isMovingLeft = false;
        }

        public void StopMovingRight()
        {
            _isMovingRight = false;
        }

        public void StopMovingUp()
        {
            _isMovingUp = false;
        }

        public void StopMovingDown()
        {
            _isMovingDown = false;
        }

        public void HandleInput(InputManager input)
        {
            _isMovingLeft = input.IsKeyDown("ArrowLeft");
            _isMovingRight = input.IsKeyDown("ArrowRight");
            _isMovingUp = input.IsKeyDown("ArrowUp");
            _isMovingDown = input.IsKeyDown("ArrowDown");
        }

        public bool Fire()
        {
            if (_fireCooldown > 0) return false;
            _fireCooldown = FIRE_COOLDOWN_TIME;
            return true;
        }

        public void TakeDamage()
        {
            if (_invulnerableTime <= 0)
            {
                _invulnerableTime = INVULNERABLE_TIME;
            }
        }

        public bool IsInvulnerable()
        {
            return _invulnerableTime > 0;
        }
    }
}
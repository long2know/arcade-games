using System;

namespace GamePortal.GameCore
{
    /// <summary>
    /// Bullet class for Galaga-style game
    /// </summary>
    public class Bullet : GameEntity
    {
        private float _speed;
        private bool _isPlayerBullet;
        private bool _isActive;

        public Bullet(float x, float y, float speed, bool isPlayerBullet) : base(x, y)
        {
            Width = 4;
            Height = 16;
            _speed = speed;
            _isPlayerBullet = isPlayerBullet;
            _isActive = true;
        }

        public override void Update()
        {
            // Move bullet based on whether it's player or enemy bullet
            if (_isPlayerBullet)
            {
                Y -= _speed; // Player bullets move up
            }
            else
            {
                Y += _speed; // Enemy bullets move down
            }

            // Check if bullet is off screen
            if (Y < -Height || Y > 600)
            {
                _isActive = false;
            }
        }

        public override void Render(Renderer renderer)
        {
            // Simple rendering - in a real implementation this would draw the sprite
            // For now, we'll just use a simple rectangle to represent the bullet
            int color = _isPlayerBullet ? 0x00FFFF : 0xFFFF00; // Cyan for player, yellow for enemy
            renderer.DrawRectangle((int)X, (int)Y, Width, Height, color);
        }

        public bool IsPlayerBullet()
        {
            return _isPlayerBullet;
        }

        public bool IsActive()
        {
            return _isActive;
        }

        public void SetActive(bool active)
        {
            _isActive = active;
        }
    }
}
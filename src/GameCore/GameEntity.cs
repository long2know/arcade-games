using System;
using System.Collections.Generic;
using System.Linq;
using GamePortal.Graphics;

namespace GamePortal.GameCore
{
    /// <summary>
    /// Base class for all game entities
    /// </summary>
    public class GameEntity
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Width { get; protected set; }
        public int Height { get; protected set; }
        public Vector2 Position
        {
            get => new(X, Y);
            set => (X, Y) = (value.X, value.Y);
        }
        public Vector2 Velocity { get; set; }
        public float Rotation { get; set; }
        public float Scale { get; set; }
        public bool IsActive { get; set; }
        public bool IsDestroyed { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public string Tag { get; set; }
        
        public GameEntity(float x = 0, float y = 0)
        {
            Position = new Vector2(x, y);
            Velocity = new Vector2(0, 0);
            Rotation = 0f;
            Scale = 1f;
            IsActive = true;
            IsDestroyed = false;
            Health = 100;
            MaxHealth = 100;
            Tag = string.Empty;
        }
        
        /// <summary>
        /// Updates the entity
        /// </summary>
        /// <param name="deltaTime">Time elapsed since last update in seconds</param>
        public virtual void Update(float deltaTime)
        {
            // Update position based on velocity
            Position += Velocity * deltaTime;
        }
        
        public virtual void Update() => Update(1f / 60);

        /// <summary>
        /// Renders the entity
        /// </summary>
        public virtual void Render(Renderer renderer)
        {
            // Rendering logic would go here
        }
        
        /// <summary>
        /// Handles collision with another entity
        /// </summary>
        /// <param name="other">The other entity that collided</param>
        public virtual void OnCollision(GameEntity other)
        {
            // Default collision behavior
        }
        
        /// <summary>
        /// Destroys the entity
        /// </summary>
        public virtual void Destroy()
        {
            IsDestroyed = true;
            IsActive = false;
        }
        
        /// <summary>
        /// Checks if this entity collides with another
        /// </summary>
        /// <param name="other">The other entity to check collision with</param>
        /// <returns>True if colliding</returns>
        public virtual bool IsCollidingWith(GameEntity other)
        {
            // Default simple collision detection
            return (Position - other.Position).Length() < (10 + 10); // Simple circle collision
        }
    }
    
    /// <summary>
    /// Vector2 structure for 2D positions and movements
    /// </summary>
    public struct Vector2
    {
        public float X { get; set; }
        public float Y { get; set; }
        
        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }
        
        public static Vector2 operator +(Vector2 a, Vector2 b)
        {
            return new Vector2(a.X + b.X, a.Y + b.Y);
        }
        
        public static Vector2 operator -(Vector2 a, Vector2 b)
        {
            return new Vector2(a.X - b.X, a.Y - b.Y);
        }
        
        public static Vector2 operator *(Vector2 a, float scalar)
        {
            return new Vector2(a.X * scalar, a.Y * scalar);
        }
        
        public static Vector2 operator *(float scalar, Vector2 a)
        {
            return new Vector2(a.X * scalar, a.Y * scalar);
        }
        
        public float Length()
        {
            return (float)Math.Sqrt(X * X + Y * Y);
        }
        
        public float LengthSquared()
        {
            return X * X + Y * Y;
        }
    }
}
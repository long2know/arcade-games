using System;
using System.Collections.Generic;

namespace GamePortal.Physics
{
    /// <summary>
    /// Manages physics calculations and collision detection
    /// </summary>
    public class PhysicsManager
    {
        private bool _isInitialized;

        public PhysicsManager()
        {
            _isInitialized = false;
        }

        public void Initialize()
        {
            // Initialize physics system
            _isInitialized = true;
            System.Console.WriteLine("Physics manager initialized.");
        }

        public void Update(float deltaTime)
        {
            if (!_isInitialized) return;
            // Update physics calculations
            System.Console.WriteLine($"Updating physics with delta time: {deltaTime}");
        }

        public bool CheckCollision(float x1, float y1, float width1, float height1, float x2, float y2, float width2, float height2)
        {
            if (!_isInitialized) return false;
            // Simple rectangle collision detection
            bool collision = x1 < x2 + width2 &&
                            x1 + width1 > x2 &&
                            y1 < y2 + height2 &&
                            y1 + height1 > y2;
            
            System.Console.WriteLine($"Collision check: {(collision ? "HIT" : "MISS")}");
            return collision;
        }

        public bool CheckCollision(float x1, float y1, float radius1, float x2, float y2, float radius2)
        {
            if (!_isInitialized) return false;
            // Circle collision detection
            float dx = x2 - x1;
            float dy = y2 - y1;
            float distance = MathF.Sqrt(dx * dx + dy * dy);
            bool collision = distance < (radius1 + radius2);
            
            System.Console.WriteLine($"Circle collision check: {(collision ? "HIT" : "MISS")}");
            return collision;
        }

        public void ApplyGravity(ref float yVelocity, float gravity, float deltaTime)
        {
            if (!_isInitialized) return;
            // Apply gravity to velocity
            yVelocity += gravity * deltaTime;
            System.Console.WriteLine($"Applying gravity: velocity = {yVelocity}");
        }

        public void ApplyFriction(ref float velocity, float friction, float deltaTime)
        {
            if (!_isInitialized) return;
            // Apply friction to velocity
            velocity *= (1 - friction * deltaTime);
            System.Console.WriteLine($"Applying friction: velocity = {velocity}");
        }
    }
}
using System;
using System.Collections.Generic;

namespace GamePortal.Graphics
{
    /// <summary>
    /// Base renderer class for handling graphics operations
    /// </summary>
    public class Renderer
    {
        private bool _isInitialized;

        public Renderer()
        {
            _isInitialized = false;
        }

        public void Initialize()
        {
            // Initialize graphics system
            _isInitialized = true;
            Console.WriteLine("Renderer initialized.");
        }
        
        public void Render()
        {
            if (!_isInitialized) return;
            // Render all graphics
            Console.WriteLine("Rendering graphics...");
        }
        
        public void ClearScreen()
        {
            if (!_isInitialized) return;
            // Clear the screen
            Console.WriteLine("Clearing screen.");
        }
        
        public void DrawSprite(float x, float y, string spriteName)
        {
            if (!_isInitialized) return;
            // Draw a sprite at position (x,y)
            Console.WriteLine($"Drawing sprite {spriteName} at ({x}, {y})");
        }
        
        public void DrawText(float x, float y, string text)
        {
            if (!_isInitialized) return;
            // Draw text at position (x,y)
            Console.WriteLine($"Drawing text \"{text}\" at ({x}, {y})");
        }
    }
}
using System;
using System.Collections.Generic;

namespace GamePortal.Graphics
{
    /// <summary>
    /// Base renderer class for handling graphics operations
    /// </summary>
    public class Renderer
    {
        public readonly record struct Rectangle(int X, int Y, int Width, int Height, string Fill);

        private readonly List<Rectangle> _rectangles = new();
        public IReadOnlyList<Rectangle> Rectangles => _rectangles;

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
            _rectangles.Clear();
        }

        public void DrawRectangle(int x, int y, int width, int height, int color)
        {
            _rectangles.Add(new(x, y, width, height, $"#{color:X6}"));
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
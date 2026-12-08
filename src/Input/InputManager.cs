using System;
using System.Collections.Generic;

namespace GamePortal.Input
{
    /// <summary>
    /// Manages input handling for the game
    /// </summary>
    public class InputManager
    {
        private Dictionary<string, bool> _keys;
        private Dictionary<string, bool> _previousKeys;
        private bool _isInitialized;

        public InputManager()
        {
            _keys = new Dictionary<string, bool>();
            _previousKeys = new Dictionary<string, bool>();
            _isInitialized = false;
        }

        public void Initialize()
        {
            // Initialize input system
            _isInitialized = true;
            Console.WriteLine("Input manager initialized.");
        }

        public void Update()
        {
            if (!_isInitialized) return;
            
            // Update input state
            // In a real implementation, this would check actual input devices
            Console.WriteLine("Updating input state.");
        }

        public bool IsKeyDown(string key)
        {
            if (!_isInitialized) return false;
            // Check if a key is currently pressed
            return _keys.GetValueOrDefault(key);
        }

        public bool IsKeyPressed(string key)
        {
            if (!_isInitialized) return false;
            // Check if a key was just pressed (transition from not pressed to pressed)
            bool current = _keys.GetValueOrDefault(key);
            bool previous = _previousKeys.GetValueOrDefault(key);
            return current && !previous;
        }

        public bool IsKeyReleased(string key)
        {
            if (!_isInitialized) return false;
            // Check if a key was just released (transition from pressed to not pressed)
            bool current = _keys.GetValueOrDefault(key);
            bool previous = _previousKeys.GetValueOrDefault(key);
            return !current && previous;
        }

        public void SetKeyState(string key, bool pressed)
        {
            if (!_isInitialized) return;
            // Set the state of a key
            _keys[key] = pressed;
        }

        public void ClearKeys()
        {
            _keys.Clear();
            _previousKeys.Clear();
        }

        public void UpdatePreviousStates()
        {
            if (!_isInitialized) return;
            // Update previous key states for next frame
            foreach (var key in _keys.Keys)
            {
                _previousKeys[key] = _keys[key];
            }
        }
    }
}
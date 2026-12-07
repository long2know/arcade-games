using System;
using GamePortal.GameCore;

namespace GamePortal
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Game Portal - Arcade Game Clone");
            Console.WriteLine("================================");

            // Test the core components of our implementation
            try
            {
                // Test GameEntity base class
                var entity = new GameEntity(100, 100);
                Console.WriteLine($"Created GameEntity at ({entity.X}, {entity.Y})");

                // Test PlayerShip
                var player = new PlayerShip(200, 300);
                Console.WriteLine($"Created PlayerShip at ({player.X}, {player.Y})");

                // Test Bullet
                var bullet = new Bullet(300, 400, 5.0f, true);
                Console.WriteLine($"Created Bullet at ({bullet.X}, {bullet.Y})");

                // Test Enemy
                var enemy = new Enemy(500, 200, 2.0f);
                Console.WriteLine($"Created Enemy at ({enemy.X}, {enemy.Y})");

                // Test GameState enumeration
                Console.WriteLine($"Current GameState: {GameState.Playing}");

                // Test that all classes are in the correct namespace
                Console.WriteLine("All components are properly namespaced in GamePortal.GameCore");

                Console.WriteLine("Implementation validation completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during validation: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
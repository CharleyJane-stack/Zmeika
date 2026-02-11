using System;
using System.Threading;
using System.Threading.Tasks;
using ConsoleApp1.Game;
using ConsoleApp1.Game.States;
using ConsoleApp1.Input;

namespace ConsoleApp1
{
    class Program
    {
        static async Task Main()
        {
            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
            };

            var input = new InputReader();
            var game = new BaseGame(input, TimeSpan.FromMilliseconds(20));

            var snake = new SnakeState(startX: 0, startY: 0, startDir: Direction.Right, msPerStep: 200);

            game.SetState(snake);

            Console.WriteLine("Запущена простая змейка в консоли.");
            Console.WriteLine("Управление: стрелки или WASD. Нажмите ESC для выхода.");

            using var cts = new CancellationTokenSource();

            await game.RunAsync(cts.Token);

            Console.WriteLine("Игра завершена.");
        }
    }
}

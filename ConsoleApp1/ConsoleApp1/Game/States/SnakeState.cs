using System;
using ConsoleApp1.Game;

namespace ConsoleApp1.Game.States
{
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    public class SnakeState : GameState
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public Direction Dir { get; private set; }

        private readonly TimeSpan _stepInterval;
        private TimeSpan _accumulator = TimeSpan.Zero;

        public SnakeState(int startX = 0, int startY = 0, Direction startDir = Direction.Right, int msPerStep = 200)
        {
            X = startX;
            Y = startY;
            Dir = startDir;
            _stepInterval = TimeSpan.FromMilliseconds(msPerStep);
        }

        public override void HandleInput(ConsoleKey key)
        {
            var newDir = Dir;
            switch (key)
            {
                case ConsoleKey.LeftArrow:
                case ConsoleKey.A:
                    newDir = Direction.Left;
                    break;
                case ConsoleKey.RightArrow:
                case ConsoleKey.D:
                    newDir = Direction.Right;
                    break;
                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                    newDir = Direction.Up;
                    break;
                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    newDir = Direction.Down;
                    break;
            }

            if (!IsOpposite(newDir, Dir))
                Dir = newDir;
        }

        public override void Update(TimeSpan delta)
        {
            _accumulator += delta;
            while (_accumulator >= _stepInterval)
            {
                _accumulator -= _stepInterval;
                StepOnce();
                Console.WriteLine($"Head: X={X}, Y={Y}  Direction={Dir}");
            }
        }

        private void StepOnce()
        {
            switch (Dir)
            {
                case Direction.Left:
                    X -= 1;
                    break;
                case Direction.Right:
                    X += 1;
                    break;
                case Direction.Up:
                    Y += 1;
                    break;
                case Direction.Down:
                    Y -= 1;
                    break;
            }
        }

        private static bool IsOpposite(Direction a, Direction b)
        {
            return (a == Direction.Left && b == Direction.Right)
                || (a == Direction.Right && b == Direction.Left)
                || (a == Direction.Up && b == Direction.Down)
                || (a == Direction.Down && b == Direction.Up);
        }
    }
}

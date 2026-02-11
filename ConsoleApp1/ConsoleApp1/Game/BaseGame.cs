using System;
using System.Threading;
using System.Threading.Tasks;
using ConsoleApp1.Input;

namespace ConsoleApp1.Game
{
    public class BaseGame
    {
        private readonly InputReader _input;
        private GameState? _currentState;
        private readonly TimeSpan _pollInterval;

        public BaseGame(InputReader input, TimeSpan pollInterval)
        {
            _input = input ?? throw new ArgumentNullException(nameof(input));
            _pollInterval = pollInterval;
        }

        public void SetState(GameState state) => _currentState = state ?? throw new ArgumentNullException(nameof(state));

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var last = sw.Elapsed;

            while (!cancellationToken.IsCancellationRequested)
            {
                var now = sw.Elapsed;
                var delta = now - last;
                last = now;

                while (_input.TryReadKey(out var key))
                {
                    if (key == ConsoleKey.Escape)
                    {
                        return;
                    }

                    _currentState?.HandleInput(key);
                }

                _currentState?.Update(delta);

                await Task.Delay(_pollInterval, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}

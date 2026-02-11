using System;

namespace ConsoleApp1.Game
{
    public abstract class GameState
    {
        public abstract void Update(TimeSpan delta);
        public virtual void HandleInput(ConsoleKey key) { }
    }
}

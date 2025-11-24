using System.Collections.Generic;
using MathQuiz.Logic;

namespace MathQuiz.Storage
{
    public interface IStorage
    {
        Dictionary<string, PlayerStats> LoadStats();
        void SaveStats(Dictionary<string, PlayerStats> stats);
    }
}

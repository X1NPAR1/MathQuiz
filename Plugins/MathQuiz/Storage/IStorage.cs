using MathQuiz.Logic;
using SDG.Unturned;
using System.Collections.Generic;

namespace MathQuiz.Storage
{
    public interface IStorage
    {
        void Load(Dictionary<string, PlayerStats> target);

        void Save(Dictionary<string, PlayerStats> source);
    }
}

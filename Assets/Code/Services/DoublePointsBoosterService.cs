using EngineRoom.Examples.Interfaces;
using UnityEngine;

namespace EngineRoom.Examples.Services
{
    public class DoublePointsBoosterService : IBoosterService
    {
        public int Multiplier => ShouldApplyBooster() ? 2 : 1;

        private readonly IGameSettings _gameSettings;

        public DoublePointsBoosterService(IGameSettings gameSettings)
        {
            _gameSettings = gameSettings;
        }

        private bool ShouldApplyBooster()
        {
            if (!_gameSettings.EnableScoreBoosters)
            {
                return false;
            }

            return Random.Range(0f, 1f) < _gameSettings.BoosterChance;
        }
    }
}
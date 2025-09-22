using System;
using EngineRoom.Examples.Interfaces;

namespace EngineRoom.Examples.Services
{
    public class ScoreService : IScoreService
    {
        public event Action<int> ScoreChanged;
        
        public int CurrentScore { get; private set; }
        
        private readonly IGameSettings _gameSettings;
        private readonly IBoosterService _boosterService;

        public ScoreService(IGameSettings gameSettings, IBoosterService boosterService)
        {
            _gameSettings = gameSettings;
            _boosterService = boosterService;
        }
        
        public void AddScore()
        {
            CurrentScore += _gameSettings.PointsPerHit * _boosterService.Multiplier;
            ScoreChanged?.Invoke(CurrentScore);
        }

        public void SubtractScore()
        {
            CurrentScore += _gameSettings.PointsPerMiss;
            ScoreChanged?.Invoke(CurrentScore);
        }
    }
}
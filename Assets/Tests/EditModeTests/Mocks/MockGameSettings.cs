using EngineRoom.Examples.Interfaces;

namespace EditModeTests.Mocks
{
    public class MockGameSettings : IGameSettings
    {
        public int PointsPerHit { get; set; } = 10;
        public int PointsPerMiss { get; set; } = -5;
        public float AimRotationDegreesPerSecond { get; set; } = 60f;
        public float DespawnTargetAfterSeconds { get; set; } = 5f;
        public float TargetSpawnCooldownInSeconds { get; set; } = 4f;
        public bool EnableScoreBoosters { get; set; } = false;
        public float BoosterChance { get; set; } = 0.3f;
    }
}
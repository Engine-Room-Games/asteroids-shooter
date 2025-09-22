using EngineRoom.Examples.Interfaces;
using EngineRoom.Examples.Views;
using UnityEngine;

namespace PlayModeTests.Mocks
{
    public class MockBulletsService : IBulletsService
    {
        public void SpawnBullet(Vector2 direction)
        {
            // Do nothing
        }

        public void DespawnBullet(BulletView bullet)
        {
            Object.Destroy(bullet.gameObject);
        }
    }
}
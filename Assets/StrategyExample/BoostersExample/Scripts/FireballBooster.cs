using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class FireballBooster :  IBooster
    {
        private Fireball _fireball;
        private float _force;

        public FireballBooster(Fireball fireball, float force)
        {
            _fireball = fireball;
            _force = force;
        }

        public void Activate(GameObject user)
        {
            Vector3 spawnPosition = user.transform.position + Vector3.up;
            
            Fireball fireball = Object.Instantiate(_fireball, spawnPosition, Quaternion.identity);
            fireball.Launch(user.transform.forward * _force);
        }
    }
}
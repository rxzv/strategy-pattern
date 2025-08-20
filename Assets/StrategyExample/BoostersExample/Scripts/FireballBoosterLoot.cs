using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class FireballBoosterLoot : MonoBehaviour, IBoosterLoot
    {
        [SerializeField] private Fireball _prefab;
        [SerializeField] private float _force;
        
        public IBooster Collect()
        {
            Debug.Log("Collect FireballBoosterLoot");
            Destroy(gameObject);
            return new FireballBooster(_prefab, _force);
        }
    }
}
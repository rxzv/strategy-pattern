using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class SpeedBoosterLoot : MonoBehaviour, IBoosterLoot
    {
        [SerializeField] private float _speed;
        
        public IBooster Collect()
        {
            Debug.Log("Collect SpeedBoosterLoot");
            Destroy(gameObject);
            return new SpeedBooster(_speed);
        }
    }
}
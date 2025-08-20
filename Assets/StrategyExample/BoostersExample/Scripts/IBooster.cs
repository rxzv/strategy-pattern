using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public interface IBooster
    {
        public void Activate(GameObject user);
    }
}
using System;
using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class BoosterInteractor : MonoBehaviour
    {
        [SerializeField] protected BoosterUsers _boosterUsers;

        private void OnTriggerEnter(Collider other)
        {
            IBoosterLoot boosterLoot = other.GetComponent<IBoosterLoot>();

            if (boosterLoot != null)
                _boosterUsers.SetupBooster(boosterLoot.Collect());
        }
    }
}
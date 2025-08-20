using System;
using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class PlayerInputBoosterSetter : MonoBehaviour
    {        
        [SerializeField] BoosterUsers _boosterUsers;
        
        [SerializeField] float _speedBoost;
        
        [SerializeField] Fireball _fireballPrefab;
        [SerializeField] float _fireballForce;
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                _boosterUsers.SetupBooster(new SpeedBooster(_speedBoost));
                Debug.Log("select speedBooster");
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                _boosterUsers.SetupBooster(new FireballBooster(_fireballPrefab, _fireballForce));
                Debug.Log("select fireballBooster");
            }
        }
    }
}
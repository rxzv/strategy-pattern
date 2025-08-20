using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class Fireball : MonoBehaviour
    {
        [SerializeField]
        private Rigidbody _rb;

        public void Launch(Vector3 force)
        {
            _rb.AddForce(force, ForceMode.Impulse);
        }
    }
}
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class AttackPart : MonoBehaviour
    {
        [SerializeField] protected float _lifeTime = 10;

        protected virtual void Awake()
        {
            Destroy(gameObject, _lifeTime);
        }
    }
}
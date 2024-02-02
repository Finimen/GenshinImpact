using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public  class BaseAttackUnit : BaseAttackPart
    {
        [SerializeField] private AttackSpawnType _spawnType;

        public AttackSpawnType SpawnType => _spawnType;
    }
}
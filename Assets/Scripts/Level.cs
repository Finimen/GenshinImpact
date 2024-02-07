using Assets.Scripts.DamageableSystem;
using Assets.Scripts.UI;
using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public static class Level
    {
        public static List<SplashDamageText> DamageTexts { get; private set; } = new List<SplashDamageText>();
        public static List<Unit> Units { get; private set; } = new List<Unit>();

        public static bool IsEnemyInRange(Team team, Vector3 position, float range)
        {
            foreach(var unit in Units)
            {
                if(unit.Team != team && Vector3.Distance(position, unit.transform.position) < range)
                {
                    return true;
                }
            }

            return false;
        }

        public static Unit FindNearestEnemy(Team team, Vector3 position)
        {
            Unit nearest = null;

            foreach(var unit in Units)
            {
                if(unit.Team != team && (nearest == null || Vector3.Distance(nearest.transform.position, position)
                    > Vector3.Distance(unit.transform.position, position)))
                {
                    nearest = unit;
                }
            }

            if(nearest == null)
            {
                throw new System.InvalidOperationException();
            }

            return nearest;
        }
    }
}
using UnityEngine;
using Assets.Scripts.Environment;

namespace Assets.Scripts.DamageableSystem
{
    [RequireComponent(typeof(DoScaler))]
    public class DestructibleObject : DamageableObject
    {
        protected override void DestroyObject()
        {
            GetComponent<DoScaler>().SetScale(Vector3.zero);
        }
    }
}
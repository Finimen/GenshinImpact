using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    public class BuffZone : MonoBehaviour
    {
        [SerializeField] protected BaseBuff[] _buffTemplates = new BaseBuff[0];

        private Dictionary<Unit, BaseBuff[]> _unitsBuffs = new Dictionary<Unit, BaseBuff[]>();

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<Unit>() != null)
            {
                var unit = other.GetComponentInParent<Unit>();

                
                if(_unitsBuffs.ContainsKey(unit))
                {
                    var buffsArray = new List<BaseBuff>(_buffTemplates.Length);

                    buffsArray.AddRange(_unitsBuffs[unit]);
                    
                    for (int i = 0; i < _buffTemplates.Length; i++)
                    {
                        buffsArray[i] = Instantiate(_buffTemplates[i]).Initialize(unit);
                        unit.AddBuff(buffsArray[i]);
                    }

                    _unitsBuffs[unit] = buffsArray.ToArray();
                }
                else
                {
                    var buffsArray = new BaseBuff[_buffTemplates.Length];

                    _unitsBuffs.Add(unit, buffsArray);

                    for (int i = 0; i < _buffTemplates.Length; i++)
                    {
                        buffsArray[i] = Instantiate(_buffTemplates[i]).Initialize(unit);
                        unit.AddBuff(buffsArray[i]);
                    }
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<Unit>() != null)
            {
                var unit = other.GetComponentInParent<Unit>();

                if (!_unitsBuffs.ContainsKey(unit))
                {
                    return;
                }

                var unitsBuffs = _unitsBuffs[unit];

                for (int i = 0; i < unitsBuffs.Length; i++)
                {
                    unit.RemoveBuff(unitsBuffs[i]);
                }

                _unitsBuffs.Remove(unit);
            }
        }
    }
}
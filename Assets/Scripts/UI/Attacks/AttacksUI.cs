using Assets.Scripts.CombatSystem;
using Assets.Scripts.ImprovementSystem;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using static Assets.Scripts.ImprovementSystem.PlayerImprovementChanger;

namespace Assets.Scripts.UI
{
    public class AttacksUI : MonoBehaviour
    {
        [SerializeField] private AttackReloadingUI _template;
        [SerializeField] private Transform _parent;

        [Inject] private PlayerImprovementChanger _improvementChanger;

        private Dictionary<BaseAttackController, AttackReloadingUI> _attacks = new Dictionary<BaseAttackController, AttackReloadingUI>();

        private void Start()
        {
            _improvementChanger.OnAttackAdded += SpawnNewUI;
            _improvementChanger.OnAttackRemoved += DestroyOldUI;

            RenderCurrents();
        }

        private void RenderCurrents()
        {
            foreach(var improvement in _improvementChanger.GetCurrentImprovements())
            {
                if(improvement != null)
                {
                    SpawnNewUI(improvement);
                }
            }
        }

        private void SpawnNewUI(Improvement improvement)
        {
            var newUI = Instantiate(_template, _parent);
            newUI.Render(improvement.AttackController, improvement.ImprovementData.Icon);

            _attacks.Add(improvement.AttackController, newUI);
        }

        private void DestroyOldUI(Improvement controller)
        {
            var ui = _attacks[controller.AttackController];
            
            Destroy(ui.gameObject);

            _attacks.Remove(controller.AttackController);
        }
    }
}
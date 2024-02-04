using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.ImprovementSystem
{
    [RequireComponent(typeof(Button))]
    public class ImprovementButton : MonoBehaviour
    {
        [SerializeField] private ImprovementColorSettings _colorSettings;
        [SerializeField] private ImprovementData _improvement;
        
        [Space(25)]
        [SerializeField] private ImprovementButton[] _next = new ImprovementButton[0];
        [SerializeField] private ImprovementButton[] _previous = new ImprovementButton[0];
        
        [Space(25)]
        [SerializeField] private Image _status;
        [SerializeField] private TMP_Text _level;

        [Space(25)]
        [SerializeField] private Transform _parent;

        [SerializeField] private Vector3 _spawnOffset = new Vector3(-150, 150, 0);

        [Inject] private PlayerImprovementChanger _changer;
        [Inject] private ImprovementPanel _panel;
        [Inject] private TextColorsSettings _colorsSettings;

        private Button _button;

        private void SpawnImprovementCanvas()
        {
            _panel.transform.parent = _parent;
            _panel.transform.SetAsLastSibling();
            _panel.transform.position = transform.position + _spawnOffset;

            _panel.SetActive(true);
            _panel.Render(_improvement, _changer.IsAlreadySelected(_improvement));
        }

        private void UpdateStatus()
        {
            bool canBuy = true;

            foreach (var previous in _previous)
            {
                if (previous._improvement.State != ImprovementState.Purchased && previous._improvement.State != ImprovementState.Selected)
                {
                    canBuy = false;
                }
            }

            if (_changer.IsAlreadySelected(_improvement))
            {
                _improvement.SetState(ImprovementState.Selected, false);

                _status.color = _colorSettings.Selected;

            }
            else if (_improvement.State == ImprovementState.Purchased)
            {
                _status.color = _colorSettings.Purchased;
            }
            else if (canBuy)
            {
                _improvement.SetState(ImprovementState.AbleToBuy, false);

                _status.color = _colorSettings.AbleToBuy;
            }
            else
            {
                _improvement.SetState(ImprovementState.Default, false);

                _status.color = _colorSettings.Default;
            }

            _button.interactable = _improvement.State != ImprovementState.Default;

            foreach (var next in _next)
            {
                next.UpdateStatus();
            }

            UpdateUI();
        }

        private void UpdateUI()
        {
            if (_improvement.State == ImprovementState.Selected || _improvement.State == ImprovementState.Purchased)
            {
                if (_improvement.AttackImprovement != null
                    && _improvement.AttackImprovement.CurrentLevel + 1 >= _improvement.AttackImprovement.Levels)
                {
                    _level.text = $"<color={_colorsSettings.RewardHex}>{_improvement.AttackImprovement.CurrentLevel + 1}</color>";
                }
                else
                {
                    _level.text = $"{_improvement.AttackImprovement?.CurrentLevel + 1}";
                }
            }
            else
            {
                _level.text = $"";
            }
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(SpawnImprovementCanvas);

            UpdateStatus();

            _improvement.OnUpdated += UpdateStatus;
        }

        private void OnDisable()
        {
            _button.onClick.RemoveAllListeners();

            _improvement.OnUpdated -= UpdateStatus;
        }
    }
}
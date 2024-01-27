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
        [SerializeField] private Image _status;
        [SerializeField] private Image[] _nextLinks;
        [SerializeField] private ImprovementButton[] _next = new ImprovementButton[0];

        [Space(25)]
        [SerializeField] private Transform _parent;

        [SerializeField] private Vector3 _spawnOffset = new Vector3(-150, 150, 0);

        [Inject] private PlayerImprovementChanger _changer;
        [Inject] private ImprovementPanel _panel;

        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(SpawnImprovementCanvas);

            UpdateStatus();

            _improvement.OnUpdated += UpdateStatus;
        }

        private void EnableToBuy()
        {

        }

        private void SpawnImprovementCanvas()
        {
            UpdateStatus();

            _panel.transform.parent = _parent;
            _panel.transform.SetAsLastSibling();
            _panel.transform.position = transform.position + _spawnOffset;

            _panel.SetActive(true);
            _panel.Render(_improvement, _changer.IsAlreadySelected(_improvement));
        }

        private void UpdateStatus()
        {
            if (_changer.IsAlreadySelected(_improvement))
            {
                _status.color = _colorSettings.Selected;
            }
            else if (_improvement.State == ImprovementState.Selected)
            {
                _status.color = _colorSettings.Purchased;
            }
            else
            {
                _status.color = _colorSettings.AbleToBuy;
            }
        }
    }
}
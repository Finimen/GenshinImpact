using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.ImprovementSystem
{
    [RequireComponent(typeof(Button))]
    public class ImprovementButton : MonoBehaviour
    {
        [SerializeField] private ImprovementColorSettings _colorSettings;
        [SerializeField] private ImprovementData _improvement;

        [Space(25)]
        [SerializeField] private Image _state;
        [SerializeField] private Image[] _links;
        [SerializeField] private ImprovementButton[] _next = new ImprovementButton[0];

        [Space(25)]
        [SerializeField] private Transform _parent;

        [SerializeField] private Vector3 _spawnOffset = new Vector3(-150, 150, 0);

        private ImprovementPanel _panel;

        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(SpawnImprovementCanvas);

            _panel = FindObjectOfType<ImprovementPanel>(true);
        }

        private void SpawnImprovementCanvas()
        {
            _panel.transform.parent = _parent;
            _panel.transform.SetAsLastSibling();
            _panel.transform.position = transform.position + _spawnOffset;

            _panel.SetActive(true);
            _panel.Render(_improvement);
        }
    }
}
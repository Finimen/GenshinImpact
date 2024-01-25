using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.ImprovementSystem
{
    [RequireComponent(typeof(Button))]
    public class ImprovementButton : MonoBehaviour
    {
        [SerializeField] private Transform _parent;

        [SerializeField] private Vector3 _spawnOffset = new Vector3(-150, 150, 0);

        [SerializeField] private ImprovementData _improvement;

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
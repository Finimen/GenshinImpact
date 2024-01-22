using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(Button))]
    public class ImprovementNode : MonoBehaviour
    {
        [SerializeField] private Transform _parent;

        [SerializeField] private Vector3 _spawnOffset;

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
            _panel.SetActive(true);
        }
    }
}
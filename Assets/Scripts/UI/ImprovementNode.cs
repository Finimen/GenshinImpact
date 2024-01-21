using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(Button))]
    public class ImprovementNode : MonoBehaviour
    {
        [SerializeField] private UIAnimator _template;

        [SerializeField] private Vector3 _spawnOffset;

        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(SpawnImprovementCanvas);
        }

        private void SpawnImprovementCanvas()
        {
            Instantiate(_template, transform.position + _spawnOffset, Quaternion.identity, transform);
        }
    }
}
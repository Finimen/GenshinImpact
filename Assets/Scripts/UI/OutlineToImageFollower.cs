using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(Outline), typeof(Image))]
    public class OutlineToImageFollower : MonoBehaviour
    {
        private Image _image;
        private Outline _outline;

        private void Start()
        {
            _image = GetComponent<Image>();
            _outline = GetComponent<Outline>();
        }

        private void Update()
        {
            _outline.effectColor = _image.color;   
        }
    }
}
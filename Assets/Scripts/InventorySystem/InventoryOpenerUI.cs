using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Assets.Scripts.InventorySystem
{
    public class InventoryOpenerUI : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Image progress;

        private Tweener tweenerProgress;
        private Tweener tweenerBackground;

        public void SetProgress(float progress, float duration)
        {
            tweenerProgress?.Kill();
            tweenerProgress = this.progress.DOFillAmount(progress, duration);

            tweenerBackground?.Kill();

            if (progress == 0)
            {
                tweenerBackground = background.DOFade(0, duration);
            }
            else if (progress == 1)
            {
                tweenerBackground = background.DOFade(1, duration);
            }
        }

        private void Awake()
        {
            SetProgress(0, 0);
        }
    }
}
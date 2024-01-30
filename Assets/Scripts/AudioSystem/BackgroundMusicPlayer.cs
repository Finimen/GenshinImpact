using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.AudioSystem
{
    public class BackgroundMusicPlayer : MonoBehaviour
    {
        [SerializeField] private AudioSource _audio;

        public void SetAudioClip(AudioClip clip)
        {
            DOTween.Sequence()
                .Append(_audio.DOFade(0, 1))
                .AppendInterval(1)
                .AppendCallback(() => _audio.clip = clip)
                .AppendCallback(() => _audio.Play())
                .Append(_audio.DOFade(1, 1));
        }
    }
}
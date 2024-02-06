using UnityEngine;

namespace Assets.Scripts.DialogSystem
{
    [CreateAssetMenu(menuName = "Dialog/Phrase")]
    public class Phrase : DialogNode
    {
        [SerializeField, TextArea] private string _text = "Hello World";

        [SerializeField] private float _showedTime = 5;

        [SerializeField] private DialogNode[] _nextNodes = new DialogNode[0];

        public override void Select()
        {
            base.Select();

            _canvas.RenderText(_text, _showedTime, RenderNext);
        }

        private void RenderNext()
        {
            foreach (var node in _nextNodes)
            {
                node.Select();
            }
        }
    }
}
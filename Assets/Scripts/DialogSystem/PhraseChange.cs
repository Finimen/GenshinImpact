using System;
using UnityEngine;

namespace Assets.Scripts.DialogSystem
{
    [CreateAssetMenu(menuName = "Dialog/PhraseChange")]
    public class PhraseChange : DialogNode
    {
        [Serializable]
        private class ChangePhrase
        {
            public string PlayerText = "Player: x";
            public DialogNode[] NextNodes = new DialogNode[0];
        }

        [SerializeField] private ChangePhrase[] _phrases;

        public override void Select()
        {
            base.Select();

            var texts = new string[_phrases.Length];
            var actions = new Action[_phrases.Length];

            for (int i = 0; i < _phrases.Length; i++)
            {
                texts[i] = _phrases[i].PlayerText;
                actions[i] = () => SelectPhrase(i);
            }

            _canvas.RenderChose(texts, actions);
        }

        private void SelectPhrase(int id)
        {
            foreach(var nextNode in _phrases[id].NextNodes)
            {
                nextNode.Select();
            }
        }
    }
}
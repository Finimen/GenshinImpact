using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class TaskSelectInfo : MonoBehaviour
    {
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _rewards;

        [Space(25)]
        [SerializeField] private Button _select;
        [SerializeField] private Button _description;

        public void Initialize(string name, string rewards, Action select)
        {
            _name.text = name;
            _rewards.text = rewards;

            _select.onClick.AddListener(() => select?.Invoke());
        }
    }
}
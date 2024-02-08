using UnityEngine;

namespace Assets.Scripts.TaskSystem
{
    [CreateAssetMenu(menuName = "Tasks/Data")]
    public class TaskData : ScriptableObject
    {
        [field: SerializeField] public string ShortDescription { get; private set; }
        [field: SerializeField] public Color IconColor { get; private set; } = Color.green;
    }
}
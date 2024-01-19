using UnityEditor;
using UnityEngine;

namespace Assets.Scripts
{
    [CustomPropertyDrawer(typeof(InterfaceTypeAttribute))]
    public class InterfaceTypeDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // Получаем тип интерфейса из атрибута
            System.Type interfaceType = fieldInfo.FieldType;

            // Отображаем поле в зависимости от типа интерфейса
            if (interfaceType.IsInterface)
            {
                EditorGUI.ObjectField(position, property, label);
            }
            else
            {
                EditorGUI.LabelField(position, label.text, "Use InterfaceTypeAttribute with interface types only");
            }
        }
    }
}
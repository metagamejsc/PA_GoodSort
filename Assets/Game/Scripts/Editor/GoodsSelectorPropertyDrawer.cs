using UnityEngine;
using UnityEditor;

namespace HAVIGAME.Editor {
    [CustomPropertyDrawer(typeof(GoodsSelectorAttribute))]
    public class GoodsSelectorPropertyDrawer : PropertyDrawer {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {

            /*ElementDatabase database = ElementDatabase.Instance;
            int capacity = database.GetCount();
            GUIContent[] gUIContents = new GUIContent[capacity + 1];

            gUIContents[0] = new GUIContent("None");

            int selectedIndex = 0;

            for (int i = 1; i < capacity + 1; i++) {
                ElementData data = database.GetDataByIndex(i - 1);
                gUIContents[i] = new GUIContent(data.name);
                if (data.Id.Equals(property.intValue)) {
                    selectedIndex = i;
                }
            }

            EditorGUI.BeginChangeCheck();

            selectedIndex = EditorGUI.Popup(position, label, selectedIndex, gUIContents);

            if (EditorGUI.EndChangeCheck()) {

                ElementData data = database.GetDataByIndex(selectedIndex - 1);
                property.intValue = data.Id;
            }*/
        }
    }
}
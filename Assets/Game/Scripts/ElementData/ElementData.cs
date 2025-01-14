using HAVIGAME;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "ElementData", menuName = "Game/Data/ElementData")]
public class ElementData : ScriptableObject, IIdentify<int> {
    [SerializeField] private int id;
    [SerializeField, SpriteField] private Sprite icon;
    [SerializeField, TextArea(3, 5)] private string description;
    [SerializeField, ResourcePath(typeof(ElementItem))] private string prefab;
    [SerializeField] private ItemStack price;

    [System.NonSerialized] private ElementItem prefabLoaded;

    public int Id => id;
    public Sprite Icon => icon;
    public string Description => description;
    public ElementItem Prefab {
        get {
            if (prefabLoaded == null) {
                prefabLoaded = Resources.Load<ElementItem>(prefab);
            }

            return prefabLoaded;
        }
    }
    public ItemStack Price => price;

    public void Dispose() {
        prefabLoaded = null;
    }

#if UNITY_EDITOR

    [CustomEditor(typeof(ElementData), true)]
    [CanEditMultipleObjects]
    public class ElementEditor : Editor {
        private Editor prefabEditor;

        public override bool HasPreviewGUI() => true;

        private void OnDestroy() {
            if (prefabEditor != null) {
                Editor.DestroyImmediate(prefabEditor);
                prefabEditor = null;
            }
        }

        public override void OnInspectorGUI() {
            base.OnInspectorGUI();

            if (GUILayout.Button("Update")) {
                ElementData data = (ElementData)target;

                string[] nameSplits = data.name.Split(' ');

                if (nameSplits.Length == 3) {
                    if (int.TryParse(nameSplits[1], out int group) && int.TryParse(nameSplits[2], out int index)) {
                        data.id = group * 100 + index;
                        data.prefab = $"Games/Elements/Element {group} {index}";
                        EditorUtility.SetDirty(data);
                    }
                }
            }
        }

        public override void OnPreviewGUI(Rect r, GUIStyle background) {

            ElementData data = (ElementData)target;

            if (data == null || data.prefab == null) return;

            GameObject prefab = Resources.Load<GameObject>(data.prefab);

            if (prefab == null) return;

            if (prefabEditor == null || prefabEditor.target != prefab) {

                if (prefabEditor != null) {
                    Editor.DestroyImmediate(prefabEditor);
                }
                
                prefabEditor = Editor.CreateEditor(prefab);
            }

            prefabEditor.OnInteractivePreviewGUI(r, background);
        }
    }
#endif
}
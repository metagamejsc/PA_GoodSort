using HAVIGAME;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "ModelData", menuName = "Game/Data/ModelData")]
public class ModelData : ScriptableObject, IIdentify<string> {
    [SerializeField] private string id;
    [SerializeField, SpriteField] private Sprite icon;
    [SerializeField] private string fullName;
    [SerializeField, TextArea(3, 5)] private string description;
    [SerializeField, ResourcePath(typeof(GameObject))] private string prefab;
    [SerializeField] private ItemStack price;

    private GameObject prefabLoaded;

    public string Id => id;
    public Sprite Icon => icon;
    public string FullName => fullName;
    public string Description => description;
    public GameObject Prefab {
        get {
            if (prefabLoaded == null) {
                prefabLoaded = Resources.Load<GameObject>(prefab);
            }

            return prefabLoaded;
        }
    }
    public ItemStack Price => price;


#if UNITY_EDITOR
    [CustomEditor(typeof(ModelData), true)]
    [CanEditMultipleObjects]
    public class ModelEditor : Editor {
        private Editor prefabEditor;

        public override bool HasPreviewGUI() => true;

        private void OnDestroy() {
            if (prefabEditor != null) {
                Editor.DestroyImmediate(prefabEditor);
                prefabEditor = null;
            }
        }

        public override void OnPreviewGUI(Rect r, GUIStyle background) {

            ModelData data = (ModelData)target;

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
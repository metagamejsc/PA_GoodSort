using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sheft : MonoBehaviour {
    [SerializeField] private ModelView view;
    [SerializeField] private Shadow[] shadows;

    public bool HasShadow => shadows != null && shadows.Length > 0;
    public Shadow[] Shadow => shadows;

    public void ChangeModel(ModelData modelData) {
        view.ChangeModel(modelData);
    }

    public void Destroy() {
        view.DestroyModel();
    }
}

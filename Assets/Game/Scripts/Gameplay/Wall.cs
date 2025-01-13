using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wall : MonoBehaviour {
    [SerializeField] private ModelView view;

    public void ChangeModel(ModelData modelData) {
        view.ChangeModel(modelData);
    }

    public void Destroy() {
        view.DestroyModel();
    }
}

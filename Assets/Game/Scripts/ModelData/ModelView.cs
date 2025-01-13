using HAVIGAME;
using UnityEngine;

public class ModelView : MonoBehaviour {
    [SerializeField] private Transform container;

    private ModelData modelData;
    private GameObject modelInstance;

    public ModelData ModelData => modelData;

    public Transform Container => container;

    public void ChangeModel(ModelData data) {
        if (data == null) return;

        if (this.modelData != data) {

            DestroyModel();

            this.modelData = data;

            modelInstance =Instantiate(data.Prefab);
            modelInstance.transform.SetParent(Container);
            ResetAll();
        }
    }

    public void ResetAll() {
        ResetPosition();
        ResetRotation();
        ResetScale();
    }

    public void ResetPosition() {
        if (modelInstance) modelInstance.transform.localPosition = Vector3.zero;
    }

    public void ResetRotation() {
        if (modelInstance) modelInstance.transform.localRotation = Quaternion.identity;
    }

    public void ResetScale() {
        if (modelInstance) modelInstance.transform.localScale = Vector3.one;
    }

    public void DestroyModel() {
        if (modelInstance != null) {
            
            modelInstance = null;
            modelData = null;
        }
    }
}

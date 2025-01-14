using HAVIGAME;
using UnityEngine;

public class ElementView : MonoBehaviour {
    [SerializeField] private bool hidden = false;
    [SerializeField] private Transform container;

    private ElementData data;
    private ElementItem instance;

    public ElementData Data => data;

    public Transform Container => container;

    public ElementItem Instance => instance;

    public bool HasElement => instance != null;

    public bool Hidden => hidden;

    public void TakeElement(ElementItem elementItem, ElementData data, bool resetPosition = true) {
        this.instance = elementItem;
        this.data = data;

        instance.transform.SetParent(Container);
        if (resetPosition) ResetAll();
    }

    public void GiveUpElement() {
        instance = null;
        data = null;
    }

    public void Change(ElementData data) {
        if (data == null) return;

        if (this.data != data) {

            DestroyModel();

            this.data = data;
            
            instance = Instantiate(data.Prefab);
            instance.transform.SetParent(Container);
            ResetAll();
        }
    }

    public void ResetAll() {
        container.gameObject.SetActive(!hidden);
        ResetPosition();
        ResetRotation();
        ResetScale();
    }

    public void ResetPosition() {
        if (instance) instance.transform.localPosition = Vector3.zero;
    }

    public void ResetRotation() {
        if (instance) instance.transform.localRotation = Quaternion.identity;
    }

    public void ResetScale() {
        if (instance) instance.transform.localScale = Vector3.one;
    }

    public void DestroyModel() {
        Debug.Log("DestroyModel");
        if (instance != null) {
            Debug.Log("instance != null");
            instance.Destroy();
            instance = null;
            data = null;
        }
    }
}

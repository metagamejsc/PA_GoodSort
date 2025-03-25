using HAVIGAME;
using UnityEngine;

public class ElementView : MonoBehaviour
{
    [SerializeField] private bool hidden = false;
    [SerializeField] private Transform container;

    private ElementData data;
    private ElementItem instance;

    public ElementData Data => data;

    public Transform Container => container;

    public ElementItem Instance => instance;

    public bool HasElement => instance != null;

    public bool Hidden => hidden;
    void Start()
    {
        //print(container.name);
        if (container.name == "PendingElementContainer")
        {
            Invoke(nameof(DestroyContainerChildren), 0.02f);
        }
    }
    private void DestroyContainerChildren()
    {
        if (container != null)
        {
            // Destroy all children in container
            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }
        }
    }
    public void TakeElement(ElementItem elementItem, ElementData data, bool resetPosition = true)
    {
        // First destroy any existing children
        DestroyContainerChildren();

        // Then proceed with taking new element
        this.instance = elementItem;
        this.data = data;

        instance.transform.SetParent(Container);
        if (resetPosition) ResetAll();
    }

    public void GiveUpElement()
    {
        instance = null;
        data = null;
    }

    public void Change(ElementData data)
    {
        if (data == null) return;

        if (this.data != data)
        {
            // First destroy any existing children
            DestroyContainerChildren();
            DestroyModel();

            this.data = data;

            instance = Instantiate(data.Prefab);
            instance.transform.SetParent(Container);
            ResetAll();
        }
    }

    public void ResetAll()
    {
        //container.gameObject.SetActive(!hidden);
        ResetPosition();
        ResetRotation();
        ResetScale();
    }

    public void ResetPosition()
    {
        if (instance) instance.transform.localPosition = Vector3.zero;
    }

    public void ResetRotation()
    {
        if (instance) instance.transform.localRotation = Quaternion.identity;
    }

    public void ResetScale()
    {
        if (instance) instance.transform.localScale = Vector3.one;
    }

    public void DestroyModel()
    {
        if (instance != null)
        {
            instance.Destroy();
            instance = null;
            data = null;
        }
    }
}

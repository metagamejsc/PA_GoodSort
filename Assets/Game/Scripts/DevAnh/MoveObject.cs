using UnityEngine;

public class MoveObject : MonoBehaviour
{
    public float speed = 5f;
    public float maxRightPosition = 10f;
    public float resetPosition = -10f;
    [Header("Generation Settings")]
    //[SerializeField] private GameObject elementPrefab;
    private Transform slotTransform;

    private Vector3 initialPosition;
    private bool hasChildObjects = true;
    private void Start()
    {
        initialPosition = transform.position;
        slotTransform = this.transform.GetComponent<Cell>().Slots[0].GetComponent<Slot>().DragTarget;
        //CheckAndGenerateElement();
    }
    void Update()
    {
        //if (!LunaManager.ins.canMove) return;

        //CheckAndGenerateElement();

        if (hasChildObjects)
        {
            // Move only if no children
            transform.Translate(Vector3.right * speed * Time.deltaTime);

            if (transform.position.x >= maxRightPosition)
            {
                CheckAndGenerateElement();
                transform.position = new Vector3(resetPosition, transform.position.y, transform.position.z);
                //GenerateNewElement(); // Generate new element when reaching reset position
            }
        }
    }

    private void CheckAndGenerateElement()
    {
        hasChildObjects = slotTransform.childCount > 0;
        if (!hasChildObjects)
        {
            GenerateNewElement();
        }
    }

    private void GenerateNewElement()
    {
        print("REEEEGGGGG");
        hasChildObjects = false;
        //Destroy(this);
        // if (elementPrefab != null)
        // {

        //     // GameObject newElement = Instantiate(elementPrefab, transform.position, Quaternion.identity);
        //     // newElement.transform.SetParent(transform);
        //     // hasChildObjects = true;
        // }
        // else
        // {
        //     Debug.LogWarning("Element prefab not assigned!");
        // }
    }

    public void ResetPosition()
    {
        transform.position = initialPosition;
    }
}

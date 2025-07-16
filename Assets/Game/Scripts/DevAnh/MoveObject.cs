using UnityEngine;

public class MoveObject : MonoBehaviour
{
    public float speed = 5f;
    public float maxRightPosition = 10f;
    public float resetPosition = -10f;
    public bool moveLeft = false; // Thêm biến điều khiển hướng

    [Header("Generation Settings")]
    //private Transform slotTransform;

    private Vector3 initialPosition;
    private bool hasChildObjects = true;

    private void Start()
    {
        initialPosition = transform.position;
        //slotTransform = this.transform.GetComponent<Cell>().Slots[0].GetComponent<Slot>().DragTarget;
    }

    void Update()
    {
        if (!LunaManager.ins.canMove) return;

        if (hasChildObjects)
        {
            // Di chuyển dựa theo hướng
            Vector3 direction = moveLeft ? Vector3.left : Vector3.right;
            transform.Translate(direction * speed * Time.deltaTime);

            if (moveLeft)
            {
                // Kiểm tra vị trí khi di chuyển sang trái
                if (transform.position.x <= maxRightPosition)
                {
                    CheckAndGenerateElement();
                    transform.position = new Vector3(resetPosition, transform.position.y, transform.position.z);
                }
            }
            else
            {
                // Kiểm tra vị trí khi di chuyển sang phải
                if (transform.position.x >= maxRightPosition)
                {
                    CheckAndGenerateElement();
                    transform.position = new Vector3(resetPosition, transform.position.y, transform.position.z);
                }
            }
        }
    }

    private void CheckAndGenerateElement()
    {
        hasChildObjects = !this.GetComponent<Cell>().IsEmpty;
        // hasChildObjects = slotTransform.childCount > 0;
        if (!hasChildObjects)
        {
            GenerateNewElement();
        }
    }

    private void GenerateNewElement()
    {
        print("REEEEGGGGG");
        hasChildObjects = false;
    }

    public void ResetPosition()
    {
        transform.position = initialPosition;
    }
}

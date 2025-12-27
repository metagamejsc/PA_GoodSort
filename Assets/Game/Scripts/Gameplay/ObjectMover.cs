using UnityEngine;
using System.Collections.Generic;

public class ObjectMover : MonoBehaviour
{
    public static ObjectMover Instance;
    private void Awake()
    {
        Instance = this;
    }
    [SerializeField] private List<GameObject> leftMovingObjects = new List<GameObject>();
    [SerializeField] private List<GameObject> rightMovingObjects = new List<GameObject>();
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float startPositionLeft = 10f;
    [SerializeField] private float endPositionLeft = -10f;
    [SerializeField] private float startPositionRight = -10f;
    [SerializeField] private float endPositionRight = 10f;
    [SerializeField] public bool isMoving = false;

    private void Update()
    {
        if (!isMoving)
        {
            return;
        }
        // Move left objects
        foreach (var obj in leftMovingObjects)
        {
            if (obj != null)
            {
                obj.transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
                if (obj.transform.position.x <= endPositionLeft)
                {
                    Vector3 pos = obj.transform.position;
                    pos.x = startPositionLeft;
                    obj.transform.position = pos;
                }
            }
        }

        // Move right objects
        foreach (var obj in rightMovingObjects)
        {
            if (obj != null)
            {
                obj.transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
                if (obj.transform.position.x >= endPositionRight)
                {
                    Vector3 pos = obj.transform.position;
                    pos.x = startPositionRight;
                    obj.transform.position = pos;
                }
            }
        }
    }
}

using System;
using UnityEngine;
using System.Collections.Generic;

public class ObjectMover : MonoBehaviour
{
    public static ObjectMover Instance;

    private void Awake()
    {
        Instance = this;
    }

    [SerializeField] private List<GameObject> upMovingObjects = new List<GameObject>();
    [SerializeField] private List<GameObject> downMovingObjects = new List<GameObject>();
    [SerializeField] private float moveSpeed = 5f;

    [SerializeField] private float startPositionUp = -10f;
    [SerializeField] private float endPositionUp = 10f;

    [SerializeField] private float startPositionDown = 10f;
    [SerializeField] private float endPositionDown = -10f;

    [SerializeField] public bool isMoving = false;

    private void Start()
    {
        moveSpeed = LunaManager.ins.speedLine;
    }

    private void Update()
    {
        if (!isMoving) return;

        // Move up objects
        foreach (var obj in upMovingObjects)
        {
            if (obj != null)
            {
                obj.transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
                if (obj.transform.position.y >= endPositionUp)
                {
                    Vector3 pos = obj.transform.position;
                    pos.y = startPositionUp;
                    obj.transform.position = pos;
                }
            }
        }

        // Move down objects
        foreach (var obj in downMovingObjects)
        {
            if (obj != null)
            {
                obj.transform.Translate(Vector3.down * moveSpeed * Time.deltaTime);
                if (obj.transform.position.y <= endPositionDown)
                {
                    Vector3 pos = obj.transform.position;
                    pos.y = startPositionDown;
                    obj.transform.position = pos;
                }
            }
        }
    }
}
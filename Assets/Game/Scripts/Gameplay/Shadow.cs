using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shadow : MonoBehaviour {
    [SerializeField] private Transform root;

    public void ChangeOffset(Vector3 offset) {
        root.localPosition = offset;
    }
}

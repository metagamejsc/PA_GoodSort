using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SheftData", menuName = "Game/Data/SheftData")]
public class SheftData : ModelData {
    [SerializeField] private Color color;

    public Color Color => color;
}

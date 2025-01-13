using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Cabine : MonoBehaviour {
    public static readonly int baseColorHash = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Material pieceMaterial;
    private List<Sheft> shefts;

    public void Initialize() {
        shefts = GetComponentsInChildren<Sheft>().ToList();

        CalculateShadows();
    }

    public void CalculateShadows() {
        Bounds cameraRenderBounds = CameraController.Instance.GetRenderBounds();

        foreach (Sheft piece in shefts) {
            if (piece.HasShadow) {
                foreach (var shadow in piece.Shadow) {
                    float xDiff = cameraRenderBounds.center.x - shadow.transform.position.x;
                    float xOffset = (xDiff / cameraRenderBounds.extents.x) * 0.15f;

                    shadow.ChangeOffset(new Vector3(xOffset, 0, 0));
                }
            }
        }
    }

    public void ChangeModel(ModelData modelData) {
        if (modelData is SheftData sheftData) {
            pieceMaterial.SetColor(baseColorHash, sheftData.Color);
        }
    }

    public void Destroy() {

    }
}

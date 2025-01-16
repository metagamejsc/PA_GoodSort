using HAVIGAME;

using UnityEngine;

using DG.Tweening;

public class ScreenVFXManager : Singleton<ScreenVFXManager> {
    [SerializeField] private ParticleSystem touchVfx;
    [SerializeField] private Camera cam;
    
    private void Update() {
        if (Input.GetMouseButtonDown(0)) {
            Vector3 mousePosition = Input.mousePosition;
            Camera mainCamera = cam;
            Vector3 worldPosition = mainCamera.ScreenToWorldPoint(mousePosition);
            worldPosition += (mainCamera.transform.forward *2+new Vector3(0,0,-1));
            ParticleSystem particleSystem = touchVfx.Spawn(worldPosition);
            particleSystem.Play();
        }
    }
}

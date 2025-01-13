using UnityEngine;

public class Raycaster : MonoBehaviour {
    [SerializeField] private float maxDistance;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private QueryTriggerInteraction queryTriggerInteraction;

    private Camera mainCamera;
    private Plane plane = default;
    private readonly RaycastHit[] hits = new RaycastHit[1];

    private void Awake() {
        plane = new Plane(-transform.forward, transform.position);
        mainCamera = Camera.main;
    }

    public bool ScreenRaycast(Vector3 screenPoint, out RaycastHit hit) {
        Ray ray = mainCamera.ScreenPointToRay(screenPoint);

        int hitCount = Physics.RaycastNonAlloc(ray, hits, maxDistance, layerMask, queryTriggerInteraction);

        if (hitCount > 0) {
            hit = hits[0];

#if UNITY_EDITOR
            Debug.DrawRay(ray.origin, hit.point - ray.origin, Color.green, 0.1f);
#endif

            return true;
        }
        else {
            hit = default;

#if UNITY_EDITOR
            Debug.DrawRay(ray.origin, ray.direction, Color.red, 0.1f);
#endif

            return false;
        }
    }


    public bool WorldRaycast(Vector3 worldPoint, out RaycastHit hit) {
        Vector3 cameraPos = mainCamera.transform.position;
        Ray ray = new Ray(cameraPos, worldPoint - cameraPos);

        int hitCount = Physics.RaycastNonAlloc(ray, hits, maxDistance, layerMask, queryTriggerInteraction);

        if (hitCount > 0) {
            hit = hits[0];

#if UNITY_EDITOR
            Debug.DrawRay(ray.origin, hit.point - ray.origin, Color.green, 0.1f);
#endif

            return true;
        }
        else {
            hit = default;

#if UNITY_EDITOR
            Debug.DrawRay(ray.origin, ray.direction, Color.red, 0.1f);
#endif

            return false;
        }
    }


    public bool PlaneRaycast(Vector3 screenPoint, out Vector3 hitPoint) {
        Ray ray = mainCamera.ScreenPointToRay(screenPoint);

        float enter = 0.0f;

        if (plane.Raycast(ray, out enter)) {
            hitPoint = ray.GetPoint(enter);

#if UNITY_EDITOR
            Debug.DrawRay(ray.origin, hitPoint - ray.origin, Color.green, 0.1f);
#endif

            return true;
        }
        else {
            hitPoint = default;

#if UNITY_EDITOR
            Debug.DrawRay(ray.origin, ray.direction, Color.red, 0.1f);
#endif

            return false;
        }
    }

    public bool WorldPlaneRaycast(Vector3 worldPoint, out Vector3 hitPoint) {
        Vector3 cameraPos = mainCamera.transform.position;
        Ray ray = new Ray(cameraPos, worldPoint - cameraPos);

        float enter = 0.0f;

        if (plane.Raycast(ray, out enter)) {
            hitPoint = ray.GetPoint(enter);

#if UNITY_EDITOR
            Debug.DrawRay(ray.origin, hitPoint - ray.origin, Color.green, 0.1f);
#endif

            return true;
        } else {
            hitPoint = default;

#if UNITY_EDITOR
            Debug.DrawRay(ray.origin, ray.direction, Color.red, 0.1f);
#endif

            return false;
        }
    }
}

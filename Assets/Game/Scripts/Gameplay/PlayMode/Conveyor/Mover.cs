using UnityEngine;

public class Mover : MonoBehaviour {
    public const float smoothSpeed = 5;


    [SerializeField] private Transform[] attachments;
    [SerializeField] private Vector3 attachmentOffset;
    [SerializeField, Range(0f, 1f)] private float defaultTime = 0.5f;






    public void SetDefaultTime(float time) {
        defaultTime = time;
    }

    public void Move(float time, bool instant = false) {
        float clampedTime = Mathf.Repeat(time + defaultTime, 1);

        /*if (conveyor == null) return;

        Vector3 positon = Vector3.Lerp(conveyor.Min, conveyor.Max, clampedTime);

        if (!instant && (transform.position - positon).sqrMagnitude < 1) {
            positon = Vector3.Lerp(transform.position, positon, Time.deltaTime * smoothSpeed);
        }

        transform.position = positon;

        foreach (var item in attachments) {
            item.transform.position = positon + attachmentOffset;
        }

        if (conveyor.ControlRotation) {
            Quaternion rotation = conveyor.transform.rotation;
            transform.rotation = rotation;

            foreach (var item in attachments) {
                item.transform.rotation = rotation;
            }
        }*/
    }

    private void OnDrawGizmosSelected() {
        Gizmos.DrawWireSphere(transform.position + attachmentOffset, 0.1f);
    }
}

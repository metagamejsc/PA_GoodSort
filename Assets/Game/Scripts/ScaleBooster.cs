using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ScaleBooster : MonoBehaviour
{
    // public Transform transLight;
    private void Start()
    {
        CreateLoopAnimation();
        // CreateLightAnimation();
    }

    private void CreateLoopAnimation()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.AppendInterval(2f)
                .Append(transform.DOScale(1.2f, 0.25f))  // Scale up in 0.2s
                .Append(transform.DORotate(new Vector3(0, 0, 20f), 0.25f))  // Rotate 20 degrees
                .Append(transform.DORotate(Vector3.zero, 0.25f))  // Rotate back to 0
                .Append(transform.DORotate(new Vector3(0, 0, 20f), 0.25f))  // Rotate 20 degrees
                .Append(transform.DORotate(Vector3.zero, 0.25f))  // Rotate back to 0
                .Append(transform.DOScale(1f, 0.25f))  // Scale back to normal
                .AppendInterval(2f)  // Wait for 2 seconds
                .SetLoops(-1);  // Loop infinitely
    }

    private void OnDestroy()
    {
        // Clean up tweens when object is destroyed
        DOTween.Kill(transform);
        // DOTween.Kill(transLight);
    }
}

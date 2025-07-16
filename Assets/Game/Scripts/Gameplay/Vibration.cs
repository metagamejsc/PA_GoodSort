using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Vibration : MonoBehaviour
{
    [SerializeField] private GameObject BGVibra;
    [SerializeField] private float vibrationStrength = 0.5f;
    [SerializeField] private float vibrationDuration = 0.5f;
    [SerializeField] private float rotationStrength = 5f; // Thêm biến cho độ xoay

    private Vector3 originalPosition;
    private Quaternion originalRotation; // Thêm biến lưu góc xoay ban đầu
    private Sequence vibrateSequence;
    public bool isStart = false;

    private void Start()
    {
        if (BGVibra != null)
        {
            originalPosition = BGVibra.transform.localPosition;
            originalRotation = BGVibra.transform.localRotation; // Lưu góc xoay ban đầu
            if (isStart)
            {
                StartVibration();
            }
        }
    }

    public void StartVibration(System.Action onComplete = null)
    {
        if (BGVibra == null) return;

        if (vibrateSequence != null && vibrateSequence.IsPlaying())
        {
            vibrateSequence.Kill();
        }

        vibrateSequence = DOTween.Sequence();

        // Thêm hiệu ứng rung
        vibrateSequence.Join(BGVibra.transform.DOShakePosition(
            vibrationDuration,
            vibrationStrength,
            10,
            90,
            false,
            true
        ));

        // Thêm hiệu ứng xoay
        if (isStart)
        {
            vibrateSequence.Join(BGVibra.transform.DOShakeRotation(
                        vibrationDuration,
                        rotationStrength,
                        10,
                        90,
                        true
                    ));
        }


        vibrateSequence.OnComplete(() =>
        {
            BGVibra.transform.localPosition = originalPosition;
            BGVibra.transform.localRotation = originalRotation; // Reset góc xoay
            onComplete?.Invoke();
        });
    }
    public void StartVibrationAtTransform(Transform targetTransform, System.Action onComplete = null)
    {
        if (targetTransform == null) return;

        // Store original position and rotation
        Vector3 targetOriginalPosition = targetTransform.localPosition;
        Quaternion targetOriginalRotation = targetTransform.localRotation;

        // Create new sequence
        Sequence targetSequence = DOTween.Sequence();

        // Add shake position effect
        targetSequence.Join(targetTransform.DOShakePosition(
            vibrationDuration,
            vibrationStrength,
            10,
            90,
            false,
            true
        ));

        // Add rotation effect
        targetSequence.Join(targetTransform.DOShakeRotation(
            vibrationDuration,
            rotationStrength,
            10,
            90,
            true
        ));

        // Reset position and rotation when complete
        targetSequence.OnComplete(() =>
        {
            targetTransform.localPosition = targetOriginalPosition;
            targetTransform.localRotation = targetOriginalRotation;
            onComplete?.Invoke();
        });
    }

    public void StopVibration()
    {
        if (vibrateSequence != null && vibrateSequence.IsPlaying())
        {
            vibrateSequence.Kill();
            BGVibra.transform.localPosition = originalPosition;
            BGVibra.transform.localRotation = originalRotation; // Reset góc xoay
        }
    }

    // Ví dụ cách gọi khi cần rung
    public void TriggerVibration()
    {
        StartVibration();
    }
}

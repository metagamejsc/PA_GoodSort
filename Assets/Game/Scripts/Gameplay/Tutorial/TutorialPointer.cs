using DG.Tweening;
using UnityEngine;

public class TutorialPointer : MonoBehaviour {
    [SerializeField] private Transform hand;

    private Sequence animSequence;

    public bool IsPlaying => gameObject.activeSelf;

    public void Show(ClassicLevelController levelController, Vector3 startPosition, Vector3 endPosition, float delay = 1f) {
        //gameObject.SetActive(false);

        Camera camera = Camera.main;

        animSequence?.Kill();

        animSequence = DOTween.Sequence();

        transform.position = startPosition;
        transform.localScale = Vector3.one;
        transform.localRotation = Quaternion.identity;
        hand.localRotation = Quaternion.identity;
        hand.localScale = Vector3.one;

        animSequence.AppendInterval(delay).AppendCallback(() => gameObject.SetActive(true));
        animSequence.AppendInterval(0.5f).Append(hand.DOScale(1, 0.4f).OnComplete(() => levelController.MouseDown(camera.WorldToScreenPoint(transform.position), ClassicLevelController.InputSource.Tutorial)));
        animSequence.Join(hand.DOLocalRotate(new Vector3(0, 0, 7.5f), 0.4f));
        animSequence.Append(transform.DOLocalMove(endPosition, 2.5f).OnUpdate(() => levelController.MouseMove(camera.WorldToScreenPoint(transform.position), ClassicLevelController.InputSource.Tutorial)));
        animSequence.Append(hand.DOScale(1, 0.4f));
        animSequence.Join(hand.DOLocalRotate(Vector3.zero, 0.4f).OnComplete(() => {
            //gameObject.SetActive(false);
            levelController.MouseUp(camera.WorldToScreenPoint(transform.position), ClassicLevelController.InputSource.Tutorial);
        }));

        animSequence.SetLoops(-1, LoopType.Restart);
    }

    public void Show() {
        gameObject.SetActive(true);

        animSequence?.Kill();

        animSequence = DOTween.Sequence();

        transform.localScale = Vector3.one;
        transform.localRotation = Quaternion.identity;
        hand.localPosition = new Vector3(25, -50, 0);
        hand.localRotation = Quaternion.identity;
        hand.localScale = Vector3.one;

        animSequence.Append(hand.DOLocalMove(Vector3.zero, 0.7f));
        animSequence.AppendInterval(0.5f).Append(hand.DOScale(0.85f, 0.4f));
        animSequence.Join(hand.DOLocalRotate(new Vector3(0, 0, 7.5f), 0.4f));
        animSequence.AppendInterval(1);
        animSequence.Append(hand.DOScale(1, 0.4f));

        animSequence.SetLoops(-1, LoopType.Restart);
    }

    public void Stop() {
        animSequence?.Kill();
        animSequence = null;
        gameObject.SetActive(false);
    }
}

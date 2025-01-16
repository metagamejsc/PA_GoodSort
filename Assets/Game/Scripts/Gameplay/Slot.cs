using HAVIGAME;
using UnityEngine;
using DG.Tweening;
using System;

public class Slot : DragItem {
    [SerializeField] private ElementView view;
    [SerializeField] private ElementView pendingView;

    private Cell cell;
    private Vector3 offsetBounce = new Vector3(1.125f, 0.875f, 1);
    private Vector3 offsetVfx = new Vector3(0, 0.5f, -1);

    public Cell Cell => cell;
    public bool IsEmpty => view.Instance == null;
    public ElementView View => view;
    public ElementView PendingView => pendingView;

    public void Initialize(Cell cell) {
        this.cell = cell;

        ResetPositions();

        view.ResetAll();
        pendingView.ResetAll();
    }

    public bool CanCollect(out ICollectable collectable)
    {
        view.Instance.transform.TryGetComponent<ICollectable>(out collectable);
        return collectable != null;
    }

    public void TakeElement(ElementItem elementItem, ElementData data, bool resetPosition = true) {
        view.TakeElement(elementItem, data, resetPosition);
        if(view != null && view.Instance != null)
        {
            view.Instance.PlayBounce(offsetBounce, 0.125f, 0.1f, Ease.Linear, false, () =>
            {

            });
        }
    }

    public ElementItem GiveUpElement() {
        ElementItem elementItem = view.Instance;
        view.GiveUpElement();
        return elementItem;
    }

    public void PushPendingElement() {
        if (pendingView.Instance != null) {
            ElementItem elementItem = pendingView.Instance;
            ElementData data = pendingView.Data;

            pendingView.GiveUpElement();

            view.TakeElement(elementItem, data, true);
            view.Instance.ShowNormalState();
        }
    }

    public void ChangeElement(int element) {
        if (ElementDatabase.Instance.TryGetDataById(element, out ElementData elementData)) {
            view.Change(elementData);
            view.Instance.ShowNormalState();
        }
        else {
            view.DestroyModel();
        }
    }

    public void ChangePendingElement(int element) {
        if (ElementDatabase.Instance.TryGetDataById(element, out ElementData elementData)) {
            pendingView.Change(elementData);
            pendingView.Instance.ShowDisabledState();
        }
        else {
            pendingView.DestroyModel();
        }
    }

    public void PlayCompleteAnimation(Action onCompleted = null) {
        if (view != null && view.Instance != null) {
            view.Instance.PlayBounce(offsetBounce, 0.125f, 0.1f, Ease.Linear, false, () =>
            {
                onCompleted?.Invoke();
            });
        } else {
            onCompleted?.Invoke();
        }
    }

    public void CompletedElement(int combo) {
        /*if (combo >= 10) {
            ConfigDatabase.Instance.VfxConfig.merge3.Play(view.Instance.GetBounds().center + offsetVfx, Quaternion.identity);
        } else if (combo >= 5) {
            ConfigDatabase.Instance.VfxConfig.merge2.Play(view.Instance.GetBounds().center + offsetVfx, Quaternion.identity);
        } else {
            ConfigDatabase.Instance.VfxConfig.merge.Play(view.Instance.GetBounds().center + offsetVfx, Quaternion.identity);
        }*/

        //var particle=ConfigDatabase.Instance.VfxConfig.merge.particles[0].Spawn(transform.position + offsetVfx);
        ConfigDatabase.Instance.VfxConfig.merge.Play(transform.position + offsetVfx, Quaternion.identity);
        //particle.Play();
        DestroyElement();
    }

    public void DestroyElement() {
        view.DestroyModel();
    }

    public void CompletedPendingElement() {
        ConfigDatabase.Instance.VfxConfig.merge.Play(pendingView.Instance.GetBounds().center + new Vector3(0, 0, -1), Quaternion.identity);

        DestroyPendingElement();
    }

    public void DestroyPendingElement() {
        pendingView.DestroyModel();
    }

    public void Destroy() {
        view.DestroyModel();
        pendingView.DestroyModel();
    }

    private void OnDrawGizmos() {
        if (view != null && view.Container != null && !view.Hidden) {
            Gizmos.color = Color.gray;
            Gizmos.DrawWireCube(view.Container.position + new Vector3(0, 0.9f, 0), new Vector3(0.9f, 1.8f, 0.75f));
            Gizmos.color = Color.white;
        }
        if (pendingView != null && pendingView.Container != null && !pendingView.Hidden) {
            Gizmos.color = Color.gray;
            Gizmos.DrawWireCube(pendingView.Container.position + new Vector3(0, 0.9f, 0), new Vector3(0.9f, 1.8f, 0.75f));
            Gizmos.color = Color.white;
        }
    }
}
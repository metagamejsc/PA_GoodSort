using UnityEngine;
using System.Collections.Generic;
using System;
using DG.Tweening;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class Cell : MonoBehaviour
{

    public static readonly IComparer<Cell> hintsComparer = new CellHintsComparer();
    public static readonly IComparer<Cell> amountComparer = new CellAmountComparer();
    public static readonly IComparer<Cell> slotComparer = new CellSlotComparer();
    public static readonly IComparer<Cell> yPositionComparer = new CellYPositionComparer();
    public static readonly IComparer<Cell> xPositionComparer = new CellXPositionComparer();

    public static readonly Vector3 offset = new Vector3(0, 0, 0.5f);

    [SerializeField] private Slot[] slots;
    [SerializeField] private CellExtension[] extensions;
    [SerializeField] public GameObject emptyObject;

    private bool canSelect = true;
    private float targetYPos;

    [Header("[Generate Settings]")]
    [SerializeField, Range(0, 3)] private int[] settings;

    private List<int[]> layerDatas = new List<int[]>(16);

    public List<int[]> LayerDatas => layerDatas;

    public int LayerCount => layerDatas.Count;

    public bool CanSelect => canSelect;

    public bool CanTakeElement
    {
        get
        {
            return slots.Length != 1;
        }
    }

    public bool IsLocked
    {
        get
        {
            return !HasElement;
        }
    }
    [ContextMenu("Create")]
    public void CreateX()
    {
        for (int i = 0; i < layerDatas.Count; i++)
        {
            Debug.LogError($"Layer {i}: {string.Join(", ", layerDatas[i])}");
        }
    }
    public bool IsEmpty
    {
        get
        {
            foreach (Slot slot in slots)
            {
                if (!slot.IsEmpty) return false;
            }
            return true;
        }
    }

    public bool HasElement
    {
        // get
        // {
        //     return true;
        // }

        get
        {
            foreach (Slot slot in slots)
            {
                if (!slot.IsEmpty) return true;
            }

            //emptyObject.SetActive(true);
            this.gameObject.SetActive(false);
            return false;
        }
    }

    public int Count
    {
        get
        {
            int result = 0;
            foreach (Slot slot in slots)
            {
                if (!slot.IsEmpty) result++;
            }

            return result;
        }
    }

    public bool IsFull
    {
        get
        {
            foreach (Slot slot in slots)
            {
                if (slot.IsEmpty) return false;

            }

            return true;
        }
    }

    public bool IsCompleted
    {
        get
        {
            if (slots.Length == 3)
            {
                if (!IsFull) return false;

                ElementData data = slots[0].View.Data;
                //print("data" + data.Id);

                for (int i = 1; i < slots.Length; i++)
                {
                    if (slots[i].View.Data != data) return false;
                }
                return true;
            }
            else
            {
                return false;
            }
        }
    }
    public int GetIDCell()
    {
        foreach (Slot slot in slots)
        {
            if (!slot.IsEmpty)
            {
                return slot.View.Data.Id;
            }
        }
        return 0; // Return 0 if all slots are empty

    }

    public int XPosInt
    {
        get
        {
            return (int)Mathf.FloorToInt(transform.localPosition.x);
        }
    }

    public int YPosInt
    {
        get
        {
            return (int)Mathf.FloorToInt(transform.localPosition.y);
        }
    }

    public float RealYPos
    {
        get
        {
            return targetYPos;
        }
    }

    public int[] Settings => settings;

    public Slot[] Slots => slots;


    public virtual void Initialize()
    {
        foreach (var item in slots)
        {
            item.Initialize(this);
        }

        layerDatas.Clear();

        foreach (var item in extensions)
        {
            item.Initialize(this);
        }

        targetYPos = this.transform.localPosition.y;
        ResetName();
    }

    public void ResetName()
    {
        this.gameObject.name = $"Cell ({XPosInt}:{YPosInt})";
    }

    #region ELEMENT MANIPULATE
    public Slot GetEmptySlot()
    {
        foreach (var item in slots)
        {
            if (item.IsEmpty) return item;
        }

        return null;
    }

    public ElementItem GiveUpElement(Slot slot)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == slot)
            {
                if (layerDatas.Count > 0 && i < layerDatas[0].Length)
                {
                    layerDatas[0][i] = 0;
                }
                return slots[i].GiveUpElement();
            }
        }

        return null;
    }

    public void TakeElement(Slot slot, ElementItem elementItem, ElementData data, bool resetPosition = true)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == slot)
            {
                if (LayerCount > 0)
                {
                    layerDatas[0][i] = data.Id;
                }
                else
                {
                    int[] newLayerData = new int[slots.Length];
                    newLayerData[i] = data.Id;
                    AddLayer(newLayerData);
                }
                slots[i].TakeElement(elementItem, data, resetPosition);
                break;
            }
        }
    }

    public void PushNextElements()
    {
        if (LayerCount >= 1)
        {
            RemoveLayerOnTop();
        }

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].PushPendingElement();
        }
        if (LayerCount >= 1)
        {


            if (LayerCount >= 2)
            {
                int[] pendingLayerData = GetLayer(1);
                for (int i = 0; i < slots.Length; i++)
                {
                    slots[i].ChangePendingElement(pendingLayerData[i]);
                }
            }
        }
    }

    public void FillElements()
    {
        if (LayerCount >= 2)
        {
            int[] currentLayerData = GetLayerOnTop();
            int[] pendingLayerData = GetLayer(1);

            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].ChangeElement(currentLayerData[i]);
                slots[i].ChangePendingElement(pendingLayerData[i]);
            }
        }
        else if (LayerCount >= 1)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                int[] currentLayerData = GetLayerOnTop();
                slots[i].ChangeElement(currentLayerData[i]);
                slots[i].DestroyPendingElement();
            }
        }
        else
        {
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].DestroyElement();
                slots[i].DestroyPendingElement();
            }
        }
    }

    public void DestroyElements()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].DestroyElement();
        }
    }

    public void DestroyPendingElements()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].DestroyPendingElement();
        }
    }

    public void DestroyAllElements()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].DestroyElement();
            slots[i].DestroyPendingElement();
        }
    }

    public void CompletedElements(int combo)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].CompletedElement(combo);
        }
    }

    public void PlayCompleteAnimation(Action onCompleted = null)
    {
        canSelect = false;
        slots[0].PlayCompleteAnimation(() =>
        {
            canSelect = true;
            onCompleted?.Invoke();
        });

        for (int i = 1; i < slots.Length; i++)
        {
            slots[i].PlayCompleteAnimation();
        }
    }

    Sequence moveSequence;
    Tween moveDown;
    public static readonly float speed = 5;


    public void Destroy()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
            {
                slots[i].Destroy();
            }
        }

        foreach (var item in extensions)
        {
            item.Destroy();
        }

        gameObject.SetActive(false);
    }
    #endregion

    #region LAYER
    public virtual void AddLayer(int[] layerData)
    {
        layerDatas.Add(layerData);

        UpdateExtension();
    }

    public int[] GetLayerOnTop()
    {
        int[] result = layerDatas[0];
        return result;
    }

    public int[] GetLayer(int index)
    {
        int[] result = layerDatas[index];
        return result;
    }

    public int GetElementCountInLayer(int index)
    {
        int result = 0;
        foreach (var item in layerDatas[index])
        {
            if (item != 0)
            {
                result++;
            }
        }

        return result;
    }

    public virtual void RemoveLayerOnTop()
    {
        layerDatas.RemoveAt(0);

        UpdateExtension();
    }

    public virtual void ClearAllLayer()
    {
        layerDatas.Clear();

        UpdateExtension();
    }
    #endregion

    public virtual void SetupSettings(int[] settings)
    {
        this.settings = settings;

        UpdateExtension();
    }

    public virtual void UpdateExtension()
    {
        foreach (var item in extensions)
        {
            item.OnUpdate();
        }
    }

    // private void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.green;
    //     Gizmos.DrawCube(transform.position, new Vector3(0.25f, 0.25f, 0.25f));

    //     Gizmos.color = Color.red;
    //     foreach (var item in slots)
    //     {
    //         Gizmos.DrawCube(item.transform.position, new Vector3(0.25f, 0.25f, 0.25f));
    //     }
    // }

#if UNITY_EDITOR
    [CustomEditor(typeof(Cell))]
    private class CellEditor : Editor
    {
        private Cell cell;

        private void OnEnable()
        {
            cell = (Cell)target;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            int total = 0;

            foreach (var item in cell.Settings)
            {
                total += item;
            }

            GUILayout.Space(10);

            GUILayout.Label($"Total: {total}", EditorStyles.centeredGreyMiniLabel);
        }
    }
#endif

    #region COMPARER
    private class CellHintsComparer : IComparer<Cell>
    {
        public int Compare(Cell x, Cell y)
        {
            bool xFull = x.IsFull;
            bool yFull = y.IsFull;

            if (xFull && yFull)
            {
                return 0;
            }
            else if (xFull)
            {
                return 1;
            }
            else if (yFull)
            {
                return -1;
            }
            else
            {
                bool xEmpty = x.IsEmpty;
                bool yEmpty = y.IsEmpty;

                if (xEmpty && yEmpty)
                {
                    return 0;
                }
                else if (xEmpty)
                {
                    return 1;
                }
                else if (yEmpty)
                {
                    return -1;
                }
                else
                {
                    bool xHasDuplicate = HasDuplicate(x);
                    bool yHasDuplicate = HasDuplicate(y);

                    if (xHasDuplicate && yHasDuplicate)
                    {
                        return 0;
                    }
                    else if (xHasDuplicate)
                    {
                        return -1;
                    }
                    else if (yHasDuplicate)
                    {
                        return 1;
                    }
                    else
                    {
                        int xLayerCount = x.LayerCount;
                        int yLayerCount = y.LayerCount;

                        if (xLayerCount >= 2 && yLayerCount >= 2)
                        {
                            int xCount = x.Count;
                            int yCount = y.Count;

                            return xCount.CompareTo(yCount);

                        }
                        else if (xLayerCount >= 2)
                        {
                            return 1;
                        }
                        else if (yLayerCount >= 2)
                        {
                            return -1;
                        }
                        else
                        {
                            int xCount = x.Count;
                            int yCount = y.Count;

                            return xCount.CompareTo(yCount);
                        }
                    }
                }
            }
        }

        private bool HasDuplicate(Cell cell)
        {
            if (cell.LayerCount > 0)
            {
                int id = 0;
                var layerData = cell.layerDatas[0];
                for (int i = 0; i < layerData.Length; i++)
                {
                    if (layerData[i] != 0)
                    {
                        if (id == 0)
                        {
                            id = layerData[i];
                        }
                        else if (id == layerData[i])
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }

    private class CellAmountComparer : IComparer<Cell>
    {
        public int Compare(Cell x, Cell y)
        {
            int xLayerCount = x.LayerCount;
            int yLayerCount = y.LayerCount;

            if (xLayerCount >= 2 && yLayerCount >= 2)
            {
                int xCount = x.Count;
                int yCount = y.Count;

                return yCount.CompareTo(xCount);
            }
            else if (xLayerCount >= 2)
            {
                return 1;
            }
            else if (yLayerCount >= 2)
            {
                return -1;
            }
            else
            {
                int xCount = x.Count;
                int yCount = y.Count;

                return yCount.CompareTo(xCount);
            }
        }
    }

    private class CellSlotComparer : IComparer<Cell>
    {
        public int Compare(Cell x, Cell y)
        {
            int xSlotCount = x.Slots.Length;
            int ySlotCount = y.Slots.Length;

            return xSlotCount.CompareTo(ySlotCount);
        }
    }

    public class CellXPositionComparer : IComparer<Cell>
    {
        public int Compare(Cell x, Cell y)
        {
            int xPosition = (int)x.transform.position.x;
            int yPosition = (int)y.transform.position.x;

            return xPosition.CompareTo(yPosition);
        }
    }

    private class CellYPositionComparer : IComparer<Cell>
    {
        public int Compare(Cell x, Cell y)
        {
            int xPosition = (int)x.transform.position.y;
            int yPosition = (int)y.transform.position.y;

            return xPosition.CompareTo(yPosition);
        }
    }
    #endregion
}

public abstract class CellExtension : MonoBehaviour
{
    private Cell cell;

    public Cell Cell => cell;

    public virtual void Initialize(Cell cell)
    {
        this.cell = cell;
    }

    public abstract void OnUpdate();
    public abstract void Destroy();
}
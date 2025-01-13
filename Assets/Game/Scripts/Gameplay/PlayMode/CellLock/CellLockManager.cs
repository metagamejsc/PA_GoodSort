using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CellLockManager : MonoBehaviour
{
    [SerializeField] private List<CellLock> cellLocks;
    private Queue<CellLock> cellLockQueue;

    private void Awake()
    {
        if (cellLocks != null)
        {
            cellLockQueue = new Queue<CellLock>(cellLocks);
        }
        Init();
    }

    public void Init()
    {
        cellLocks.Reverse();
        currentIndex = cellLocks.Count - 1;

        foreach (var cellLock in cellLocks)
        {
            cellLock.Init(this);
        }
    }

    public void SetCellLocks(List<CellLock> cellLocks)
    {
        this.cellLocks = cellLocks;

        foreach(CellLock cellLock in cellLocks)
        {
            Cell cell = cellLock.transform.parent.GetComponent<Cell>();
            if(cell == null) continue;

            cellLock.name = $"({cell.XPosInt}; {cell.YPosInt})";
        }
    }

    private void Start()
    {
        //EventDispatcher.AddListener<GameEvent.LevelInfomationChanged>(OnLevelInfomationChanged);
    }

    private void OnDestroy()
    {
        //EventDispatcher.RemoveListener<GameEvent.LevelInfomationChanged>(OnLevelInfomationChanged);
    }

    //private void OnLevelInfomationChanged(GameEvent.LevelInfomationChanged changed)
    //{
    //    if (changed.Slots == null) return;
    //    if(cellLocks == null) return;
    //    if (cellLockQueue.IsNullOrEmpty()) return;

    //    // Find next locked cell. If can't find it => return;
    //    CellLock nextCellLock = cellLockQueue.Peek();
    //    while(!nextCellLock.IsLocked)
    //    {
    //        cellLockQueue.Dequeue();
    //        if (cellLockQueue.Count == 0) return;

    //        nextCellLock = cellLockQueue.Peek();
    //    }

    //    // Break it
    //    bool isBreaked = nextCellLock.Break();
    //    if (isBreaked)
    //    {
    //        cellLockQueue.Dequeue();
    //    }
    //}

    [SerializeField] private int currentIndex = 0;
    /*
    private void OnLevelInfomationChanged(GameEvent.LevelInfomationChanged changed)
    {
        if (changed.Slots == null) return;
        if (cellLocks.IsNullOrEmpty()) return;
        if(currentIndex < 0) currentIndex = cellLocks.Count - 1;

        // Find next locked cell. If can't find it => return;
        CellLock nextCellLock = cellLocks[currentIndex];
        while (!nextCellLock.IsLocked)
        {
            cellLocks.RemoveAt(currentIndex--);
            if (cellLocks.Count == 0) return;

            nextCellLock = cellLocks[currentIndex];
        }

        while(!IsCanBreak(nextCellLock))
        {
            currentIndex--;
            if(currentIndex < 0) return;
            nextCellLock = cellLocks[currentIndex];

            if(!nextCellLock.IsLocked)
            {
                cellLocks.RemoveAt(currentIndex);
                if(cellLocks.Count == 0) return;

                continue;
            }
        }


        // Break it
        bool isBreaked = nextCellLock.Break();
        if (isBreaked)
        {
            cellLocks.RemoveAt(currentIndex);
            currentIndex = cellLocks.Count - 1;
        }
    }
    */

    private bool IsCanBreak(CellLock cellLock)
    {
        return false;
        /*ClassicLevelController classicLevelController = GameController.Instance.LevelController as ClassicLevelController;
        return classicLevelController.Generator.Bounds.Contains((Vector2)cellLock.transform.position);*/

    }

    public void ResestQueue()
    {
        currentIndex = cellLocks.Count - 1;
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(CellLockManager))]
    public class CellClockManagerEditor : Editor
    {
        private CellLockManager cellLockManager;
        private void OnEnable()
        {
            cellLockManager = target as CellLockManager;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if(GUILayout.Button("INIT REF"))
            {
                CellLock[] cellLocks = cellLockManager.transform.root.GetComponentsInChildren<CellLock>(includeInactive: false);
                cellLockManager.SetCellLocks(new List<CellLock>(cellLocks));
            }
        }
    }
#endif
}

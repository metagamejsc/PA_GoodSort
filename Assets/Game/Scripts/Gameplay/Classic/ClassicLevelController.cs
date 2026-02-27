using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HAVIGAME;
using UnityEngine;
using Random = UnityEngine.Random;

public class ClassicLevelController : LevelController, IPlayerInputListener
{
    [SerializeField] protected LevelGenerator generator;
    [SerializeField] protected Raycaster raycaster;


    public List<Cell> cells;
    public List<Cell> cellsCaculateBound;
    public Cell tutorialCellA ;
    public Cell tutorialCellB ;
    protected Slot draggingSlot;
    protected Slot highlightSlot;
    protected ParticleSystem highlightVFX;
    protected LevelInfomation infomation;
    private int boosterUsed;
    protected bool isUsingBooster;
    protected bool isResolving;
    protected float startedTime;
    protected int totalMove;
    protected bool isWon = false;
    protected Dictionary<int, int> dictBooster;
    public PlayerInputHandler playerInputHandler;
    public int countMoveCurrent = 0;

    public LevelInfomation Infomation => infomation;

    public Raycaster Raycaster => raycaster;
    public LevelGenerator Generator => generator;
    public List<Cell> Cells => cells;
    public bool IsResolving => isResolving;
    public bool IsUsingBooster => isUsingBooster;
    private bool isBubbleMiniLevel = false;
    private Action onBubbleMiniWin;
    private Action onBubbleMiniLose;

    [SerializeField] private List<Cell> miniLevelCells; // đúng 3 cells dùng cho mini-level
    [SerializeField] private int miniLevelMoveLimit = 20; // tùy bạn
    public int BoosterUsed => boosterUsed;
    public int TotalMove
    {
        get { return totalMove; }
        set
        {
            totalMove = value;

        }
    }

    public bool CanStartCountDown
    {
        get
        {
            return false;
        }
    }
    #region OVERRIDE
    public override void Initilaze(LoadLevelOption option, LevelController parent)
    {
        base.Initilaze(option, parent);

        this.isResolving = false;

        dictBooster = new Dictionary<int, int>();

        //cells = generator.CellTilemap.GetComponentsInChildren<Cell>().ToList();

        foreach (Cell cell in cells)
        {
            cell.Initialize();
        }
        generator.Generate(cells);
        generator.UpdateBounds(cellsCaculateBound);
        //CameraController.Instance.UpdateCamera(generator.Bounds);

        OnStartLevel();
    }
    [ContextMenu("UpdateCamera")]
    public void UpdateCamera()
    {
        CameraController.Instance.UpdateCamera(generator.Bounds);
    }
    void SetupTutorialCells(Cell cellA, Cell cellB, int elementId)
    {
        // clear hết element đang có
        cellA.DestroyAllElements();
        cellB.DestroyAllElements();

        // đảm bảo mỗi cell chỉ có 3 slot
        Slot[] slotsA = cellA.Slots.Take(2).ToArray();
        Slot[] slotsB = cellB.Slots.Take(2).ToArray();

        ElementData data = ElementDatabase.Instance.GetDataById(elementId);

        // fill 3 item giống nhau cho cell A
        foreach (var slot in slotsA)
        {
            ElementItem item = Instantiate(
                data.Prefab,
                slot.View.Container.position,
                Quaternion.identity,
                Generator.ElementsContainer
            );

            slot.Cell.TakeElement(slot, item, data, false);
        }

        // fill 3 item giống nhau cho cell B
        foreach (var slot in slotsB)
        {
            ElementItem item = Instantiate(
                data.Prefab,
                slot.View.Container.position,
                Quaternion.identity,
                Generator.ElementsContainer
            );

            slot.Cell.TakeElement(slot, item, data, false);
        }
    }

    public override void StartLevel()
    {
        base.StartLevel();
    }

    private void Awake()
    {
        /*foreach (Cell cell in cells) {
            cell.Initialize();
        }
        generator.Generate(cells);

        CameraController.Instance.UpdateCamera(generator.Bounds);*/
    }

    private void Start()
    {
        //LoadLevelOption levelOption = LoadLevelOption.Create(1, null, null);
        //Initilaze(levelOption, null);
    }
    [ContextMenu("OnStartLevel")]
    protected override void OnStartLevel()
    {
        base.OnStartLevel();
        startedTime = Time.time;
        TotalMove = 0;
        int tutorialElementId = 101;
        
        //infomation.OnStarted();

        //bagColllector = new BagColllector(gamePanel.ElementSpecialView);


        SetInputSource(playerInputHandler);

        FillElements();

        SetupTutorialCells(tutorialCellA, tutorialCellB, tutorialElementId);
        int seconds = generator.Duration;

        StartCountdown(seconds);
        PauseCountdown(false);


    }



    public void SetInputSource(PlayerInputHandler playerInputHandler)
    {
        playerInputHandler.SetListener(this);
        playerInputHandler.active = true;
    }

    private void StatUsingBoosterStart()
    {
        List<int> boosters = Option.StartupBoosters;
        if (boosters.Count > 0)
        {
            List<Booster> startupBoosters = new List<Booster>(boosters.Count);


            startupBoosters.Sort(Booster.comparer);
            StartCoroutine(IEUseStartupBoosters(startupBoosters, HandleLevelStart));
        }
        else
        {
            HandleLevelStart();
        }
    }

    private void HandleLevelStart()
    {

        /*switch (GameData.Classic.LevelUnlocked) {
            case 1:
                CheckShowTutorial(0.25f);
                break;
            case 2:
                if (!GameData.Classic.IsBoosterUnlocked(ItemID.SmallHammerBooster)) {
                    GameData.Classic.UnlockBooster(ItemID.SmallHammerBooster);
                    NotifyPopupManager.Instance.PushNotifyUnlockBooster(ItemID.SmallHammerBooster, null);
                }
                break;
            case 3:
                if (!GameData.Classic.IsBoosterUnlocked(ItemID.MagicWandBooster)) {
                    GameData.Classic.UnlockBooster(ItemID.MagicWandBooster);
                    NotifyPopupManager.Instance.PushNotifyUnlockBooster(ItemID.MagicWandBooster, null);
                }
                break;
            case 4:
                if (!GameData.Classic.IsBoosterUnlocked(ItemID.TimeFreezeBooster)) {
                    GameData.Classic.UnlockBooster(ItemID.TimeFreezeBooster);
                    NotifyPopupManager.Instance.PushNotifyUnlockBooster(ItemID.TimeFreezeBooster, null);
                }
                break;
            case 5:
                if (!GameData.Classic.IsBoosterUnlocked(ItemID.RerollBooster)) {
                    GameData.Classic.UnlockBooster(ItemID.RerollBooster);
                    NotifyPopupManager.Instance.PushNotifyUnlockBooster(ItemID.RerollBooster, null);
                }
                break;
            default:
                break;
        }*/

    }

    public override void WinLevel(bool isWinBySkip = false)
    {
        base.WinLevel(isWinBySkip);
        LunaManager.ins.ShowWinCard();
    }

    protected override void OnWinLevel(bool isWinBySkip = false)
    {
        base.OnWinLevel(isWinBySkip);

        Debug.Log("OnWinLevel");
        if (isBubbleMiniLevel)
        {
            Debug.Log("Win mini level");
            isBubbleMiniLevel = false;

            // Ẩn level mini
            gameObject.SetActive(false);

            onBubbleMiniWin?.Invoke();
            onBubbleMiniWin = null;
            onBubbleMiniLose = null;
        }
    }

    public override void LoseLevel()
    {
        base.LoseLevel();
       
    }
    protected override void OnLoseLevel()
    {
        base.OnLoseLevel();
        if (isBubbleMiniLevel)
        {
            isBubbleMiniLevel = false;

            gameObject.SetActive(false);

            onBubbleMiniLose?.Invoke();
            onBubbleMiniWin = null;
            onBubbleMiniLose = null;
        }
        LunaManager.ins.ShowEndCard();
    }

    public int GetBoosterUsed(int boosterId)
    {
        if (!dictBooster.ContainsKey(boosterId))
            return 0;
        return dictBooster[boosterId];
    }

    public override void DestroyLevel()
    {
        base.DestroyLevel();

    }

    protected override void OnDestroyLevel()
    {
        base.OnDestroyLevel();


        foreach (var item in cells)
        {
            item.Destroy();
        }

        if (highlightVFX != null)
        {
            highlightVFX.Recycle();
            highlightVFX = null;
        }
        CheckHideTutorial();


        Time.timeScale = 1;


    }
    #endregion

    #region TUTORIAL CHECK
    private void CheckShowTutorial(float delay = 1)
    {

    }

    private void CheckHideTutorial()
    {
        /*if (tutorial != null) {
            tutorial.StopTutorial();

            if (draggingSlot != null) {
                draggingSlot.EndMove(draggingSlot.DragTarget.position);

                GiveBackElement(draggingSlot);

                if (highlightVFX != null) {
                    highlightVFX.Recycle();
                    highlightVFX = null;
                }

                highlightSlot = null;
                draggingSlot = null;
            }
        }*/
    }
    #endregion

    #region INPUT
    public void OnPointerDown(Vector3 screenPoint)
    {
        MouseDown(screenPoint, InputSource.Player);
    }

    public void OnPointerMove(Vector3 screenPoint)
    {
        MouseMove(screenPoint, InputSource.Player);
    }

    public void OnPointerUp(Vector3 screenPoint)
    {
        MouseUp(screenPoint, InputSource.Player);
    }

    public void OnPointerClick(Vector3 screenPoint)
    {

    }

    public void MouseDown(Vector3 screenPoint, InputSource inputSource)
    {
        switch (inputSource)
        {
            case InputSource.Player:
                CheckHideTutorial();
                break;
            case InputSource.Tutorial:
                break;
            default:
                break;
        }
        
        if (IsUsingBooster) return;

        if (draggingSlot != null) return;

        if (raycaster.ScreenRaycast(screenPoint, out RaycastHit hit))
        {
            Slot hitSlot = hit.collider.GetComponent<Slot>();
            if (hitSlot.Cell.isSoldOut)
            {
                return;
            }
            if (hitSlot != null)
            {
                if (!hitSlot.Cell.CanSelect)
                {
                    return;
                }
                if (hitSlot.Cell.IsLocked)
                {
                    /*OnCellLockClick(() => {
                        hitSlot.Cell.CellLock.Break(true);
                    });*/
                }
                else if (hitSlot.IsEmpty)
                {

                }
                else if (!hitSlot.IsEmpty && !hitSlot.Cell.IsLocked)
                {
                    draggingSlot = hitSlot;
                    highlightSlot = draggingSlot;

                    Vector3 hitPoint = draggingSlot.DragTarget.position;
                    raycaster.PlaneRaycast(screenPoint, out hitPoint);

                    draggingSlot.BeginMove(hitPoint);
                    ConfigDatabase.Instance.AudioConfig.pickElement.Play();
                }
            }
            else
            {
                highlightSlot = null;
            }
        }
        else
        {
            highlightSlot = null;
        }

        if (highlightSlot != null)
        {
            if (highlightVFX == null) highlightVFX = ConfigDatabase.Instance.VfxConfig.dragHighlight.Play(highlightSlot.transform.position + new Vector3(0, 0.05f, 0));
            else highlightVFX.transform.position = highlightSlot.transform.position + new Vector3(0, 0.05f, 0);

            highlightVFX.transform.SetParent(highlightSlot.transform, true);

        }
        else
        {
            if (highlightVFX != null)
            {
                highlightVFX.Recycle();
                highlightVFX = null;
            }
        }

        if (draggingSlot == null)
        {
            CheckShowTutorial();
        }
    }

    public void MouseMove(Vector3 screenPoint, InputSource inputSource)
    {
        if (draggingSlot == null) return;
        Vector3 hitPoint = draggingSlot.DragTarget.position;
        raycaster.PlaneRaycast(screenPoint, out hitPoint);
        draggingSlot.Move(hitPoint);

        Vector3 worldPoint = draggingSlot.DragTarget.position + new Vector3(0, 0.75f, 0);

        Slot cacheHighlightSlot = highlightSlot;

        if (raycaster.WorldRaycast(hitPoint, out RaycastHit hit))
        {
            Slot hitSlot = hit.collider.GetComponent<Slot>();
            if (hitSlot.Cell.isSoldOut)
            {
                return;
            }
            if (hitSlot != null && hitSlot != draggingSlot && !hitSlot.Cell.IsLocked && hitSlot.Cell.CanTakeElement)
            {
                if (hitSlot.IsEmpty)
                {
                    highlightSlot = hitSlot;
                }
                else
                {
                    Slot anyEmptySlot = hitSlot.Cell.GetEmptySlot();

                    if (anyEmptySlot != null)
                    {
                        highlightSlot = anyEmptySlot;
                    }
                    else
                    {
                        highlightSlot = draggingSlot;
                    }
                }
            }
            else
            {
                highlightSlot = draggingSlot;
            }
        }
        else
        {
            highlightSlot = draggingSlot;
        }

        if (cacheHighlightSlot != highlightSlot)
        {
            if (highlightSlot != null)
            {
                if (highlightVFX == null) highlightVFX = ConfigDatabase.Instance.VfxConfig.dragHighlight.Play(highlightSlot.transform.position + new Vector3(0, 0.05f, 0));
                else highlightVFX.transform.position = highlightSlot.transform.position + new Vector3(0, 0.05f, 0);

                highlightVFX.transform.SetParent(highlightSlot.transform, true);
            }
            else
            {
                if (highlightVFX != null)
                {
                    highlightVFX.Recycle();
                    highlightVFX = null;
                }
            }
        }
    }

    public void MouseUp(Vector3 screenPoint, InputSource inputSource)
    {
        if (draggingSlot == null) return;

        if (countMoveCurrent >= LunaManager.ins.countMove)
        {
            LunaManager.ins.ShowEndCard();
        }
        switch (inputSource)
        {
            case InputSource.Player:
                CheckShowTutorial();
                break;
            case InputSource.Tutorial:
                draggingSlot.EndMove(draggingSlot.DragTarget.position);

                GiveBackElement(draggingSlot);

                if (highlightVFX != null)
                {
                    highlightVFX.Recycle();
                    highlightVFX = null;
                }

                highlightSlot = null;
                draggingSlot = null;
                return;
            default:
                break;
        }

        countMoveCurrent++;
        Vector3 hitPoint = draggingSlot.DragTarget.position;
        raycaster.PlaneRaycast(screenPoint, out hitPoint);

        draggingSlot.EndMove(hitPoint);
        ConfigDatabase.Instance.AudioConfig.dropElement.Play();

        Vector3 worldPoint = draggingSlot.DragTarget.position + new Vector3(0, 0.75f, 0);

        if (raycaster.WorldRaycast(hitPoint, out RaycastHit hit))
        {
            Slot hitSlot = hit.collider.GetComponent<Slot>();

            if (hitSlot != null && hitSlot != draggingSlot && !hitSlot.Cell.IsLocked && hitSlot.Cell.CanTakeElement)
            {
                if (hitSlot.IsEmpty)
                {
                    draggingSlot.ResetPositions();
                    SwitchElement(draggingSlot, hitSlot);
                }
                else
                {
                    Slot anyEmptySlot = hitSlot.Cell.GetEmptySlot();

                    if (anyEmptySlot != null)
                    {
                        draggingSlot.ResetPositions();
                        SwitchElement(draggingSlot, anyEmptySlot);
                    }
                    else
                    {
                        GiveBackElement(draggingSlot);
                    }
                }
            }
            else
            {
                GiveBackElement(draggingSlot);
            }
        }
        else
        {
            GiveBackElement(draggingSlot);
        }

        if (highlightVFX != null)
        {
            highlightVFX.Recycle();
            highlightVFX = null;
        }

        highlightSlot = null;
        draggingSlot = null;
    }
    #endregion

    #region CHEAT
#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            WinLevel();
        }
        else if (Input.GetKeyDown(KeyCode.L))
        {
            LoseLevel();
        }
    }
#endif
    #endregion

    public void StartBubbleMiniLevel(int defaultItemId, int bubbleItemId, int numberOfCells, System.Action onWin, System.Action onLose)
    {
        isBubbleMiniLevel = true;
        onBubbleMiniWin = onWin;
        onBubbleMiniLose = onLose;

        countMoveCurrent = 0;
        isResolving = false;
        isUsingBooster = false;

        gameObject.SetActive(true);

        PrepareMiniLevel(defaultItemId, bubbleItemId);
    }
    private void PrepareMiniLevel(int itemAId, int itemBId)
{
    // chọn nguồn cell cho mini level
    List<Cell> targetCells = (miniLevelCells != null && miniLevelCells.Count >= 3) ? miniLevelCells : cells.Take(3).ToList();

    if (targetCells.Count < 3)
    {
        Debug.LogError("Mini level requires at least 3 cells.");
        return;
    }

    // Init cell nếu cần
    foreach (var c in targetCells)
    {
        c.Initialize();
        c.DestroyAllElements();
        c.ClearAllLayer();
        c.gameObject.SetActive(true);

        // reset soldout visual nếu bạn có method riêng thì gọi method đó
        c.isSoldOut = false;
    }

    // Fill pattern:
    // Cell1: A A _
    // Cell2: B B _
    // Cell3: A B _
    SetupCellTopLayer_2Items(targetCells[0], itemAId, itemAId);
    SetupCellTopLayer_2Items(targetCells[1], itemBId, itemBId);
    SetupCellTopLayer_2Items(targetCells[2], itemAId, itemBId);

    // Nếu chỉ muốn đúng 3 cell được dùng, có thể ẩn các cell khác
    foreach (var c in cells)
    {
        if (!targetCells.Contains(c))
        {
            c.DestroyAllElements();
            c.ClearAllLayer();
            c.gameObject.SetActive(false);
        }
    }

    // camera bounds nếu cần (nên truyền list 3 cell vào UpdateBounds)
    generator.UpdateBounds(targetCells);
    //CameraController.Instance.UpdateCamera(generator.Bounds);

    // bật input
    SetInputSource(playerInputHandler);

    // countdown nếu cần
    // StartCountdown(generator.Duration);
    // PauseCountdown(false);
}

private void SetupCellTopLayer_2Items(Cell cell, int firstItemId, int secondItemId)
{
    if (cell == null) return;

    int slotCount = cell.Slots.Length;
    if (slotCount < 3)
    {
        Debug.LogWarning($"Cell {cell.name} has less than 3 slots. Pattern AA_/BB_/AB_ expects 3 slots.");
    }

    int[] topLayer = new int[slotCount];
    // để trống mặc định = 0
    if (slotCount > 0) topLayer[0] = firstItemId;
    if (slotCount > 1) topLayer[1] = secondItemId;

    cell.AddLayer(topLayer);
    cell.FillElements();
}
    private void StartCountdown(int seconds)
    {


    }

    protected virtual void SwitchElement(Slot from, Slot to)
    {
        TotalMove++;
        ElementData data = from.View.Data;
        ElementItem elementItem = from.Cell.GiveUpElement(from);

        to.Cell.TakeElement(to, elementItem, data, true);

        if (from.Cell.IsEmpty)
        {
            from.Cell.PushNextElements();
        }

        if (to.Cell.IsCompleted)
        {
            ResloveElements(to.Cell);
        }
        else
        {
            CheckWinLose();
        }
    }

    protected virtual void GiveBackElement(Slot slot)
    {
        if (slot.Cell.IsCompleted)
        {
            TotalMove++;
            ResloveElements(slot.Cell);
        }
        else
        {
            if (slot != null && slot.View != null && slot.View.Instance != null)
            {
                slot.View.Instance.PlayBounce(new Vector3(1.125f, 0.875f, 1), 0.125f, 0.1f, Ease.Linear, false, () =>
                {
                });
            }
        }
    }

    protected virtual void ResloveElements(Cell cell, Action onCompleteAnimReslove = null)
    {
        //ConfigDatabase.Instance.AudioConfig.mergeElement.Play();
        int a = Random.Range(0, ConfigDatabase.Instance.VfxConfig.mergeComboText.Length);
        ConfigDatabase.Instance.VfxConfig.mergeComboText[a].Play(cell.transform.position + new Vector3(0, 0f, -1f));
        isResolving = true;
        Debug.Log("ResloveElements");
        cell.PlayCompleteAnimation(() =>
        {
            Debug.Log("PlayCompleteAnimation");
            //infomation.OnResolved(cell.Slots);

            cell.CompletedElements(0);
            cell.PushNextElements();

            isResolving = false;

            onCompleteAnimReslove?.Invoke();
            CheckWinLose();
        });
    }

    protected virtual void CollectSpecialElement(Slot slot)
    {
        slot.Cell.GiveUpElement(slot);
        if (slot.Cell.IsEmpty)
        {
            slot.Cell.PushNextElements();
        }
        CheckWinLose();
    }

    protected virtual void CheckWinLose()
    {
        if (IsResolving) return;
        Debug.Log("CheckWinLose");
        if (IsAllCellCompletedOrEmpty())
        {
            Debug.Log("IsAllCellCompleted");
            WinLevel();
        }
        else if (IsAllCellFull())
        {

            LoseLevel();
        }
    }

    protected bool IsAllCellFull()
    {
        foreach (var item in cells)
        {
            if (item.IsLocked) continue;
            if (!item.IsFull) return false;
        }

        return true;
    }

    protected bool IsAllCellEmpty()
    {
        // foreach (var item in cells) {
        //     if (item.HasElement) return false;
        // }
        // return true;
        int countSoldOut = 0;
        foreach (var item in cells)
        {
            if (!item.HasElement)
            {
                countSoldOut++;
                if (countSoldOut >= LunaManager.ins.numberSoldOut)
                {

                    LunaManager.ins.ShowEndCard();
                }
            }
        }
        foreach (var item in cells)
        {
            if (item.HasElement) return false;
        }
        return true;
    }
    protected bool IsAllCellCompletedOrEmpty()
    {
        foreach (var item in cells)
        {
            if (!item.IsCompleted && !item.IsEmpty) return false;
        }
        return true;
    }

    public void OnFocus(bool isFocus)
    {
        if (!isFocus && draggingSlot != null)
        {

            draggingSlot.EndMove(draggingSlot.DragTarget.position);

            if (highlightVFX != null)
            {
                highlightVFX.Recycle();
                highlightVFX = null;
            }

            highlightSlot = null;
            draggingSlot = null;

            CheckHideTutorial();
        }
        else
        {
            CheckShowTutorial();
        }

        if (isFocus)
        {
            ResumeCountdown(false);
        }
        else
        {
            PauseCountdown(false);
        }
    }

    public void FillElements()
    {
        foreach (var item in cells)
        {
            item.FillElements();
        }
    }

    protected virtual void SetUpSpecialElements(bool isActive = false)
    {
        if (isActive)
        {
            FillSpecialElements();
        }
    }

    protected virtual void FillSpecialElements()
    {
        List<ElementView> emptyElementView = new List<ElementView>();
        List<ElementView> emptyPendingElementView = new List<ElementView>();
        foreach (var cell in cells)
        {
            foreach (Slot slot in cell.Slots)
            {
                if (!slot.View.HasElement)
                {
                    emptyElementView.Add(slot.View);
                }

                if (!slot.PendingView.HasElement)
                {
                    emptyPendingElementView.Add(slot.PendingView);
                }
            }
        }


        int specialElementCount = Mathf.Min(3, emptyElementView.Count + emptyPendingElementView.Count);

        int indexFront = 0;
        int indexPending = 0;
        /*for (int i = 0; i < specialElementCount; i++) {
            if (RandomHelper.Chance(60)) {
                if(indexFront < emptyElementView.Count)
                {
                    emptyElementView[indexFront].Change(ElementSpecialDatabase.Instance.GetDataById(0));
                    emptyElementView[indexFront].Instance.ShowNormalState();
                    indexFront++;
                }
                else
                {
                    emptyPendingElementView[indexPending].Change(ElementSpecialDatabase.Instance.GetDataById(0));
                    emptyPendingElementView[indexPending].Instance.ShowDisabledState();
                    indexPending++;
                }
            } else {
                if(indexPending < emptyPendingElementView.Count)
                {
                    emptyPendingElementView[indexPending].Change(ElementSpecialDatabase.Instance.GetDataById(0));
                    emptyPendingElementView[indexPending].Instance.ShowDisabledState();
                    indexPending++;
                }
                else
                {
                    emptyElementView[indexFront].Change(ElementSpecialDatabase.Instance.GetDataById(0));
                    emptyElementView[indexFront].Instance.ShowNormalState();
                    indexFront++;
                }
            }
        }*/
    }

    protected void DestroyElements()
    {
        foreach (var item in cells)
        {
            item.DestroyAllElements();
        }
    }

    public List<ElementPosition> GetCompleteElementSets(int setCount)
    {
        return generator.GetCompleteElementSets(cells, setCount);
    }

    public Slot[] CompleteElementSets(List<ElementPosition> elementPositions)
    {
        Slot[] removeSlots = generator.CompleteElementSets(cells, elementPositions);

        if (removeSlots != null && removeSlots.Length > 0)
        {
            infomation.OnResolved(removeSlots);
            CheckWinLose();
        }
        return removeSlots;
    }

    #region BOOSTER
    private IEnumerator IEUseStartupBoosters(List<Booster> startupBoosters, Action onCompleted = null)
    {
        yield return null;
        UseStartupBoosters(startupBoosters, onCompleted);
    }

    private void UseStartupBoosters(List<Booster> startupBoosters, Action onCompleted)
    {
        if (startupBoosters.Count > 0)
        {
            Booster booster = startupBoosters[0];
            startupBoosters.RemoveAt(0);

            booster.Use(result =>
            {
                //GameData.Inventory.Remove(new ItemStack(booster.Id, 1), "startup");
                UseStartupBoosters(startupBoosters, onCompleted);
            });
        }
        else
        {


            onCompleted?.Invoke();
        }
    }
    public void OnBeginBooster(int boosterId)
    {
        boosterUsed++;
        isUsingBooster = true;

        CheckHideTutorial();

        if (!dictBooster.ContainsKey(boosterId))
        {
            dictBooster.Add(boosterId, 1);
        }
        else
        {
            dictBooster[boosterId]++;
        }

        // Extend

    }

    public void OnEndBooster()
    {

    }

    [ContextMenu("Shuffle")]
    public virtual void Shuffle()
    {
        DestroyElements();

        generator.Shuffle(cells);

        FillElements();
    }

    [ContextMenu("Remove 1 element set")]
    public virtual Slot[] CompleteElementSets()
    {
        Slot[] removeSlots = generator.CompleteElementSets(cells, 1);

        if (removeSlots != null && removeSlots.Length > 0)
        {
            //infomation.OnResolved(removeSlots);
            CheckWinLose();
        }
        return removeSlots;
    }

    [ContextMenu("Remove 3 element set")]
    public virtual Slot[] CompleteTripleElementSets()
    {
        Slot[] removedSlots = generator.CompleteElementSets(cells, 3);

        if (removedSlots != null && removedSlots.Length > 0)
        {
            //infomation.OnResolved(removedSlots);
            CheckWinLose();
        }
        return removedSlots;
    }

    public List<ElementPosition> GetReplaceElementSets(int setCount, out int replaceElementId)
    {
        return generator.GetReplaceElementSets(cells, setCount, out replaceElementId);
    }

    public Slot[] ReplaceTElementSets(List<ElementPosition> elementPositions, int replaceElementId)
    {
        Slot[] replacedSlots = generator.ReplaceElementSets(cells, elementPositions, replaceElementId);

        return replacedSlots;
    }

    [ContextMenu("Replace 3 element set")]
    public virtual Slot[] ReplaceTripleElementSets()
    {
        Slot[] replacedSlots = generator.ReplaceElementSets(cells, 3);

        return replacedSlots;
    }

    [ContextMenu("Pause Countdown")]
    public virtual void PauseCountdown(bool nofity = true)
    {


    }


    [ContextMenu("Resume Countdown")]
    public virtual void ResumeCountdown(bool nofity = true)
    {

    }


    [ContextMenu("Add 60s")]
    public virtual void Add60Seconds()
    {

    }

    public virtual void AddMoreSeconds(int amount)
    {

    }


    [ContextMenu("Double Stars")]
    public virtual void DoubleStars()
    {
        infomation.OnDoubleStar();
    }
    #endregion

    [System.Serializable]
    public class LevelInfomation
    {
        private float startTime;
        private float finishTime;
        private int reslovedElements;
        private int currentStar;
        private int currentCombo;
        private int highestCombo;
        private float lastTimeResloved;
        private bool doubleStarEnabled;
        private bool doubleAllEnabled;

        public float StartTime => startTime;
        public float FinishTime => finishTime;
        public int CurrentStar => currentStar;
        public int CurrentCombo => currentCombo;
        public int HighestCombo => highestCombo;
        public bool IsCombing => Time.unscaledTime < ComboTime;
        public int ReslovedElements => reslovedElements;
        public float LastTimeResloved => lastTimeResloved;
        public float ComboTime => lastTimeResloved + GetCurrentComboTime(currentCombo);
        public bool DoubleStarEnabled => doubleStarEnabled;
        public bool DoubleAllEnabled => doubleAllEnabled;

        public LevelInfomation()
        {
            startTime = 0;
            finishTime = 0;
            reslovedElements = 0;
            currentStar = 0;
            currentCombo = 0;
            highestCombo = 0;
            lastTimeResloved = 0;
            doubleStarEnabled = false;
        }

        public LevelInfomation(bool hasDoubleAllBooster) : this()
        {
            this.doubleAllEnabled = hasDoubleAllBooster;
        }

        public void OnDoubleStar()
        {
            doubleStarEnabled = true;


        }

        public void OnStarted()
        {
            startTime = Time.unscaledTime;
        }

        public void OnFinished()
        {
            finishTime = Time.unscaledTime;
        }

        public void OnResolved(Slot[] slots)
        {
            if (IsCombing)
            {
                currentCombo++;
            }
            else
            {
                currentCombo = 1;
            }

            if (currentCombo > highestCombo)
            {
                highestCombo = currentCombo;
            }

            int starBonus = GetBonus(currentCombo);

            if (DoubleStarEnabled) starBonus *= 2;

            currentStar += starBonus;

            lastTimeResloved = Time.unscaledTime;


        }

        public void ResetCombo()
        {
            currentCombo = 0;
            lastTimeResloved = 0;
        }

        private int GetCurrentComboTime(int combo)
        {
            switch (combo)
            {
                case 1:
                    return 25;
                case 2:
                    return 20;
                case 3:
                    return 15;
                case 4:
                case 5:
                case 6:
                    return 10;
                case 7:
                case 8:
                case 9:
                    return 7;
                case 10:
                case 11:
                case 12:
                    return 5;
                case 13:
                case 14:
                case 15:
                    return 3;
                case 16:
                case 17:
                    return 2;
                default:
                    return 1;
            }
        }

        private int GetBonus(int combo)
        {
            return 1 + combo / 3;
        }
    }

    public enum InputSource
    {
        Player,
        Tutorial,
    }

}

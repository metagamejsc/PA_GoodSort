using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HAVIGAME;
using UnityEngine;

public class ClassicLevelController : LevelController, IPlayerInputListener
{
    [SerializeField] protected LevelGenerator generator;
    [SerializeField] protected Raycaster raycaster;


    public List<Cell> cells;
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

        CameraController.Instance.UpdateCamera(generator.Bounds);

        OnStartLevel();
    }
    [ContextMenu("UpdateCamera")]
    public void UpdateCamera()
    {
        CameraController.Instance.UpdateCamera(generator.Bounds);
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
    Sequence sequence;
    public void ButtonHammer()
    {
        //animate hammer
        //LunaManager.ins.AnimationBooster();
        List<ElementPosition> result = LevelHelper.FindCompleteRandomSets(cells, 1);
        sequence = DOTween.Sequence();
        //sequence.AppendInterval(2f);
        // Add scale animation for each element in result
        foreach (var elementPos in result)
        {
            Cell cell = elementPos.Cell;
            int layer = elementPos.Layer;
            int index = elementPos.Index;
            int element = elementPos.Element;
            Slot slot = cell.Slots[elementPos.Index];
            float timeTween = 0.5f;


            if (layer == 0)
            {
                Vector3 originalPosition = slot.transform.position;
                Vector3 originalScale = slot.transform.localScale;
                sequence.Join(
                              DOTween.Sequence()
                                  .Join(slot.View.Container.DOScale(new Vector3(1.2f, 1.2f, 1.2f), timeTween).SetEase(Ease.OutBack))
                                  .Join(slot.View.Container.DOMoveY(slot.View.Container.position.y - 1f, timeTween).SetEase(Ease.InBack))
                                  .Join(slot.View.Container.DOMoveZ(slot.View.Container.position.z - 4f, timeTween).SetEase(Ease.InBack))
                                  .AppendCallback(() =>
                                                      {
                                                          // Reset position and scale
                                                          slot.View.Container.position = originalPosition;
                                                          slot.View.Container.localScale = originalScale;
                                                      })
                               );
            }
            else
            {
                Vector3 originalPosition = slot.transform.position;
                Vector3 originalScale = slot.transform.localScale;
                sequence.Join(
                              DOTween.Sequence()
                                  .Join(slot.PendingView.Container.DOScale(new Vector3(1.2f, 1.2f, 1.2f), timeTween).SetEase(Ease.OutBack))
                                  .Join(slot.PendingView.Container.DOMoveY(slot.PendingView.Container.position.y - 1f, timeTween).SetEase(Ease.InBack))
                                  .Join(slot.PendingView.Container.DOMoveZ(slot.PendingView.Container.position.z - 4f, timeTween).SetEase(Ease.InBack))
                                  .AppendCallback(() =>
                                                      {
                                                          // Reset position and scale
                                                          slot.PendingView.Container.position = originalPosition;
                                                          slot.PendingView.Container.localScale = originalScale;
                                                      })
                                              );
            }

        }

        sequence.OnComplete(() =>
        {
            LunaManager.ins.skeHammer.gameObject.SetActive(false);

            LevelHelper.RemoveElements(cells, result).ToArray();
            LunaManager.ins.Tutorial.gameObject.SetActive(true);
        });



    }
    void OnDestroy()
    {
        if (sequence != null)
        {
            DOTween.Kill(sequence);
        }

    }
    private void Start()
    {
        LoadLevelOption levelOption = LoadLevelOption.Create(1, null, null);
        Initilaze(levelOption, null);
    }
    [ContextMenu("OnStartLevel")]
    protected override void OnStartLevel()
    {
        base.OnStartLevel();
        startedTime = Time.time;
        TotalMove = 0;

        //infomation.OnStarted();

        //bagColllector = new BagColllector(gamePanel.ElementSpecialView);


        SetInputSource(playerInputHandler);

        FillElements();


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
        base.WinLevel();
        LunaManager.ins.ShowWinCard();
    }

    protected override void OnWinLevel(bool isWinBySkip = false)
    {
        base.OnWinLevel(isWinBySkip);

    }

    public override void LoseLevel()
    {
        base.LoseLevel();
        LunaManager.ins.ShowEndCard();
    }

    protected override void OnLoseLevel()
    {
        base.OnLoseLevel();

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
        if (countMoveCurrent >= LunaManager.ins.countMove)
        {
            LunaManager.ins.ShowEndCard();
        }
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
            //Add Score
            ScoreManager.instance.AddScore(1, cell.transform);
            //print("trans" + cell.transform.localPosition);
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

        if (IsAllCellEmpty())
        {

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
        foreach (var item in cells)
        {
            if (item.HasElement) return false;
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

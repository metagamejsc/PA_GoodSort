using DevAnh;
using UnityEngine;
using UnityEngine.UI;

public class LunaManager : MonoBehaviour
{
    public static LunaManager ins;
    public bool isCreativeEnd = false;
    [LunaPlaygroundField("Move")] public int countMove;
    [LunaPlaygroundField("Element Group")] public string elementGroup;
    [LunaPlaygroundField("Element Sets")] public int elementSets;
    [LunaPlaygroundField("Background Color")] public Color BgColor;
    [LunaPlaygroundField("Thời gian")] public int timeEndCreative = 30;
    [LunaPlaygroundField("SoldOut")] public int numberSoldOut = 5;
    public float currentTime = 30;
    //public TextMeshProUGUI txtTime;
    public Text txtTime;

    public SpriteRenderer[] backGround;
    public bool canMove = false;
    public Vibration vibration;
    public bool isClick = false;


    private void Awake()
    {
        ins = this;
        foreach (var bg in backGround)
        {
            bg.color = BgColor;
        }
    }
    public Button[] lstBtnInstall;
    public GameObject EndCard, StartCard, WinCard;
    public DragDropTutorial Tutorial;
    // public ScoreFillBar scoreFillBar;
    // public TargetItem targetItem;
    void Start()
    {
        Luna.Unity.LifeCycle.OnPause += PauseGameplay;
        Luna.Unity.LifeCycle.OnResume += ResumeGameplay;
        foreach (var VARIABLE in lstBtnInstall)
        {
            VARIABLE.onClick.AddListener(OnClickEndCard);
        }
        EndCard.SetActive(false);
        WinCard.SetActive(false);
        StartCard.SetActive(false);

        currentTime = timeEndCreative;
        //Invoke(nameof(ShowEndCard), timeEndCreative);
        SetupVibration();
    }

    private void Update()
    {
        if (!canMove) return;
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            txtTime.text = "00:" + ((int)currentTime).ToString();
        }
        else
        {
            txtTime.text = "00:00";
            ShowEndCard();
        }
    }

    void SetupVibration()
    {
        if (vibration != null)
        {
            vibration.StartVibration(() =>
            {
                isClick = true;
                // StartCard.SetActive(true);
                // Tutorial.gameObject.SetActive(true);
                // Tutorial.Find();
            });
            Invoke(nameof(DelayShowStartCard), 1.5f);
        }
    }
    void DelayShowStartCard()
    {
        if (StartCard != null && !StartCard.activeSelf)
        {
            StartCard.SetActive(true);
            Tutorial.gameObject.SetActive(true);
            Tutorial.Find();
        }
    }
    public void PlusScore()
    {
        // scoreFillBar.AddMergePoints();
    }

    public void PauseGameplay()
    {
        Debug.Log("Pause game");
        Time.timeScale = 0;
    }

    public void ResumeGameplay()
    {
        Debug.Log("Load game");
        Time.timeScale = 1;
    }

    public void HideStartCard()
    {
        if (Tutorial != null)
        {
            Tutorial.StopTutorial();
            Tutorial.gameObject.SetActive(false);
        }
        if (StartCard.gameObject.activeSelf)
        {
            StartCard.SetActive(false);
        }
    }

    public void ShowEndCard()
    {
        if (isCreativeEnd)
        {
            return;
        }
        isCreativeEnd = true;
        canMove = false;
        AudioManager.ins.PlayMusic(ConfigDatabase.Instance.AudioConfig.lose.audios[0]);
        EndCard.SetActive(true);
        Debug.Log("Show end card");
        Luna.Unity.LifeCycle.GameEnded();
    }

    public void ShowWinCard()
    {
        if (isCreativeEnd)
        {
            return;
        }

        isCreativeEnd = true;
        AudioManager.ins.PlayMusic(ConfigDatabase.Instance.AudioConfig.victory.audios[0]);
        //AudioManager.ins.PlaySoundReward();
        //WinCard.SetActive(true);
        Debug.Log("Show win card");
        Luna.Unity.LifeCycle.GameEnded();
    }

    public void OnClickEndCard()
    {
        Debug.Log("Click end card");
        Luna.Unity.Playable.InstallFullGame();
    }


}
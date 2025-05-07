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

    [LunaPlaygroundField("ColorBG")] public Color colorBG;
    [LunaPlaygroundAsset("BG")] public Texture2D texture2D;
    public RawImage rawImageBG;

    [LunaPlaygroundField("Thời gian")] public int timeEndCreative = 30;
    [LunaPlaygroundField("SoldOut")] public int numberSoldOut = 5;
    [LunaPlaygroundAsset("LogoGame")] public Texture2D logoGame;
    public RawImage imgRawLogoGame;

    public void SetupField()
    {
        rawImageBG.texture = texture2D;
        rawImageBG.color = colorBG;
        // rawImageTable.texture = textureTable;
        // rawImageTable.color = colorTable;
        imgRawLogoGame.texture = logoGame;
    }
    public float currentTime = 30;
    //public TextMeshProUGUI txtTime;
    public Text txtTime;
    //public SpriteRenderer backGround;
    //public bool canMove = false;
    private void Awake()
    {
        ins = this;
        //backGround.color = BgColor;
        SetupField();
    }
    public Button[] lstBtnInstall;
    public GameObject EndCard, StartCard, WinCard;
    public DragDropTutorial Tutorial;
    public ScoreFillBar scoreFillBar;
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
        StartCard.SetActive(true);
        currentTime = timeEndCreative;
        //Invoke(nameof(ShowEndCard), timeEndCreative);
    }

    private void Update()
    {
        //if (!canMove) return;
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
    public void PlusScore()
    {
        scoreFillBar.AddMergePoints();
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
        //canMove = false;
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
using UnityEngine;
using UnityEngine.UI;

public class LunaManager : MonoBehaviour
{
    public static LunaManager ins;
    public bool isCreativeEnd = false;
    [LunaPlaygroundField("Move")] public int countMove;
    [LunaPlaygroundField("Element Group")] public string elementGroup;
    [LunaPlaygroundField("Element Sets")] public int elementSets;
    [LunaPlaygroundAsset("Background Texture")] public Texture2D texture2DBG;
    [LunaPlaygroundField("Background Color")] public Color BgColor;
    public RawImage RawImageBG;
    [LunaPlaygroundField("Thời gian")] public int timeEndCreative = 30;
    public Texture2D logoGame;
    public RawImage imgRawLogoGame;
    public float currentTime = 30;
    [LunaPlaygroundField("numberSoldOut")]public int numberSoldOut = 5;
    [LunaPlaygroundField("Speed Line")]public float speedLine=0.5f;
    public Text txtTime;
    private void Awake()
    {
        ins = this;
       
    }
    public Button[] lstBtnInstall;
    public GameObject EndCard, StartCard, WinCard;
    public DragDropTutorial Tutorial;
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
        Invoke(nameof(ShowEndCard), timeEndCreative);
        RawImageBG.texture = texture2DBG;
        RawImageBG.color = BgColor;
    }

    private void Update()
    {
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            txtTime.text = "00:" + ((int)currentTime).ToString();
        }
        else
        {
            txtTime.text = "00:00";
        }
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
        Tutorial.StopTutorial();
        Tutorial.gameObject.SetActive(false);
        /*DragDropTutorial.Instance.gameObject.SetActive(false);
        Tutorial.gameObject.SetActive(false);
        if (Tutorial != null)
        {
            
            Tutorial.StopTutorial();
            Tutorial.gameObject.SetActive(false);
        }
        if (StartCard.gameObject.activeSelf)
        {
            StartCard.SetActive(false);
        }*/
        //ObjectMover.Instance.isMoving = true;
    }

    public void ShowEndCard()
    {
        if (isCreativeEnd)
        {
            return;
        }

        isCreativeEnd = true;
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
        WinCard.SetActive(true);
        Debug.Log("Show win card");
        Luna.Unity.LifeCycle.GameEnded();
    }

    public void OnClickEndCard()
    {
        Debug.Log("Click end card");
        Luna.Unity.Playable.InstallFullGame();
    }


}
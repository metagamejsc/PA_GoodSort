using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class LunaManager : MonoBehaviour
{
    public static LunaManager ins;
    public bool isCreativeEnd = false;
    public int currentMove = 0;
    [LunaPlaygroundField("Move")] public int countMove;
    [LunaPlaygroundField("Speed LineMoving")]public float speedLineMoving;
    [LunaPlaygroundField("Element Group")] public string elementGroup;
    [LunaPlaygroundField("Element Sets")] public int elementSets;
    //[LunaPlaygroundField("Background Color")] public Color BgColor;
    [LunaPlaygroundField("Thời gian")] public int timeEndCreative=30;
    [LunaPlaygroundField("SoldOut")] public int numberSoldOut=5;
    public float currentTime=30;
    public TextMeshProUGUI txtTime;
    public RawImage bgRawImage;
    [LunaPlaygroundAsset("BG Image")] public Texture bgTexture;
    [LunaPlaygroundField("BG Color")] public Color bgColor;
    private void Awake()
    {
        ins = this;
        //backGround.color = BgColor;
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
        
        bgRawImage.texture = bgTexture;
        bgRawImage.color = bgColor;
    }

    private void Update()
    {
        if (currentTime>0)
        {
            currentTime -= Time.deltaTime;
            txtTime.text = "00:"+((int)currentTime).ToString();
        }
        else
        {
            txtTime.text = "00:00";
        }
    }

    public void ClickToShowEndCard()
    {
        currentMove++;
        if (currentMove>=countMove)
        {
            ShowEndCard();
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
        if (Tutorial!=null)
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
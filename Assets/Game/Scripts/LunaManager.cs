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

    [LunaPlaygroundField("Move")] public int countMove;
    [LunaPlaygroundField("Element Group")] public string elementGroup;
    [LunaPlaygroundField("Element Sets")] public int elementSets;
    //[LunaPlaygroundField("Background Color")] public Color BgColor;
    [LunaPlaygroundField("Thời gian")] public int timeEndCreative = 30;
    [LunaPlaygroundField("SoldOut")] public int numberSoldOut = 5;
    [LunaPlaygroundField("ColorBG")] public Color colorBG;
    [LunaPlaygroundAsset("BG")] public Texture2D texture2D;
    public RawImage rawImageBG;
    [LunaPlaygroundAsset("LogoGame")] public Texture2D logoGame;
    public RawImage imgRawLogoGame;

    // [LunaPlaygroundField("Collum 1")] public string collum1;
    // [LunaPlaygroundField("Collum 2")] public string collum2;
    // [LunaPlaygroundField("Collum 3")] public string collum3;
    // [LunaPlaygroundField("Collum 4")] public string collum4;
    // public int[] numArray1 = { 402, 409, 420, 421, 415, 419 };
    // public int[] numArray2 = { 408, 410, 411 };
    // public int[] numArray3 = { 403, 404, 405, 412, 406 };
    // public int[] numArray4 = { 413, 414, 416, 401, 417 };
    public float currentTime = 30;
    public TextMeshProUGUI txtTime;
    //public SpriteRenderer backGround;
    public IQFill IQFill;
    private void Awake()
    {
        ins = this;
        // backGround.color = BgColor;

        // SetArray(collum1, ref numArray1);
        // SetArray(collum2, ref numArray2);
        // SetArray(collum3, ref numArray3);
        // SetArray(collum4, ref numArray4);
    }
    public void SetupField()
    {
        rawImageBG.texture = texture2D;
        rawImageBG.color = colorBG;
        // rawImageTable.texture = textureTable;
        //rawImageTable.color = colorTable;
        imgRawLogoGame.texture = logoGame;
    }
    void SetArray(string strElement, ref int[] targetArray)
    {
        if (string.IsNullOrEmpty(strElement)) return;

        string[] columnElements = strElement.Split(',');
        targetArray = new int[columnElements.Length];

        for (int i = 0; i < columnElements.Length; i++)
        {
            if (int.TryParse(columnElements[i], out int value))
            {
                targetArray[i] = value;
            }
        }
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
        SetupField();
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
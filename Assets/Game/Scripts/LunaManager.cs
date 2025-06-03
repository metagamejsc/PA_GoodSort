using System.Collections;
using Spine.Unity;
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
    //public SpriteRenderer backGround;
    //---------------------------------
    [LunaPlaygroundField("TimeDrop")] public float timeDropFinal;
    [LunaPlaygroundField("ColorBG")] public Color colorBG;
    [LunaPlaygroundAsset("BG")] public Texture2D texture2D;
    public RawImage rawImageBG;
    public SkeletonGraphic skeHammer;
    public ClassicLevelController classicLevelController;
    //---------------------------------
    private void Awake()
    {
        ins = this;
        // backGround.color = BgColor;
        SetupField();
    }
    public void SetupField()
    {
        rawImageBG.texture = texture2D;
        rawImageBG.color = colorBG;
        // rawImageTable.texture = textureTable;
        // rawImageTable.color = colorTable;
        // imgRawLogoGame.texture = logoGame;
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
        Invoke(nameof(ShowEndCard), timeDropFinal);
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
    bool isHammer = false;
    public void HammerBooster()
    {
        if (isHammer)
        {
            return;
        }
        isHammer = true;
        skeHammer.transform.gameObject.SetActive(true);
        skeHammer.AnimationState.SetAnimation(0, "hammer_pink", false);
        //vfx
        AudioManager.ins.PlayMusic(ConfigDatabase.Instance.AudioConfig.Hammer.audios[0]);
        Invoke(nameof(DelayButtonHammer), 1f);
        Invoke(nameof(DelayIsHammer), 5f);
        // skeHammer.pla ("hammer_pink", false, () =>
        //         {
        //             //skeHammer.PlayAnimation("Idle", true);
        //         });
    }
    void DelayButtonHammer()
    {
        if (classicLevelController != null)
        {
            classicLevelController.ButtonHammer();
            //vfx
            //AudioManager.ins.PlayMusic(ConfigDatabase.Instance.AudioConfig.Hammer.audios[0]);
        }
    }
    void DelayIsHammer()
    {
        isHammer = false;
    }


}
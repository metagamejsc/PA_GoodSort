using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class LunaManager : MonoBehaviour
{
    public static LunaManager ins;
    public bool isCreativeEnd=false;
    private void Awake()
    {
        ins = this;
    }
    public Button[] lstBtnInstall;
    public GameObject EndCard,StartCard,WinCard;

    // Start is called before the first frame update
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
        Invoke(nameof(ShowEndCard),30f);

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
        //AudioManager.ins.PlaySoundReward();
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

   

   
    [Space(10)]
    [Header("__________________________________")]
    [LunaPlaygroundField("BG")] public Sprite bgSprite;
    public SpriteRenderer imgBG;
    [Space(10)]
    [Header("__________________________________")]
    [LunaPlaygroundField("ColorBG")] public Color colorBG;
    [Space(10)]
    [Header("__________________________________")]
    [LunaPlaygroundField("Box")] public Sprite boxSprite;
    public SpriteRenderer imgBox;

    public void SetupField()
    {
        imgBG.sprite = bgSprite;
        imgBG.color = colorBG;
        imgBox.sprite = boxSprite;
    }

}

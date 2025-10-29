using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameTutorial : MonoBehaviour
{
    public static GameTutorial ins;
    void Awake()
    {
        ins = this;
    }
    //---------------------------
    public GameObject soldOut;
    public GameObject btnGold;
    public GameObject buttonGold;
    public GameObject prefabsGold;
    public Transform targetGold;
    public TextMeshProUGUI txtGold;
    public int currentGold = 60;
    public Button[] btnBuy;
    public Sprite[] sprites;
    public GameObject HandBuildTutorial;
    public GameObject HouseBuild;

    void Start()
    {
        txtGold.text = currentGold.ToString();
        SetColorBtn(false);
        soldOut.SetActive(false);
        OnHandBuildTutorial();
        OnHouseBuild();

    }
    public void SetPosBtnGold()
    {
        Transform spawnTrans = LunaManager.ins.Tutorial.endTransform;
        buttonGold.gameObject.transform.position = spawnTrans.position + new Vector3(0, 0.75f, 0);
    }
    public void ButtonClickGold()
    {
        soldOut.SetActive(true);
        btnGold.SetActive(false);
        StartCoroutine(SpawnGold());
    }
    public IEnumerator SpawnGold()
    {

        for (int i = 0; i < 10; i++)
        {
            Instantiate(prefabsGold, new Vector3(0, 0, 0), Quaternion.identity);
            if (i < 10 - 1)        // lần cuối không cần chờ
                yield return new WaitForSeconds(0.075f);
        }
    }
    public void UpdateGold(int gold)
    {
        currentGold += gold;
        txtGold.text = currentGold.ToString();
        if (currentGold >= 100)
        {
            SetColorBtn(true);
        }
    }
    public void SetColorBtn(bool canBuy)
    {
        if (canBuy)
        {
            btnBuy[0].gameObject.GetComponent<Image>().sprite = sprites[2];
            btnBuy[1].gameObject.GetComponent<Image>().sprite = sprites[3];
        }
        else
        {
            btnBuy[0].gameObject.GetComponent<Image>().sprite = sprites[0];
            btnBuy[1].gameObject.GetComponent<Image>().sprite = sprites[1];
        }
        foreach (var btn in btnBuy)
        {
            if (canBuy)
            {
                btn.interactable = true;
                btn.gameObject.transform.GetChild(0).GetComponent<Image>().color = Color.white;
                //btn.GetComponent<Image>().color = Color.white;
                if (!HandBuildTutorial.activeSelf)
                {
                    OnHandBuildTutorial(true);
                }

            }
            else
            {
                btn.interactable = false;
                btn.gameObject.transform.GetChild(0).GetComponent<Image>().color = Color.gray;
                //btn.GetComponent<Image>().color = Color.gray;
            }
        }
    }
    void OnHandBuildTutorial(bool show = false)
    {
        HandBuildTutorial.SetActive(show);
    }
    public void OnHouseBuild(bool show = false)
    {
        HouseBuild.SetActive(show);
        HouseBuild.transform.localScale = new Vector3(0, 0, 0);
        HouseBuild.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
        if (show)
        {
            //end game
            OnHandBuildTutorial(!show);
            Invoke("StopTutorial", 2.5f);

        }
    }

    public void StopTutorial()
    {
        LunaManager.ins.ShowEndCard();
    }

}

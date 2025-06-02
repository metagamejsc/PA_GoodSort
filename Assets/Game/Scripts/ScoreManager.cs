using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score = 0;
    public int combo = 0;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;
    public Image fillImage;
    public float fillTime = 1f;
    public GameObject starOJ;

    private float currentFillTime;
    private bool isComboActive = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateScoreText();
        UpdateComboText();
        currentFillTime = fillTime;
    }

    void Update()
    {
        if (isComboActive)
        {
            currentFillTime -= Time.deltaTime;
            fillImage.fillAmount = currentFillTime / fillTime;

            if (currentFillTime <= 0)
            {
                ResetCombo();
            }
        }
    }
    void OnDisable()
    {
        DOTween.KillAll();
    }
    public void AddScore(int value, Transform trans)
    {
        combo++;
        score += value * combo;
        currentFillTime = fillTime; // Reset fill time
        isComboActive = true;

        UpdateScoreText();
        UpdateComboText();


        starOJ.SetActive(true);
        starOJ.transform.position = trans.position;

        SetAnim();
    }
    void SetAnim()
    {
        DOTween.Sequence()
       .Append(starOJ.transform.DOMove(new Vector3(0, 2, -1), 0.75f).SetEase(Ease.Linear))
       .OnComplete(() =>
       {
           starOJ.transform.position = new Vector3(-10, -10, -1);
           starOJ.SetActive(false);
       });
    }

    void UpdateScoreText()
    {
        scoreText.text = score.ToString();
    }

    void UpdateComboText()
    {
        comboText.text = $"x{combo}";
    }

    void ResetCombo()
    {
        combo = 0;
        isComboActive = false;
        fillImage.fillAmount = 0;
        UpdateComboText();
    }
}
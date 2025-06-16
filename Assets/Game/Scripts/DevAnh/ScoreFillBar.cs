using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace DevAnh
{
    public class ScoreFillBar : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image fillImage;
        [SerializeField] private Text scoreText;

        [Header("Settings")]
        [SerializeField] private float pointsPerMerge = 10f;
        [SerializeField] private float maxScore = 100f;
        [SerializeField] private float animationDuration = 0.5f;
        [Header("Star")]
        [SerializeField] private GameObject[] OnStar;

        public float currentScore = 0f;
        private Tween scoreTween;

        private void Start()
        {
            InitializeFillBar();
        }

        private void InitializeFillBar()
        {
            if (fillImage != null)
            {
                fillImage.type = Image.Type.Filled;
                fillImage.fillMethod = Image.FillMethod.Horizontal;
                fillImage.fillAmount = 0f;
                UpdateScoreText();
            }
        }

        public void AddMergePoints()
        {
            scoreTween?.Kill();

            float targetScore = Mathf.Min(currentScore + pointsPerMerge, maxScore);
            float targetFillAmount = targetScore / maxScore;

            scoreTween = DOTween.To(
                () => currentScore,
                (value) =>
                {
                    currentScore = value;
                    fillImage.fillAmount = value / maxScore;
                    UpdateScoreText();
                },
                targetScore,
                animationDuration
            ).SetEase(Ease.OutQuad);

            if (targetScore >= maxScore)
            {
                OnMaxScoreReached();
            }

        }

        private void UpdateScoreText()
        {
            if (scoreText != null)
            {
                scoreText.text = Mathf.RoundToInt(currentScore) + "/" + maxScore;
                CheckStar();
            }
        }

        private void OnMaxScoreReached()
        {
            Debug.Log("Maximum score reached!");
        }

        private void OnDestroy()
        {
            scoreTween?.Kill();
        }
        void CheckStar()
        {
            if (currentScore >= 30f)
            {
                OnStar[0].SetActive(true);
            }
            else if (currentScore >= 60f)
            {
                OnStar[1].SetActive(true);
            }
            else if (currentScore >= maxScore)
            {
                OnStar[2].SetActive(true);
            }
        }
    }
}
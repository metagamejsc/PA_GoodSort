using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using TMPro;
namespace DevAnh
{
    public class FrameTarget : MonoBehaviour
    {
        public int idTarget;
        public Image[] slots;
        public GameObject tick;
        // public Sprite[] sprites;
        //public Image humanImage;
        //public Image imageTime;
        //public float timeTarget = 5f;
        public TextMeshProUGUI txtTarget;


        private int currentSlotIndex = 0;
        private float currentTime;
        private bool isTimerRunning = false;
        private Vector3 originalPosition;
        public bool isDes = false;


        void Start()
        {
            originalPosition = transform.position;
        }
        void Update()
        {
            if (isTimerRunning)
            {
                UpdateTimer();
            }
        }
        void UpdateTimer()
        {
            if (currentTime > 0)
            {
                currentTime -= Time.deltaTime;
                // Update fill amount (convert to 0-1 range)
                // imageTime.fillAmount = currentTime / timeTarget;
            }
            else
            {
                // Time has run out
                // currentTime = 0;
                // isTimerRunning = false;
                // imageTime.fillAmount = 0;
                // imageTime.gameObject.SetActive(false);
                // LunaManager.ins.ShowEndCard();
                //Debug.Log("Time End!");
            }
        }

        void ResetTimer()
        {
            // imageTime.gameObject.SetActive(true);
            // currentTime = timeTarget;
            // imageTime.fillAmount = 1;
            // isTimerRunning = true;
        }
        void RandomizeTarget()
        {
            if (GameControllerNew.Instance != null &&
                GameControllerNew.Instance.elementDataUse != null &&
                GameControllerNew.Instance.elementDataUse.Length > 0)
            {
                // Get random element from elementDataUse
                int randomIndex = Random.Range(0, GameControllerNew.Instance.elementDataUse.Length);
                var elementData = GameControllerNew.Instance.elementDataUse[randomIndex];

                // Set ID and sprite


                // Update all slot images with the selected sprite
                // foreach (Image slot in slots)
                // {
                //     if (slot.gameObject.activeSelf)
                //     {
                //         slot.sprite = elementData.Prefab.GetSpriteRenderer();
                //     }
                // }
                SetTarget(elementData.Id, elementData.Prefab.GetSpriteRenderer());
            }

        }
        // void RandomHuman()
        // {

        //     // Get random human sprite
        //     int randomIndex = Random.Range(0, sprites.Length);
        //     var humanSprite = sprites[randomIndex];

        //     // Set human image sprite
        //     if (humanImage != null)
        //     {
        //         humanImage.sprite = humanSprite;
        //     }
        // }
        void InitFrameTarget()
        {

            foreach (Image slot in slots)
            {
                Color color = slot.color;
                color.a = 0.5f;  // Set alpha to 70%
                slot.color = color;
            }
            slots[3].color = new Color(1f, 1f, 1f, 1f); // Set the last slot to 50% alpha
            // foreach (GameObject tick in ticks)
            // {
            //     tick.SetActive(false);
            // }
        }

        //////////////////////////////////////////////PUBLIC METHODS///////////////////////////////////////////////////////
        public void SetTarget(int id, Sprite sprite)
        {
            idTarget = id;
            foreach (Image slot in slots)
            {
                if (slot.gameObject.activeSelf)
                {
                    slot.sprite = sprite;
                }
            }
        }
        public void RevealNextSlot()
        {
            if (currentSlotIndex < slots.Length)
            {

                // Set alpha to 1 for the current slot
                Color color = slots[currentSlotIndex].color;
                color.a = 1f;
                slots[currentSlotIndex].color = color;
                //ticks[currentSlotIndex].SetActive(true);
                txtTarget.text = (currentSlotIndex + 1) + "/3";
                currentSlotIndex++;
                if (currentSlotIndex >= 3)
                {
                    var mergeComboSounds = ConfigDatabase.Instance.VfxConfig.mergeComboText;
                    int randomSoundIndex = Random.Range(0, mergeComboSounds.Length);
                    AudioManager.ins.PlayMusic(ConfigDatabase.Instance.VfxConfig.mergeComboText[randomSoundIndex].audios.audios[0]);
                    tick.SetActive(true);
                    txtTarget.gameObject.SetActive(false);
                    //ResetTarget();
                    //ResetTimer();
                    MoveToLeftForDes();
                }

            }
        }
        void MoveToLeftForDes()
        {
            // Move the frame target to the left
            this.transform.DOMoveX(this.transform.position.x - 5f, 1.25f).SetEase(Ease.Linear);
            isDes = true;
            // Reset the timer
            //ResetTarget();
        }
        public void MoveToOriginalPosition()
        {
            this.transform.DOMoveX(originalPosition.x, 0.5f).SetEase(Ease.Linear);
            ResetTarget();

        }
        public void ResetTarget()
        {
            isDes = false;
            tick.SetActive(false);
            this.transform.localScale = Vector3.zero;
            this.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.Linear);
            currentSlotIndex = 0;
            InitFrameTarget();
            RandomizeTarget();
            //RandomHuman();
        }

    }

}

using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
namespace DevAnh
{
    public class FrameTarget : MonoBehaviour
    {
        public int idTarget;
        public Image[] slots;
        public GameObject[] ticks;
        public Sprite[] sprites;
        public Image humanImage;
        public Image imageTime;
        public float timeTarget = 5f;


        private int currentSlotIndex = 0;
        private float currentTime;
        private bool isTimerRunning = false;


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
                imageTime.fillAmount = currentTime / timeTarget;
            }
            else
            {
                // Time has run out
                currentTime = 0;
                isTimerRunning = false;
                imageTime.fillAmount = 0;
                imageTime.gameObject.SetActive(false);
                LunaManager.ins.ShowEndCard();
                //Debug.Log("Time End!");
            }
        }

        void ResetTimer()
        {
            imageTime.gameObject.SetActive(true);
            currentTime = timeTarget;
            imageTime.fillAmount = 1;
            isTimerRunning = true;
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
        void RandomHuman()
        {

            // Get random human sprite
            int randomIndex = Random.Range(0, sprites.Length);
            var humanSprite = sprites[randomIndex];

            // Set human image sprite
            if (humanImage != null)
            {
                humanImage.sprite = humanSprite;
            }
        }
        void InitFrameTarget()
        {

            foreach (Image slot in slots)
            {
                Color color = slot.color;
                color.a = 0.7f;  // Set alpha to 70%
                slot.color = color;
            }
            foreach (GameObject tick in ticks)
            {
                tick.SetActive(false);
            }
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
                var mergeComboSounds = ConfigDatabase.Instance.VfxConfig.mergeComboText;
                int randomSoundIndex = Random.Range(0, mergeComboSounds.Length);
                //AudioManager.ins.PlayMusic(mergeComboSounds[randomSoundIndex]);
                AudioManager.ins.PlayMusic(ConfigDatabase.Instance.VfxConfig.mergeComboText[randomSoundIndex].audios.audios[0]);
                // Set alpha to 1 for the current slot
                Color color = slots[currentSlotIndex].color;
                color.a = 1f;
                slots[currentSlotIndex].color = color;
                ticks[currentSlotIndex].SetActive(true);
                currentSlotIndex++;
                if (currentSlotIndex >= 3)
                {
                    ResetTarget();
                    ResetTimer();
                }

            }
        }
        public void ResetTarget()
        {
            this.transform.localScale = Vector3.zero;
            this.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.Linear);
            currentSlotIndex = 0;
            InitFrameTarget();
            RandomizeTarget();
            RandomHuman();
        }

    }

}

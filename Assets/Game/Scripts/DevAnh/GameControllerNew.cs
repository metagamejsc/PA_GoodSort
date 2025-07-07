using System.Collections.Generic;
using System.Linq;
using DevAnh;
using DG.Tweening;
using HAVIGAME.Audios;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameControllerNew : MonoBehaviour
{
    public static GameControllerNew Instance;
    void Awake()
    {
        Instance = this;
    }
    public GameObject hand;
    public FrameTarget[] frameTarget;
    public ElementDatabase elementDatabase;
    public ElementData[] elementDataUse;
    public Cell[] cells;
    public int maxElementCount = 6;
    public Audio BGMusic;

    private ElementData[] elementData;
    //private string elementNum = "1";
    //[SerializeField] private Camera cam;
    private float clickCooldown = 0.5f;
    private float nextClickTime = 0f;
    void Start()
    {
        FindElementWithNum(LunaManager.ins.elementGroup);
        RamdomForCell();
        //frameTarget.ResetTarget();
        RandomListFrameTarget();
        CheckTurorial();
        AudioManager.ins.PlayMusicLoop(BGMusic);

    }
    void Update()
    {
        if (LunaManager.ins.isCreativeEnd) return; // Prevent interaction when the game is over
        if (Input.GetMouseButtonDown(0)) // Left click
        {
            if (Time.time >= nextClickTime)
            {
                CheckSlotClick();
                nextClickTime = Time.time + clickCooldown;
            }
        }
    }
    void CheckSlotClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Create a layer mask for the Slot layer
        int slotLayer = LayerMask.NameToLayer("Slot");
        int layerMask = 1 << slotLayer;

        // Draw debug ray in scene view (red line)
        Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 1f);

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
        {
            Slot clickedSlot = hit.collider.GetComponent<Slot>();
            //print(hit.collider.gameObject.name);
            if (clickedSlot != null)
            {
                //Debug.Log($"Clicked Slot ID: {clickedSlot.itemID}");
                // Debug.Log($"In Cell Position: {clickedSlot.Cell.XPosInt}, {clickedSlot.Cell.YPosInt}");
                //canmove
                LunaManager.ins.ActiveCanMove();
                FrameTarget currentTarget = null;
                foreach (var frame in frameTarget)
                {
                    if (frame.idTarget == clickedSlot.itemID && !frame.isDes)
                    {
                        currentTarget = frame;
                        break;
                    }
                }

                if (currentTarget != null && clickedSlot.itemID == currentTarget.idTarget)
                {
                    LunaManager.ins.OnClickMove();
                    AudioManager.ins.PlayMusic(ConfigDatabase.Instance.AudioConfig.buttonPress.audios[0]);

                    // Store original z position
                    float originalZ = clickedSlot.transform.position.z;

                    // Get target position with original Z
                    Vector3 targetPosition = currentTarget.transform.position;
                    targetPosition.z = -3;
                    targetPosition.y -= 1f;

                    OffHand();

                    // Move to target position
                    clickedSlot.transform.DOMove(targetPosition, 0.5f)
                        .SetEase(Ease.Linear)
                        .OnComplete(() =>
                        {
                            currentTarget.RevealNextSlot();
                            clickedSlot.gameObject.SetActive(false);
                        });
                }
                else
                {
                    AudioManager.ins.PlayMusic(ConfigDatabase.Instance.AudioConfig.dropElement.audios[0]);
                    print("Wrong slot clicked!");
                }


            }
        }
    }

    void FindElementWithNum(string numbers)
    {
        var searchNumbers = numbers.Split(',');
        var allElements = elementDatabase.GetAll();

        elementData = allElements
            .Where(element => searchNumbers.Any(num =>
                element.Id.ToString().StartsWith(num.Trim())))
            .ToArray();

        if (elementData.Length > maxElementCount)
        {
            var randomIndices = new List<int>();
            while (randomIndices.Count < maxElementCount)
            {
                int randomIndex = Random.Range(0, elementData.Length);
                if (!randomIndices.Contains(randomIndex))
                {
                    randomIndices.Add(randomIndex);
                }
            }

            elementDataUse = randomIndices
                .Select(index => elementData[index])
                .ToArray();
        }
        else
        {
            elementDataUse = elementData;
        }

    }
    void RamdomForCell()
    {
        if (elementDataUse == null || elementDataUse.Length == 0 || cells == null || cells.Length == 0)
        {
            Debug.LogError("Elements or cells not initialized!");
            return;
        }

        // Calculate how many complete sets we can make
        int numberOfSets = cells.Length / 3;
        List<Cell> remainingCells = cells.ToList();

        // Create sets of elements
        for (int setIndex = 0; setIndex < numberOfSets; setIndex++)
        {
            // Select a random element for this set
            ElementData selectedElement = elementDataUse[Random.Range(0, elementDataUse.Length)];

            // Get 3 random cells for this set
            List<Cell> selectedCells = new List<Cell>();
            for (int i = 0; i < 3; i++)
            {
                if (remainingCells.Count == 0) break;
                int randomIndex = Random.Range(0, remainingCells.Count);
                selectedCells.Add(remainingCells[randomIndex]);
                remainingCells.RemoveAt(randomIndex);
            }

            // Distribute the same element across different slots in different cells
            for (int i = 0; i < selectedCells.Count; i++)
            {
                // Random slot position for this element
                int randomSlot = Random.Range(0, selectedCells[i].Slots.Length);
                selectedCells[i].Slots[randomSlot].Init(selectedElement.Id, selectedElement.Prefab.GetSpriteRenderer());
            }

            // Fill remaining slots with random different elements
            foreach (var cell in selectedCells)
            {
                for (int slotIndex = 0; slotIndex < cell.Slots.Length; slotIndex++)
                {
                    //if (cell.Slots[slotIndex].IsEmpty)
                    // {
                    ElementData randomElement;
                    do
                    {
                        randomElement = elementDataUse[Random.Range(0, elementDataUse.Length)];
                    } while (randomElement.Id == selectedElement.Id); // Ensure different element

                    cell.Slots[slotIndex].Init(randomElement.Id, randomElement.Prefab.GetSpriteRenderer());
                    // }
                }
            }
        }

        // Fill any remaining cells with random elements
        foreach (Cell cell in remainingCells)
        {
            for (int slotIndex = 0; slotIndex < cell.Slots.Length; slotIndex++)
            {
                ElementData randomElement = elementDataUse[Random.Range(0, elementDataUse.Length)];
                cell.Slots[slotIndex].Init(randomElement.Id, randomElement.Prefab.GetSpriteRenderer());
            }
        }
    }

    void CheckTurorial()
    {
        // foreach (var element in elementDataUse)
        // {
        //     if (element.Id == frameTarget.idTarget)
        //     {
        //         hand.SetActive(true);
        //         hand.transform.position = element.Prefab.transform.position;
        //         return;
        //     }

        // }



        foreach (Cell cell in cells)
        {
            foreach (Slot slot in cell.Slots)
            {
                if (slot.itemID == frameTarget[0].idTarget)
                {
                    hand.SetActive(true);
                    hand.transform.position = slot.transform.position;
                    return;
                }
            }
        }

    }
    public void OffHand()
    {
        if (hand.activeInHierarchy)
        {
            hand.SetActive(false);
        }

    }

    void RandomListFrameTarget()
    {
        // Shuffle the frameTarget array
        for (int i = 0; i < frameTarget.Length; i++)
        {
            frameTarget[i].ResetTarget();
        }
    }
}

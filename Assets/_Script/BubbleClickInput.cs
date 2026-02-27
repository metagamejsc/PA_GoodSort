using UnityEngine;

public class BubbleClickInput : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask bubbleLayer; // set layer cho bubble để dễ lọc
    [SerializeField] public GameObject tutorialHand;
    [SerializeField] public GameObject objectToHide;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 worldPos = cam.ScreenToWorldPoint(Input.mousePosition);
            var hit = Physics2D.Raycast(worldPos, Vector2.zero, 0f, bubbleLayer);
            if (hit.collider != null)
            {
                var bubble = hit.collider.GetComponent<BubbleTarget2D>();
                if (bubble != null)
                {
                    objectToHide.SetActive(false);
                    bubble.HandleClick();
                }
                    
            }
        }
    }
}
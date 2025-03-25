using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace DevAnh
{
    public class SpawnWaster : MonoBehaviour
    {

        [SerializeField] private GameObject containerPrefab;
        [SerializeField] private LevelGenerator generator;
        [SerializeField] private ClassicLevelController classLevelCont;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float destroyXPosition = 10f;
        [SerializeField] private float spawnXPosition = -10f;

        private GameObject container;

        private void Start()
        {
            SpawnContainer();
        }

        private void Update()
        {
            if (container != null)
            {
                // Move right
                container.transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);

                // Reset position when reaching right bound
                if (container.transform.position.x >= destroyXPosition)
                {
                    Vector3 newPosition = container.transform.position;
                    newPosition.x = spawnXPosition;
                    container.transform.position = newPosition;
                }
            }
        }

        private void SpawnContainer()
        {
            Vector3 spawnPosition = new Vector3(0f, transform.position.y, 0);
            container = Instantiate(containerPrefab, spawnPosition, Quaternion.identity);
            classLevelCont.cells.Add(container.GetComponent<Cell>());

            // Get Cell component and initialize it
            Cell cell = container.GetComponent<Cell>();
            if (cell != null)
            {
                cell.Initialize();
            }
        }















        // [SerializeField] private GameObject[] fruitPrefabs;
        // [SerializeField] private GameObject containerPrefab;
        // [SerializeField] private float moveSpeed = 5f;
        // [SerializeField] private float spawnInterval = 2f;
        // [SerializeField] private float destroyXPosition = 10f;
        // [SerializeField] private float spawnXPosition = -10f;
        // [SerializeField] private Vector3 fruitOffset = new Vector3(0, 0.5f, 0);
        // [SerializeField] private float initialWaitTime = 3f; // Wait time before moving
        // [SerializeField] private int maxContainers = 3; // Maximum number of containers

        // private int currentContainers = 0;
        // private bool isFirstContainer = true;

        // private void Start()
        // {
        //     //SpawnNewContainer();
        // }
        // private void Update()
        // {
        //     // Move right
        //     transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);

        //     // Reset position when reaching right bound
        //     if (transform.position.x >= destroyXPosition)
        //     {
        //         Vector3 newPosition = transform.position;
        //         newPosition.x = spawnXPosition;
        //         transform.position = newPosition;
        //     }
        // }
        // private void SpawnNewContainer()
        // {
        //     if (fruitPrefabs.Length == 0) return;
        //     if (currentContainers >= maxContainers) return; // Don't spawn if at max

        //     // Calculate spawn position - center for first container, left side for others
        //     Vector3 spawnPosition;
        //     if (isFirstContainer)
        //     {
        //         spawnPosition = new Vector3(0f, transform.position.y, 0);
        //     }
        //     else
        //     {
        //         spawnPosition = new Vector3(spawnXPosition, transform.position.y, 0);
        //     }

        //     GameObject container = Instantiate(containerPrefab, spawnPosition, Quaternion.identity);
        //     currentContainers++; // Increment counter when spawning

        //     // Spawn fruit above container
        //     int randomIndex = Random.Range(0, fruitPrefabs.Length);
        //     GameObject fruit = Instantiate(fruitPrefabs[randomIndex],
        //                                 container.transform.position + fruitOffset,
        //                                 Quaternion.identity);
        //     //Transform spawnPoint = container.GetComponent<Cell>().Slots[0].GetComponent<ElementView>().Container;
        //     Transform spawnPoint = container.transform;
        //     fruit.transform.SetParent(spawnPoint); // Set fruit as child of container
        //     fruit.GetComponent<Cell>().Initialize();

        //     StartCoroutine(MoveContainerWithDelay(container));
        // }

        // private IEnumerator MoveContainerWithDelay(GameObject container)
        // {
        //     if (isFirstContainer)
        //     {
        //         yield return new WaitForSeconds(initialWaitTime);
        //         isFirstContainer = false;
        //         StartCoroutine(SpawnRoutine());
        //     }

        //     while (true)
        //     {
        //         // Move container right
        //         while (container != null && container.transform.position.x < destroyXPosition)
        //         {
        //             container.transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        //             yield return null;
        //         }

        //         // Reset position to left side when reaching max right
        //         if (container != null)
        //         {
        //             // Reset to left position
        //             container.transform.position = new Vector3(spawnXPosition, transform.position.y, 0);

        //             // Check if container is empty
        //             //                    print(container.transform.childCount);
        //             if (container.transform.childCount <= 0)
        //             {
        //                 // Spawn new fruit if empty
        //                 int randomIndex = Random.Range(0, fruitPrefabs.Length);
        //                 GameObject fruit = Instantiate(fruitPrefabs[randomIndex],
        //                                             container.transform.position + fruitOffset,
        //                                             Quaternion.identity);
        //                 Transform spawnPoint = container.transform;
        //                 fruit.transform.SetParent(spawnPoint); // Set fruit as child of container
        //             }
        //         }
        //     }
        // }

        // private IEnumerator SpawnRoutine()
        // {
        //     while (currentContainers < maxContainers) // Only spawn up to max containers
        //     {
        //         yield return new WaitForSeconds(spawnInterval);
        //         SpawnNewContainer();
        //     }
        // }



    }
}


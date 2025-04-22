using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static HAVIGAME.Utility.Random;
using System.Linq;
using System.Runtime.InteropServices;





#if UNITY_EDITOR
using UnityEditor;
#endif


public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private Tilemap cellTilemap;
    [SerializeField] private Transform elementsContainer;
    [SerializeField] private Transform background;
    [Header("[Difficulty]")]
    [SerializeField] private LevelDifficulty levelDifficulty = LevelDifficulty.Normal;
    [Header("[Time Settings]")]
    [SerializeField] private int duration;
    [Header("[Generate Settings]")]
    [SerializeField] private GenerateSettings generateSettings;
    [SerializeField] private Bounds bounds;
    [SerializeField] private LayerSettings[] layerSettings;

    public LevelDifficulty LevelDifficulty => levelDifficulty;
    public int Duration => duration;
    public Bounds Bounds => bounds;
    public Tilemap CellTilemap => cellTilemap;
    public Transform ElementsContainer => elementsContainer;
    public GenerateSettings GenerateSettings => generateSettings;
    public LayerSettings[] LayerSettings => layerSettings;


    public void Generate(List<Cell> cells)
    {
        switch (generateSettings.generateType)
        {
            case GenerateType.Standard:
                //UpdateBounds(cells);
                GenerateLevel(this, cells);
                LevelHelper.FillElementDataOne(this, cells, layerSettings, generateSettings);
                break;
            case GenerateType.Flat:
                LevelHelper.FillFlatElementData(this, cells, layerSettings, generateSettings);
                break;
            default:
                break;
        }
    }
    private void UpdateBounds(List<Cell> cells)
    {
        float xMin = float.MaxValue;
        float xMax = float.MinValue;
        float yMin = float.MaxValue;
        float yMax = float.MinValue;

        foreach (var cell in cells)
        {
            foreach (var slot in cell.Slots)
            {
                Vector3 slotCenterPosition = slot.View.Container.position + new Vector3(0, 0.95f, 0);

                if (slotCenterPosition.x < xMin) xMin = slotCenterPosition.x;
                if (slotCenterPosition.x > xMax) xMax = slotCenterPosition.x;
                if (slotCenterPosition.y < yMin) yMin = slotCenterPosition.y;
                if (slotCenterPosition.y > yMax) yMax = slotCenterPosition.y;
            }
        }

        xMin -= 0.625f;
        xMax += 0.625f;
        yMin -= 1.05f;
        yMax += 1.05f;

        int maxLayer = layerSettings.Length;

        foreach (var item in cells)
        {
            if (item.Settings.Length > maxLayer)
            {
                maxLayer = item.Settings.Length;
            }
        }

        float zMin = -0.5f;
        float zMax = 1.5f;

        Vector3 center;
        Vector3 size;
        switch (generateSettings.generateType)
        {
            case GenerateType.Standard:
                center = new Vector3((xMax + xMin) / 2, (yMax + yMin) / 2, (zMax + zMin) / 2);
                size = new Vector3(xMax - xMin, yMax - yMin, zMax - zMin);
                break;
            case GenerateType.Flat:
                center = new Vector3((xMax + xMin) / 2, (yMin + 13.5f + yMin) / 2, (zMax + zMin) / 2);
                size = new Vector3(xMax - xMin, yMin + 13.5f - yMin, zMax - zMin);
                break;
            default:
                center = Vector3.zero;
                size = Vector3.zero;
                break;
        }

        bounds = new Bounds(center, size);
        Debug.Log(bounds + "_" + size);
        background.position = center + new Vector3(0, 0, 1);
    }
    public static void GenerateLevel(LevelGenerator generator, List<Cell> cells)
    {
        int[] difficult = new int[1] { 0 };
        int[] groups = GetElementGroupLayer(LunaManager.ins.elementGroup);
        int elementSets = LunaManager.ins.elementSets;
        //int[] groups = new int[2] { 1,2 };
        LevelHelper.GenerateParamater generateParamater = new LevelHelper.GenerateParamater(GenerateType.Standard, elementSets, difficult, groups, 0, 0.5f);

        if (LevelHelper.GenerateData(generator, cells, generateParamater, out LayerSettings[] layerSettings))
        {
            generator.layerSettings = layerSettings;
        }
    }
    private static int[] GetElementGroupLayer(string strElementGroup)
    {
        string[] elemenGroupSplits = strElementGroup.Split(',');
        int[] groups = new int[elemenGroupSplits.Length];
        for (int i = 0; i < elemenGroupSplits.Length; i++)
        {
            if (int.TryParse(elemenGroupSplits[i], out int category))
            {
                groups[i] = category;
            }
            else
            {
                groups[i] = 0;
            }
        }
        return groups;
    }
    public void Shuffle(List<Cell> cells)
    {
        LevelHelper.ShuffleData(cells, out LayerSettings[] layerSettings);

        switch (generateSettings.generateType)
        {
            case GenerateType.Standard:
                LevelHelper.FillElementDataOne(this, cells, layerSettings, generateSettings);
                break;
            case GenerateType.Flat:
                LevelHelper.FillFlatElementData(this, cells, layerSettings, generateSettings);
                break;
            default:
                break;
        }
    }

    public List<ElementPosition> GetCompleteElementSets(List<Cell> cells, int elementSets)
    {
        return LevelHelper.FindCompleteRandomSets(cells, elementSets);
    }

    public Slot[] CompleteElementSets(List<Cell> cells, List<ElementPosition> elementPositions)
    {
        return LevelHelper.RemoveElements(cells, elementPositions).ToArray();
    }

    public Slot[] CompleteElementSets(List<Cell> cells, int elementSets)
    {
        List<ElementPosition> result = LevelHelper.FindCompleteRandomSets(cells, elementSets);

        return LevelHelper.RemoveElements(cells, result).ToArray();
    }

    public Slot[] CompleteElementSets(List<Cell> cells, List<Cell> cellsCanSeeInScreen, int elementSets)
    {
        List<ElementPosition> result = LevelHelper.FindCompleteRandomSets(cells, cellsCanSeeInScreen, elementSets);

        return LevelHelper.RemoveElements(cells, result).ToArray();
    }

    public List<ElementPosition> GetReplaceElementSets(List<Cell> cells, int elementSets, out int replaceElementId)
    {
        return LevelHelper.FindReplaceRandomSets(cells, elementSets, out replaceElementId);
    }

    public Slot[] ReplaceElementSets(List<Cell> cells, List<ElementPosition> elementPositions, int replaceElementId)
    {
        return LevelHelper.ReplaceElements(cells, elementPositions, replaceElementId).ToArray();
    }

    public Slot[] ReplaceElementSets(List<Cell> cells, int elementSets)
    {
        List<ElementPosition> result = LevelHelper.FindReplaceRandomSets(cells, elementSets, out int replaceElementId);

        return LevelHelper.ReplaceElements(cells, result, replaceElementId).ToArray();
    }

    [ContextMenu("Fix")]
    private void Fix()
    {
        DestroyHideGameObjects(cellTilemap.transform);
        DestroyHideGameObjects(elementsContainer);
    }

    [ContextMenu("Update Camera")]
    private void UpdateCamera()
    {
        CameraController.Instance.UpdateCamera(Bounds);
    }

    private void DestroyHideGameObjects(Transform parent)
    {
        List<Transform> pendingDestroy = new List<Transform>();

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);

            if (child.gameObject.hideFlags.HasFlag(HideFlags.HideInInspector) || child.gameObject.hideFlags.HasFlag(HideFlags.HideAndDontSave) || child.gameObject.hideFlags.HasFlag(HideFlags.HideInInspector))
            {
                pendingDestroy.Add(child);
            }
        }

        for (int i = 0; i < pendingDestroy.Count; i++)
        {
            DestroyImmediate(pendingDestroy[i].gameObject);
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(bounds.center, bounds.size);
        Gizmos.color = Color.white;
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(LevelGenerator))]
    private class LevelGeneratorEditor : Editor
    {
        public static string[] tabs = new string[] { "Editor", "Generator" };
        private int tabIndex = 0;

        private LevelGenerator generator;
        private ClassicLevelController _levelController;

        private void OnEnable()
        {
            generator = (LevelGenerator)target;
        }


        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            GUILayout.Space(10);

            tabIndex = GUILayout.Toolbar(tabIndex, tabs);

            List<Cell> cells = generator.cellTilemap.GetComponentsInChildren<Cell>().ToList();
            cells.Sort(Cell.slotComparer);

            switch (tabIndex)
            {
                case 1:
                    ShowGeneratorGUI(cells);
                    break;
                default:
                    ShowEditorGUI(cells);
                    break;
            }

        }


        private void ShowEditorGUI(List<Cell> cells)
        {

            int maxLayer = generator.layerSettings.Length;

            foreach (var item in cells)
            {
                if (item.Settings.Length > maxLayer)
                {
                    maxLayer = item.Settings.Length;
                }
            }

            int totalElements = 0;
            for (int layer = 1; layer <= maxLayer; layer++)
            {
                int totalElementsInLayer = GetAmount(cells, layer);
                GUILayout.Label($"Total elements in layer {layer}: {totalElementsInLayer} ({Mathf.CeilToInt(totalElementsInLayer / 3f)} sets)", EditorStyles.centeredGreyMiniLabel);
                totalElements += totalElementsInLayer;
            }

            int totalSets = 0;
            foreach (LayerSettings settings in generator.layerSettings)
            {
                totalSets += settings.Sets.Length;
            }

            GUILayout.Label($"Total elements: {totalElements} ({Mathf.CeilToInt(totalElements / 3f)} sets)", EditorStyles.centeredGreyMiniLabel);
            GUILayout.Label($"Total sets: {totalSets} ({totalSets * 3} elements)", EditorStyles.centeredGreyMiniLabel);


            bool isError = totalElements % 3 != 0 || totalSets * 3 != totalElements;
            if (isError)
            {
                EditorGUILayout.HelpBox("Invalid element quantity!", MessageType.Error);
            }

            if (GUILayout.Button("Preview") && !isError)
            {
                Clear(cells);

                int[] difficultLayer = GetDifficultLayer(generator.generateSettings.difficult);
                int[] groups = GetElementGroupLayer(generator.generateSettings.elementGroup);

                LevelHelper.GenerateParamater generateParamater = new LevelHelper.GenerateParamater(generator.generateSettings.generateType, generator.generateSettings.elementSets, difficultLayer, groups, generator.generateSettings.duplicateChance, generator.generateSettings.strength);

                CreatePreview(generator, cells, generateParamater);
                SetLevelDirty();
            }

            if (GUILayout.Button("Clear"))
            {
                Clear(cells);
                SetLevelDirty();
            }

            if (GUILayout.Button("Update Bounds"))
            {
                UpdateBounds(cells);
                SetLevelDirty();
            }
            if (GUILayout.Button("GenerateNew"))
            {
                GenerateLevel(generator, cells);
            }
            if (GUILayout.Button("Play"))
            {
#if UNITY_EDITOR
                EditorPrefs.SetString("TEST_LEVEL", generator.name);
#endif
                EditorApplication.ExecuteMenuItem("Game/Play");
            }
        }

        private void ShowGeneratorGUI(List<Cell> cells)
        {
            generator.generateSettings.generateType = (GenerateType)EditorGUILayout.EnumPopup(new GUIContent("Generate Type", ""), generator.generateSettings.generateType);
            generator.generateSettings.duplicateChance = EditorGUILayout.Slider(new GUIContent("Duplicate Chance", "Chance double element type"), generator.generateSettings.duplicateChance, 0, 1);
            generator.generateSettings.elementSets = EditorGUILayout.IntField(new GUIContent("Element Sets", "Total element sets in level"), generator.generateSettings.elementSets);
            generator.generateSettings.difficult = EditorGUILayout.TextField(new GUIContent("Difficult", "Difficult per layer, use \",\" to split layer"), generator.generateSettings.difficult);
            generator.generateSettings.elementGroup = EditorGUILayout.TextField(new GUIContent("Element Group", "Element group in level, use \",\" to add group"), generator.generateSettings.elementGroup);
            generator.generateSettings.strength = EditorGUILayout.Slider(new GUIContent("Random Strength", "Strength of random value"), generator.generateSettings.strength, 0, 1);

            if (GUILayout.Button("Generate"))
            {
                int[] difficultLayer = GetDifficultLayer(generator.generateSettings.difficult);
                int[] groups = GetElementGroupLayer(generator.generateSettings.elementGroup);

                LevelHelper.GenerateParamater generateParamater = new LevelHelper.GenerateParamater(generator.generateSettings.generateType, generator.generateSettings.elementSets, difficultLayer, groups, generator.generateSettings.duplicateChance, generator.generateSettings.strength);

                if (LevelHelper.GenerateData(generator, cells, generateParamater, out LayerSettings[] layerSettings))
                {
                    generator.layerSettings = layerSettings;
                }

                Clear(cells);
                CreatePreview(generator, cells, generateParamater);

                SetLevelDirty();
            }
        }

        private int[] GetDifficultLayer(string strDifficult)
        {
            string[] difficultSplits = strDifficult.Split(',');
            int[] difficultLayer = new int[difficultSplits.Length];
            for (int i = 0; i < difficultSplits.Length; i++)
            {
                if (int.TryParse(difficultSplits[i], out int diff))
                {
                    difficultLayer[i] = diff;
                }
                else
                {
                    difficultLayer[i] = 0;
                }
            }
            return difficultLayer;
        }

        private int[] GetElementGroupLayer(string strElementGroup)
        {
            string[] elemenGroupSplits = strElementGroup.Split(',');
            int[] groups = new int[elemenGroupSplits.Length];
            for (int i = 0; i < elemenGroupSplits.Length; i++)
            {
                if (int.TryParse(elemenGroupSplits[i], out int category))
                {
                    groups[i] = category;
                }
                else
                {
                    groups[i] = 0;
                }
            }
            return groups;
        }

        private void CreatePreview(LevelGenerator generator, List<Cell> cells, LevelHelper.GenerateParamater generateParamater)
        {
            LevelHelper.CreatePreview(generator, cells, generateParamater);
        }

        private void Clear(List<Cell> cells)
        {
            ElementItem[] elements = generator.elementsContainer.GetComponentsInChildren<ElementItem>();

            for (int i = 0; i < elements.Length; i++)
            {
                DestroyImmediate(elements[i].gameObject);
            }
        }

        private void UpdateBounds(List<Cell> cells)
        {
            float xMin = float.MaxValue;
            float xMax = float.MinValue;
            float yMin = float.MaxValue;
            float yMax = float.MinValue;

            foreach (var cell in cells)
            {
                foreach (var slot in cell.Slots)
                {
                    Vector3 slotCenterPosition = slot.View.Container.position + new Vector3(0, 0.95f, 0);

                    if (slotCenterPosition.x < xMin) xMin = slotCenterPosition.x;
                    if (slotCenterPosition.x > xMax) xMax = slotCenterPosition.x;
                    if (slotCenterPosition.y < yMin) yMin = slotCenterPosition.y;
                    if (slotCenterPosition.y > yMax) yMax = slotCenterPosition.y;
                }
            }

            xMin -= 0.625f;
            xMax += 0.625f;
            yMin -= 1.05f;
            yMax += 1.05f;

            int maxLayer = generator.layerSettings.Length;

            foreach (var item in cells)
            {
                if (item.Settings.Length > maxLayer)
                {
                    maxLayer = item.Settings.Length;
                }
            }

            float zMin = -0.5f;
            float zMax = 1.5f;

            Vector3 center;
            Vector3 size;
            switch (generator.generateSettings.generateType)
            {
                case GenerateType.Standard:
                    center = new Vector3((xMax + xMin) / 2, (yMax + yMin) / 2, (zMax + zMin) / 2);
                    size = new Vector3(xMax - xMin, yMax - yMin, zMax - zMin);
                    break;
                case GenerateType.Flat:
                    center = new Vector3((xMax + xMin) / 2, (yMin + 13.5f + yMin) / 2, (zMax + zMin) / 2);
                    size = new Vector3(xMax - xMin, yMin + 13.5f - yMin, zMax - zMin);
                    break;
                default:
                    center = Vector3.zero;
                    size = Vector3.zero;
                    break;
            }

            generator.bounds = new Bounds(center, size);
            Debug.Log(generator.bounds + "_" + size);
            generator.background.position = center + new Vector3(0, 0, 1);
        }

        private int GetAmount(List<Cell> cells, int layer)
        {
            int layerIndex = layer - 1;
            int amount = 0;
            foreach (Cell cell in cells)
            {
                if (layerIndex < cell.Settings.Length)
                {
                    amount += cell.Settings[layerIndex];
                }
            }
            return amount;
        }

        private void SetLevelDirty()
        {
            EditorUtility.SetDirty(generator);
        }
    }
#endif
}

[System.Serializable]
public class GenerateSettings
{
    public GenerateType generateType;
    [SerializeField, Range(0, 1)] public float duplicateChance = 0.5f;
    public int elementSets = 10;
    public string difficult = "1";
    public string elementGroup = "1";
    [SerializeField, Range(0, 1)] public float strength = 0.5f;
}

[System.Serializable]
public enum GenerateType
{
    Standard,
    Flat,
}

[System.Serializable]
public class LayerSettings
{
    [SerializeField, GoodsSelector] private int[] sets;

    public int[] Sets => sets;

    public LayerSettings()
    {
        this.sets = new int[0];
    }

    public LayerSettings(int[] sets)
    {
        this.sets = sets;
    }
}

public static class LevelHelper
{

    public class GenerateParamater
    {
        public GenerateType generateType;
        public int totalSets;
        public int[] difficult;
        public int[] group;
        public float duplicateChance;
        public float randomStrength;

        public GenerateParamater(GenerateType generateType, int totalSets, int[] difficult, int[] group, float duplicateChance, float randomStrength)
        {
            this.generateType = generateType;
            this.totalSets = totalSets;
            this.difficult = difficult;
            this.group = group;
            this.duplicateChance = duplicateChance;
            this.randomStrength = randomStrength;
        }
    }

    private static readonly ShuffleBag<int> randomBagAmount1 = new ShuffleBag<int>() { 1, 1 };
    private static readonly ShuffleBag<int> randomBagAmount2 = new ShuffleBag<int>() { 1, 1, 2, 2, 2 };
    private static readonly ShuffleBag<int> randomBagAmount3 = new ShuffleBag<int>() { 1, 1, 2, 2, 2, 3, 3 };

    public static bool GenerateData(LevelGenerator generator, List<Cell> cells, GenerateParamater paramater, out LayerSettings[] layerSettings)
    {
        layerSettings = null;

        if (cells.Count < 2) return false;
        if (paramater.totalSets < 1) return false;

        switch (paramater.generateType)
        {
            case GenerateType.Standard:
                break;
            case GenerateType.Flat:
                FlatCells(generator, cells);
                break;
            default:
                break;
        }

        GenerateCells(generator, cells, paramater);

        switch (paramater.generateType)
        {
            case GenerateType.Standard:
                layerSettings = GenerateStandardLayers(generator, cells, paramater);
                break;
            case GenerateType.Flat:
                cells.Clear();
                cells.AddRange(generator.CellTilemap.GetComponentsInChildren<Cell>());
                layerSettings = GenerateFlatLayers(generator, cells, paramater);
                break;
            default:
                break;
        }


        return true;
    }

    private static void FlatCells(LevelGenerator generator, List<Cell> cells)
    {
        List<Cell> removeCells = new List<Cell>(cells.Count);
        Dictionary<int, Cell> minPositions = new Dictionary<int, Cell>();

        foreach (var cell in cells)
        {
            Vector3Int cellPosition = generator.CellTilemap.WorldToCell(cell.transform.position);

            if (minPositions.ContainsKey(cellPosition.x))
            {
                Vector3Int currentPosition = generator.CellTilemap.WorldToCell(minPositions[cellPosition.x].transform.position);
                if (cellPosition.y < currentPosition.y)
                {
                    removeCells.Add(minPositions[cellPosition.x]);
                    minPositions[cellPosition.x] = cell;
                }
                else
                {
                    removeCells.Add(cell);
                }
            }
            else
            {
                minPositions[cellPosition.x] = cell;
            }
        }

        foreach (var item in removeCells)
        {
            Object.DestroyImmediate(item.gameObject);
        }

        cells.Clear();
        cells.AddRange(minPositions.Values);
    }

    private static void GenerateCells(LevelGenerator generator, List<Cell> cells, GenerateParamater paramater)
    {
        int totalElements = paramater.totalSets * 3;

        int totalSlots = 0;

        foreach (var item in cells)
        {
            totalSlots += item.Slots.Length;
        }

        float elementPerSlot = (float)totalElements / totalSlots;

        int remainingElements = totalElements;
        int remainingSlots = totalSlots;

        for (int i = 0; i < cells.Count; i++)
        {
            if (i == cells.Count - 1)
            {
                int elementAmount = remainingElements;
                GenerateCell(generator, cells[i], elementAmount, paramater);
                remainingElements -= elementAmount;
            }
            else
            {
                if (remainingElements > 0)
                {
                    int cellSlot = cells[i].Slots.Length;
                    remainingSlots -= cellSlot;
                    int useableElements = Mathf.Min(remainingElements, Mathf.FloorToInt(cellSlot * elementPerSlot));
                    int leftRequireElements = Mathf.CeilToInt(remainingSlots * elementPerSlot);

                    if (useableElements <= 0)
                    {
                        GenerateCell(generator, cells[i], 0, paramater);
                    }
                    else
                    {
                        int minElementAmount = Mathf.Max(0, useableElements - Mathf.CeilToInt(useableElements * paramater.randomStrength));
                        int maxElementAmount = Mathf.Min(remainingElements, useableElements + Mathf.FloorToInt(useableElements * paramater.randomStrength));

                        int elementAmount = UnityEngine.Random.Range(minElementAmount, maxElementAmount);

                        if (remainingElements - elementAmount > leftRequireElements)
                        {
                            int addElementAmount = remainingElements - elementAmount - leftRequireElements;

                            elementAmount += UnityEngine.Random.Range(0, addElementAmount);
                        }

                        GenerateCell(generator, cells[i], elementAmount, paramater);
                        remainingElements -= elementAmount;
                    }
                }
                else
                {
                    GenerateCell(generator, cells[i], 0, paramater);
                }
            }
        }

        int maxLayer = 0;

        foreach (var item in cells)
        {
            if (item.Settings.Length > maxLayer)
            {
                maxLayer = item.Settings.Length;
            }
        }
    }

    private static void GenerateCell(LevelGenerator generator, Cell cell, int totalElements, GenerateParamater paramater)
    {
        if (totalElements <= 0)
        {
            cell.SetupSettings(new int[0]);
        }
        else
        {
            List<int> settings = new List<int>(totalElements);

            ShuffleBag<int> bag = null;

            if (cell.Slots.Length == 1)
            {
                bag = randomBagAmount1;
            }
            else if (cell.Slots.Length == 2)
            {
                bag = randomBagAmount2;
            }
            else
            {
                bag = randomBagAmount3;
            }

            int remainingElements = totalElements;

            while (remainingElements > 0)
            {
                int random = bag.Next();

                if (random <= remainingElements)
                {
                    settings.Add(random);
                    remainingElements -= random;
                }
            }

            switch (paramater.generateType)
            {
                case GenerateType.Standard:
                    cell.SetupSettings(settings.ToArray());
                    break;
                case GenerateType.Flat:
#if UNITY_EDITOR
                    Vector3Int originCellPosition = generator.CellTilemap.WorldToCell(cell.transform.position);
                    for (int i = 0; i < settings.Count; i++)
                    {
                        if (i == 0) cell.SetupSettings(new int[] { settings[i] });
                        else
                        {
                            Vector3Int cellPosition = new Vector3Int(originCellPosition.x, originCellPosition.y + 2 * i, 0);

                            Cell instance;

#if UNITY_EDITOR
                            if (PrefabUtility.IsPartOfPrefabAsset(cell))
                            {
                                instance = (Cell)PrefabUtility.InstantiatePrefab(cell, generator.CellTilemap.transform);
                            }
                            else
                            {
                                string path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(cell);
                                Cell prefab = AssetDatabase.LoadAssetAtPath<Cell>(path);
                                instance = (Cell)PrefabUtility.InstantiatePrefab(prefab);
                            }
                            Undo.RegisterCreatedObjectUndo(instance, "Create Cell");
#else
                            instance = Object.Instantiate(cell);
#endif

                            instance.transform.parent = generator.CellTilemap.transform;
                            instance.transform.position = generator.CellTilemap.GetCellCenterWorld(cellPosition);
                            instance.SetupSettings(new int[] { settings[i] });
                            instance.ResetName();
                        }
                    }
#endif
                    break;
            }
        }
    }

    private static LayerSettings[] GenerateStandardLayers(LevelGenerator generator, List<Cell> cells, GenerateParamater paramater)
    {
        int maxLayer = 0;

        foreach (var item in cells)
        {
            if (item.Settings.Length > maxLayer)
            {
                maxLayer = item.Settings.Length;
            }
        }

        List<int> minLayerSets = new List<int>();
        maxLayer = 1;
        for (int layer = 1; layer <= maxLayer; layer++)
        {
            int totalElementsInLayer = GetTotalElementInLayer(cells, layer);

            int currentDifficult = 0;

            if (layer - 1 < paramater.difficult.Length)
            {
                currentDifficult = paramater.difficult[layer - 1];
            }

            int setsInLayer = Mathf.CeilToInt(currentDifficult + totalElementsInLayer / 3f);

            minLayerSets.Add(setsInLayer);
        }

        int remainingSets = paramater.totalSets;

        List<int> layerSets = new List<int>();

        foreach (var item in minLayerSets)
        {
            int layerSet = Mathf.Min(remainingSets, item);

            if (layerSet > 0)
            {
                layerSets.Add(layerSet);
                remainingSets -= layerSet;
            }
            else
            {
                break;
            }
        }

        LayerSettings[] layerSettings = new LayerSettings[layerSets.Count];

        ShuffleBag<ElementData> bag = new ShuffleBag<ElementData>(ElementDatabase.Instance.GetCount());

        foreach (var item in ElementDatabase.Instance.GetAll())
        {
            int itemGroup = item.Id / 100;

            if (System.Array.FindIndex(paramater.group, group => group == itemGroup) != -1)
            {
                bag.Add(item);
            }
        }

        for (int i = 0; i < layerSettings.Length; i++)
        {
            int[] data = new int[layerSets[i]];

            for (int j = 0; j < data.Length; j++)
            {
                data[j] = bag.Next().Id;
            }

            layerSettings[i] = new LayerSettings(data);
        }

        return layerSettings;
    }

    private static LayerSettings[] GenerateFlatLayers(LevelGenerator generator, List<Cell> cells, GenerateParamater paramater)
    {
        flatCells.Clear();

        foreach (var cell in cells)
        {
            int key = generator.CellTilemap.WorldToCell(cell.transform.position).x;

            if (flatCells.ContainsKey(key))
            {
                flatCells[key].Add(cell);
            }
            else
            {
                flatCells.Add(key, new List<Cell>() { cell });
            }
        }

        int maxLayer = 0;

        foreach (var item in flatCells.Values)
        {
            if (item.Count > maxLayer)
            {
                maxLayer = item.Count;
            }
        }

        List<int> minLayerSets = new List<int>();

        for (int layer = 1; layer <= maxLayer; layer++)
        {
            int totalElementsInLayer = GetTotalElementInLayer(flatCells, layer);

            int currentDifficult = 0;

            if (layer - 1 < paramater.difficult.Length)
            {
                currentDifficult = paramater.difficult[layer - 1];
            }

            int setsInLayer = Mathf.CeilToInt(currentDifficult + totalElementsInLayer / 3f);

            minLayerSets.Add(setsInLayer);
        }

        int remainingSets = paramater.totalSets;

        List<int> layerSets = new List<int>();

        foreach (var item in minLayerSets)
        {
            int layerSet = Mathf.Min(remainingSets, item);

            if (layerSet > 0)
            {
                layerSets.Add(layerSet);
                remainingSets -= layerSet;
            }
            else
            {
                break;
            }
        }

        LayerSettings[] layerSettings = new LayerSettings[layerSets.Count];

        ShuffleBag<ElementData> bag = new ShuffleBag<ElementData>(ElementDatabase.Instance.GetCount());

        foreach (var item in ElementDatabase.Instance.GetAll())
        {
            int itemGroup = item.Id / 100;

            if (System.Array.FindIndex(paramater.group, group => group == itemGroup) != -1)
            {
                bag.Add(item);
            }
        }

        for (int i = 0; i < layerSettings.Length; i++)
        {
            int[] data = new int[layerSets[i]];

            for (int j = 0; j < data.Length; j++)
            {
                data[j] = bag.Next().Id;
            }

            layerSettings[i] = new LayerSettings(data);
        }

        return layerSettings;
    }

    private static int GetTotalElementInLayer(List<Cell> cells, int layer)
    {
        int layerIndex = layer - 1;
        int result = 0;
        foreach (Cell cell in cells)
        {
            if (layerIndex < cell.Settings.Length)
            {
                result += cell.Settings[layerIndex];
            }
        }
        return result;
    }

    private static int GetTotalElementInLayer(Dictionary<int, List<Cell>> flatCells, int layer)
    {
        int layerIndex = layer - 1;
        int result = 0;
        foreach (var cell in flatCells.Values)
        {
            if (layerIndex < cell.Count)
            {
                result += cell[layerIndex].Settings[0];
            }
        }
        return result;
    }



    private static readonly List<Slot> slots = new List<Slot>(16);
    private static readonly List<ElementPosition> elementPositions = new List<ElementPosition>(16);
    private static readonly List<int> cache = new List<int>(64);
    private static readonly List<Cell> order = new List<Cell>(64);
    private static readonly Dictionary<int, List<Cell>> flatCells = new Dictionary<int, List<Cell>>(8);
    private static Dictionary<int, int> randomBagElements = new Dictionary<int, int>(16);
    private static readonly List<int> randomBagIndexs = new List<int>(4);
    private static readonly Bag<ElementData> elementDataBag = new Bag<ElementData>(64);

    public static void FillElementData(LevelGenerator generator, List<Cell> cells, LayerSettings[] layerSettings, GenerateSettings generateSettings)
    {
        randomBagElements.Clear();

        int maxLayer = layerSettings.Length;

        foreach (var item in cells)
        {
            item.ClearAllLayer();

            if (item.Settings.Length > maxLayer)
            {
                maxLayer = item.Settings.Length;
            }
        }

        for (int i = 0; i < maxLayer; i++)
        {

            if (i < layerSettings.Length)
            {
                LayerSettings layerSetting = layerSettings[i];

                foreach (int sets in layerSetting.Sets)
                {
                    if (randomBagElements.ContainsKey(sets))
                    {
                        randomBagElements[sets] += 3;
                    }
                    else
                    {
                        randomBagElements.Add(sets, 3);
                    }
                }
            }

            order.Clear();

            foreach (var cell in cells)
            {
                if (i < cell.Settings.Length)
                {
                    order.Add(cell);
                }
            }

            order.Sort((b, a) =>
            {
                return a.Settings[i].CompareTo(b.Settings[i]);
            });

            foreach (var cell in order)
            {
                int amount = cell.Settings[i];

                randomBagIndexs.Clear();

                for (int j = 0; j < cell.Slots.Length; j++)
                {
                    randomBagIndexs.Add(j);
                }

                if (amount <= cell.Slots.Length)
                {

                    int[] layerData = new int[cell.Slots.Length];

                    for (int k = 0; k < amount; k++)
                    {
                        int index = GetRandom(randomBagIndexs);

                        int element = 0;

                        switch (k)
                        {
                            case 1:
                                if (generateSettings.duplicateChance >= UnityEngine.Random.Range(0f, 1f))
                                {
                                    element = GetRandomWithDuplicate(randomBagElements, layerData);
                                }
                                else
                                {
                                    element = GetRandomWithIgnore(randomBagElements, layerData);
                                }
                                break;
                            case 2:
                                element = GetRandomWithIgnore(randomBagElements, layerData);
                                break;
                            default:
                                element = GetRandom(randomBagElements, 2, 3);
                                break;
                        }

                        layerData[index] = element;
                    }

                    cell.AddLayer(layerData);
                }
            }
        }
    }

    public static void FillElementDataOne(LevelGenerator generator, List<Cell> cells, LayerSettings[] layerSettings, GenerateSettings generateSettings)
    {
        randomBagElements.Clear();

        int maxLayer = layerSettings.Length;

        foreach (var item in cells)
        {
            item.ClearAllLayer();

            // if (item.Settings.Length > maxLayer)
            // {
            //     maxLayer = item.Settings.Length;
            // }
        }


        //--------------------
        for (int a = 0; a < cells.Count; a++)
        {
            int idSpawn = 0;

            // if (int.Parse(LunaManager.ins.elementGroup) == 1)
            // {
            //     idSpawn = 108;
            // }
            // else if (int.Parse(LunaManager.ins.elementGroup) == 4)
            // {
            //     idSpawn = 407;
            // }
            // else if (int.Parse(LunaManager.ins.elementGroup) == 9)
            // {
            //     idSpawn = 901;
            // }
            // else
            // {
            //     idSpawn = 416;
            // }


            string[] groups = LunaManager.ins.elementGroup.Split(',');
            if (groups.Length > 0)
            {
                // Parse first group number
                if (int.TryParse(groups[0].Trim(), out int firstGroup))
                {
                    switch (firstGroup)
                    {
                        case 1:
                            idSpawn = 108;
                            break;
                        case 4:
                            idSpawn = 407;
                            break;
                        case 9:
                            idSpawn = 901;
                            break;
                        default:
                            idSpawn = 416;
                            break;
                    }
                }
                else
                {
                    idSpawn = 416; // Default if parsing fails
                }
            }
            else
            {
                idSpawn = 416; // Default if no groups
            }


            if (a == 0)
            {
                int[] firstCellLayerData = new int[cells[a].Slots.Length];
                firstCellLayerData[0] = idSpawn; // First slot
                firstCellLayerData[1] = 0;   // Middle slot empty
                firstCellLayerData[2] = idSpawn; // Last slot same as first
                cells[a].AddLayer(firstCellLayerData);
            }
            if (a == 15)
            {
                int[] layerData = new int[cells[a].Slots.Length];
                for (int b = 0; b < layerData.Length; b++)
                {
                    layerData[b] = idSpawn;
                }
                cells[a].AddLayer(layerData);
            }
        }
        //---------------------------------------------

        // foreach (var cell in cells)
        // {
        //     if (cell.Slots.Length >= 20)
        //     {
        //         int[] layerData = new int[cell.Slots.Length];

        //         // Set fixed elements in positions 15-20
        //         for (int i = 15; i <= 20; i++)
        //         {
        //             layerData[i] = 901; // Fixed element ID
        //         }

        //         cell.AddLayer(layerData);
        //     }
        // }

        // maxLayer = 0;s
        //--------------
        for (int i = 0; i < maxLayer; i++)
        {

            if (i < layerSettings.Length)
            {
                LayerSettings layerSetting = layerSettings[i];

                foreach (int sets in layerSetting.Sets)
                {
                    if (randomBagElements.ContainsKey(sets))
                    {
                        randomBagElements[sets] += 3;
                    }
                    else
                    {
                        randomBagElements.Add(sets, 3);
                    }
                }
            }

            order.Clear();

            foreach (var cell in cells)
            {
                if (i < cell.Settings.Length)
                {
                    order.Add(cell);
                }
            }

            order.Sort((b, a) =>
            {
                return a.Settings[i].CompareTo(b.Settings[i]);
            });

            foreach (var cell in order)
            {
                int amount = cell.Settings[i];

                randomBagIndexs.Clear();

                for (int j = 0; j < cell.Slots.Length; j++)
                {
                    randomBagIndexs.Add(j);
                }

                if (amount <= cell.Slots.Length)
                {

                    int[] layerData = new int[cell.Slots.Length];

                    for (int k = 0; k < amount; k++)
                    {
                        int index = GetRandom(randomBagIndexs);

                        int element = 0;

                        switch (k)
                        {
                            case 1:
                                if (generateSettings.duplicateChance >= UnityEngine.Random.Range(0f, 1f))
                                {
                                    element = GetRandomWithDuplicate(randomBagElements, layerData);
                                }
                                else
                                {
                                    element = GetRandomWithIgnore(randomBagElements, layerData);
                                }
                                break;
                            case 2:
                                element = GetRandomWithIgnore(randomBagElements, layerData);
                                break;
                            default:
                                element = GetRandom(randomBagElements, 2, 3);
                                break;
                        }

                        layerData[index] = element;
                    }

                    cell.AddLayer(layerData);
                }
            }
        }
    }
    public static void FillFlatElementData(LevelGenerator generator, List<Cell> cells, LayerSettings[] layerSettings, GenerateSettings generateSettings)
    {
        randomBagElements.Clear();

        flatCells.Clear();

        foreach (var cell in cells)
        {
            cell.ClearAllLayer();

            int key = generator.CellTilemap.WorldToCell(cell.transform.position).x;

            if (flatCells.ContainsKey(key))
            {
                flatCells[key].Add(cell);
            }
            else
            {
                flatCells.Add(key, new List<Cell>() { cell });
            }
        }

        int maxLayer = 0;

        foreach (var item in flatCells.Values)
        {
            if (item.Count > maxLayer)
            {
                maxLayer = item.Count;
            }
        }

        for (int i = 0; i < maxLayer; i++)
        {

            if (i < layerSettings.Length)
            {
                LayerSettings layerSetting = layerSettings[i];

                foreach (int sets in layerSetting.Sets)
                {
                    if (randomBagElements.ContainsKey(sets))
                    {
                        randomBagElements[sets] += 3;
                    }
                    else
                    {
                        randomBagElements.Add(sets, 3);
                    }
                }
            }

            order.Clear();

            foreach (var cell in flatCells.Values)
            {
                if (i < cell.Count)
                {
                    order.Add(cell[i]);
                }
            }

            order.Sort((b, a) =>
            {
                return a.Settings[0].CompareTo(b.Settings[0]);
            });

            foreach (var cell in order)
            {
                int amount = cell.Settings[0];

                randomBagIndexs.Clear();

                for (int j = 0; j < cell.Slots.Length; j++)
                {
                    randomBagIndexs.Add(j);
                }

                if (amount <= cell.Slots.Length)
                {

                    int[] layerData = new int[cell.Slots.Length];

                    for (int k = 0; k < amount; k++)
                    {
                        int index = GetRandom(randomBagIndexs);

                        int element = 0;

                        switch (k)
                        {
                            case 1:
                                if (generateSettings.duplicateChance >= UnityEngine.Random.Range(0f, 1f))
                                {
                                    element = GetRandomWithDuplicate(randomBagElements, layerData);
                                }
                                else
                                {
                                    element = GetRandomWithIgnore(randomBagElements, layerData);
                                }
                                break;
                            case 2:
                                element = GetRandomWithIgnore(randomBagElements, layerData);
                                break;
                            default:
                                element = GetRandom(randomBagElements, 2, 3);
                                break;
                        }

                        layerData[index] = element;
                    }

                    cell.AddLayer(layerData);
                }
            }
        }
    }

    private static int GetRandom(List<int> results)
    {
        int index = Random.Range(0, results.Count);

        int result = results[index];

        results.RemoveAt(index);

        return result;
    }

    private static int GetRandom(Dictionary<int, int> results, int priorityAmount)
    {
        cache.Clear();
        foreach (var item in results)
        {
            if (item.Value == priorityAmount)
            {
                cache.Add(item.Key);
            }
        }

        if (cache.Count > 0)
        {
            int key = cache[Random.Range(0, cache.Count)];

            results[key]--;

            if (results[key] <= 0)
            {
                results.Remove(key);
            }

            return key;
        }

        cache.Clear();
        cache.AddRange(results.Keys);
        if (cache.Count > 0)
        {
            int key = cache[Random.Range(0, cache.Count)];

            results[key]--;

            if (results[key] <= 0)
            {
                results.Remove(key);
            }

            return key;
        }

        return 0;
    }

    private static int GetRandom(Dictionary<int, int> results, int priorityAmount1, int priorityAmount2)
    {
        cache.Clear();
        foreach (var item in results)
        {
            if (item.Value == priorityAmount1)
            {
                cache.Add(item.Key);
            }
        }

        if (cache.Count > 0)
        {
            int key = cache[Random.Range(0, cache.Count)];

            results[key]--;

            if (results[key] <= 0)
            {
                results.Remove(key);
            }

            return key;
        }

        cache.Clear();
        foreach (var item in results)
        {
            if (item.Value == priorityAmount2)
            {
                cache.Add(item.Key);
            }
        }

        if (cache.Count > 0)
        {
            int key = cache[Random.Range(0, cache.Count)];

            results[key]--;

            if (results[key] <= 0)
            {
                results.Remove(key);
            }

            return key;
        }

        cache.Clear();
        cache.AddRange(results.Keys);
        if (cache.Count > 0)
        {
            int key = cache[Random.Range(0, cache.Count)];

            results[key]--;

            if (results[key] <= 0)
            {
                results.Remove(key);
            }

            return key;
        }

        return 0;
    }

    private static int GetRandomWithIgnore(Dictionary<int, int> results, int[] ignores)
    {
        cache.Clear();

        foreach (var item in results)
        {
            if (item.Value == 1)
            {
                cache.Add(item.Key);
            }
        }

        foreach (var item in ignores)
        {
            cache.Remove(item);
        }

        if (cache.Count > 0)
        {
            int key = cache[Random.Range(0, cache.Count)];

            results[key]--;

            if (results[key] <= 0)
            {
                results.Remove(key);
            }

            return key;
        }

        cache.Clear();
        cache.AddRange(results.Keys);

        foreach (var item in ignores)
        {
            cache.Remove(item);
        }

        if (cache.Count > 0)
        {
            int key = cache[Random.Range(0, cache.Count)];

            results[key]--;

            if (results[key] <= 0)
            {
                results.Remove(key);
            }

            return key;
        }

        //Log.Warning("[LevelHelper] Can't random element with ignore");

        return GetRandom(results, 1);
    }

    private static int GetRandomWithDuplicate(Dictionary<int, int> results, int[] duplicates)
    {
        for (int i = 0; i < duplicates.Length; i++)
        {

            int duplicateKey = duplicates[i];

            if (results.ContainsKey(duplicateKey))
            {
                results[duplicateKey]--;

                if (results[duplicateKey] <= 0)
                {
                    results.Remove(duplicateKey);
                }

                return duplicateKey;
            }
        }

        //Log.Warning("[LevelHelper] Can't random element with duplicate");

        return GetRandom(results, 1);
    }




    public static void CreatePreview(LevelGenerator generator, List<Cell> cells, LevelHelper.GenerateParamater generateParamater)
    {
        switch (generateParamater.generateType)
        {
            case GenerateType.Standard:
                CreateStandardPreviewOneLayer(generator, cells, generateParamater);
                //CreateStandardPreview(generator, cells, generateParamater);
                break;
            case GenerateType.Flat:
                CreateFlatPreview(generator, cells, generateParamater);
                break;
            default:
                break;
        }
    }


    // private static void CreateStandardPreview(LevelGenerator generator, List<Cell> cells, LevelHelper.GenerateParamater generateParamater) {
    //     Transform container = generator.ElementsContainer;
    //     LayerSettings[] layerSettings = generator.LayerSettings;

    //     randomBagElements.Clear();

    //     int maxLayer = layerSettings.Length;

    //     foreach (var item in cells) {
    //         if (item.Settings.Length > maxLayer) {
    //             maxLayer = item.Settings.Length;
    //         }
    //     }

    //     for (int i = 0; i < maxLayer; i++) {

    //         if (i < layerSettings.Length) {
    //             LayerSettings layerSetting = layerSettings[i];

    //             foreach (int sets in layerSetting.Sets) {
    //                 if (randomBagElements.ContainsKey(sets)) {
    //                     randomBagElements[sets] += 3;
    //                 } else {
    //                     randomBagElements.Add(sets, 3);
    //                 }
    //             }
    //         }

    //         order.Clear();

    //         foreach (var cell in cells) {
    //             if (i < cell.Settings.Length) {
    //                 order.Add(cell);
    //             }
    //         }

    //         order.Sort((b, a) => {
    //             return a.Settings[i].CompareTo(b.Settings[i]);
    //         });

    //         foreach (var cell in order) {
    //             int amount = cell.Settings[i];

    //             randomBagIndexs.Clear();

    //             for (int j = 0; j < cell.Slots.Length; j++) {
    //                 randomBagIndexs.Add(j);
    //             }

    //             if (amount <= cell.Slots.Length) {

    //                 int[] layerData = new int[cell.Slots.Length];

    //                 for (int k = 0; k < amount; k++) {
    //                     int index = GetRandom(randomBagIndexs);

    //                     int element = 0;

    //                     switch (k) {
    //                         case 1:
    //                             if (generateParamater.duplicateChance >= UnityEngine.Random.Range(0f, 1f)) {
    //                                 element = GetRandomWithDuplicate(randomBagElements, layerData);
    //                             } else {
    //                                 element = GetRandomWithIgnore(randomBagElements, layerData);
    //                             }
    //                             break;
    //                         case 2:
    //                             element = GetRandomWithIgnore(randomBagElements, layerData);
    //                             break;
    //                         default:
    //                             element = GetRandom(randomBagElements, 2, 3);
    //                             break;
    //                     }

    //                     layerData[index] = element;

    //                     CreateElementPreview(container, cell, i, index, element);
    //                 }
    //             }
    //         }
    //     }
    // }

    private static void CreateStandardPreviewOneLayer(LevelGenerator generator, List<Cell> cells, LevelHelper.GenerateParamater generateParamater)
    {
        Transform container = generator.ElementsContainer;
        LayerSettings[] layerSettings = generator.LayerSettings;

        randomBagElements.Clear();

        int maxLayer = layerSettings.Length;


        foreach (var item in cells)
        {
            if (item.Settings.Length > maxLayer)
            {
                maxLayer = item.Settings.Length;
            }
        }
        for (int i = 0; i < maxLayer; i++)
        {

            if (i < layerSettings.Length)
            {
                LayerSettings layerSetting = layerSettings[i];

                foreach (int sets in layerSetting.Sets)
                {
                    if (randomBagElements.ContainsKey(sets))
                    {
                        randomBagElements[sets] += 3;
                    }
                    else
                    {
                        randomBagElements.Add(sets, 3);
                    }
                }
            }

            order.Clear();

            foreach (var cell in cells)
            {
                if (i < cell.Settings.Length)
                {
                    order.Add(cell);
                }
            }

            order.Sort((b, a) =>
            {
                return a.Settings[i].CompareTo(b.Settings[i]);
            });

            foreach (var cell in order)
            {
                int amount = cell.Settings[i];

                randomBagIndexs.Clear();

                for (int j = 0; j < cell.Slots.Length; j++)
                {
                    randomBagIndexs.Add(j);
                }

                if (amount <= cell.Slots.Length)
                {

                    int[] layerData = new int[cell.Slots.Length];

                    for (int k = 0; k < amount; k++)
                    {
                        int index = GetRandom(randomBagIndexs);

                        int element = 0;

                        switch (k)
                        {
                            case 1:
                                if (generateParamater.duplicateChance >= UnityEngine.Random.Range(0f, 1f))
                                {
                                    element = GetRandomWithDuplicate(randomBagElements, layerData);
                                }
                                else
                                {
                                    element = GetRandomWithIgnore(randomBagElements, layerData);
                                }
                                break;
                            case 2:
                                element = GetRandomWithIgnore(randomBagElements, layerData);
                                break;
                            default:
                                element = GetRandom(randomBagElements, 2, 3);
                                break;
                        }

                        layerData[index] = element;

                        CreateElementPreview(container, cell, i, index, element);
                    }
                }
            }
        }
    }

    private static void CreateFlatPreview(LevelGenerator generator, List<Cell> cells, LevelHelper.GenerateParamater generateParamater)
    {
        Transform container = generator.ElementsContainer;
        LayerSettings[] layerSettings = generator.LayerSettings;

        flatCells.Clear();

        foreach (var cell in cells)
        {
            int key = generator.CellTilemap.WorldToCell(cell.transform.position).x;

            if (flatCells.ContainsKey(key))
            {
                flatCells[key].Add(cell);
            }
            else
            {
                flatCells.Add(key, new List<Cell>() { cell });
            }
        }

        int maxLayer = 0;

        foreach (var item in flatCells.Values)
        {
            if (item.Count > maxLayer)
            {
                maxLayer = item.Count;
            }
        }

        randomBagElements.Clear();

        for (int i = 0; i < maxLayer; i++)
        {

            if (i < layerSettings.Length)
            {
                LayerSettings layerSetting = layerSettings[i];

                foreach (int sets in layerSetting.Sets)
                {
                    if (randomBagElements.ContainsKey(sets))
                    {
                        randomBagElements[sets] += 3;
                    }
                    else
                    {
                        randomBagElements.Add(sets, 3);
                    }
                }
            }

            order.Clear();

            foreach (var cell in flatCells.Values)
            {
                if (i < cell.Count)
                {
                    order.Add(cell[i]);
                }
            }

            order.Sort((b, a) =>
            {
                return a.Settings[0].CompareTo(b.Settings[0]);
            });

            foreach (var cell in order)
            {
                int amount = cell.Settings[0];

                randomBagIndexs.Clear();

                for (int j = 0; j < cell.Slots.Length; j++)
                {
                    randomBagIndexs.Add(j);
                }

                if (amount <= cell.Slots.Length)
                {

                    int[] layerData = new int[cell.Slots.Length];

                    for (int k = 0; k < amount; k++)
                    {
                        int index = GetRandom(randomBagIndexs);

                        int element = 0;

                        switch (k)
                        {
                            case 1:
                                if (generateParamater.duplicateChance >= UnityEngine.Random.Range(0f, 1f))
                                {
                                    element = GetRandomWithDuplicate(randomBagElements, layerData);
                                }
                                else
                                {
                                    element = GetRandomWithIgnore(randomBagElements, layerData);
                                }
                                break;
                            case 2:
                                element = GetRandomWithIgnore(randomBagElements, layerData);
                                break;
                            default:
                                element = GetRandom(randomBagElements, 2, 3);
                                break;
                        }

                        layerData[index] = element;

                        CreateElementPreview(container, cell, 0, index, element);
                    }
                }
            }
        }
    }

    private static ElementItem CreateElementPreview(Transform container, Cell cell, int layer, int index, int element)
    {
        Slot slot = cell.Slots[index];

        Vector3 position = slot.View.Container.position + Cell.offset * 2 * layer;

        ElementData data = ElementDatabase.Instance.GetDataById(element);

        ElementItem instance = Object.Instantiate(data.Prefab, position, Quaternion.identity, container);

        return instance;
    }



    public static void ShuffleData(List<Cell> cells, out LayerSettings[] layerSettings)
    {
        randomBagElements.Clear();

        foreach (Cell cell in cells)
        {
            int[] settings = new int[cell.LayerCount];

            for (int i = 0; i < settings.Length; i++)
            {
                settings[i] = cell.GetElementCountInLayer(i);

                foreach (int element in cell.LayerDatas[i])
                {
                    if (element != 0)
                    {
                        if (randomBagElements.ContainsKey(element))
                        {
                            randomBagElements[element]++;
                        }
                        else
                        {
                            randomBagElements.Add(element, 1);
                        }
                    }
                }
            }

            cell.SetupSettings(settings);
        }

        int totalElements = 0;
        int totalSets = 0;
        elementDataBag.Clear();

        foreach (var item in randomBagElements)
        {
            totalElements += item.Value;
            int sets = Mathf.CeilToInt(item.Value / 3f);

            if (sets > 0)
            {

                ElementDatabase.Instance.TryGetDataById(item.Key, out ElementData elementData);
                if (elementData == null) continue;

                for (int i = 0; i < sets; i++)
                {
                    elementDataBag.Add(elementData);
                }
                totalSets += sets;
            }
        }

        //Log.Info(Utility.Text.Format("[LevelHelper] Shuffle {0} sets with {1} sets.", totalSets, elementDataBag.Count));

        int maxLayer = 0;

        foreach (var item in cells)
        {
            if (item.Settings.Length > maxLayer)
            {
                maxLayer = item.Settings.Length;
            }
        }

        List<int> minLayerSets = new List<int>();

        for (int layer = 1; layer <= maxLayer; layer++)
        {
            int totalElementsInLayer = GetTotalElementInLayer(cells, layer);

            int currentDifficult = 0;

            int setsInLayer = Mathf.CeilToInt(currentDifficult + totalElementsInLayer / 3f);

            minLayerSets.Add(setsInLayer);
        }

        int remainingSets = totalSets;

        List<int> layerSets = new List<int>();

        foreach (var item in minLayerSets)
        {
            int layerSet = Mathf.Min(remainingSets, item);

            if (layerSet > 0)
            {
                layerSets.Add(layerSet);
                remainingSets -= layerSet;
            }
            else
            {
                break;
            }
        }

        layerSettings = new LayerSettings[layerSets.Count];

        for (int i = 0; i < layerSettings.Length; i++)
        {
            int[] data = new int[layerSets[i]];

            for (int j = 0; j < data.Length; j++)
            {
                data[j] = elementDataBag.Next().Id;
            }

            layerSettings[i] = new LayerSettings(data);
        }

        //Log.Info(Utility.Text.Format("[LevelHelper] Shuffle completed {0} sets.", totalSets - remainingSets));
    }


    public static List<ElementPosition> FindCompleteRandomSets(List<Cell> cells, int removeSets)
    {
        randomBagElements.Clear();

        foreach (Cell cell in cells)
        {
            if (cell.LayerCount > 0)
            {
                foreach (int element in cell.GetLayerOnTop())
                {
                    if (element != 0)
                    {
                        if (randomBagElements.ContainsKey(element))
                        {
                            randomBagElements[element]++;
                        }
                        else
                        {
                            randomBagElements.Add(element, 1);
                        }
                    }
                }
            }
        }

        elementDataBag.Clear();

        foreach (var item in randomBagElements)
        {
            int sets = Mathf.CeilToInt(item.Value / 3f);

            if (sets > 0)
            {
                ElementDatabase.Instance.TryGetDataById(item.Key, out ElementData elementData);
                if (elementData == null) continue;

                for (int i = 0; i < sets; i++)
                {
                    elementDataBag.Add(elementData);
                }
            }
        }

        int removeableSets = Mathf.Min(randomBagElements.Count, removeSets);

        elementPositions.Clear();

        for (int i = 0; i < removeableSets; i++)
        {
            ElementData elementToRemove = elementDataBag.Next();

            int removedAmount = FindCompletElementSet(cells, elementToRemove.Id, elementPositions);

            //Log.Info(Utility.Text.Format("[LevelHelper] Find {0} complete elements with id {1}.", removedAmount, elementToRemove.Id));
        }

        return elementPositions;
    }

    public static List<ElementPosition> FindCompleteRandomSets(List<Cell> cells, List<Cell> cellsCanSeeInScreen, int removeSets)
    {
        randomBagElements.Clear();

        foreach (Cell cell in cellsCanSeeInScreen)
        {
            if (cell.LayerCount > 0)
            {
                foreach (int element in cell.GetLayerOnTop())
                {
                    if (element != 0)
                    {
                        if (randomBagElements.ContainsKey(element))
                        {
                            randomBagElements[element]++;
                        }
                        else
                        {
                            randomBagElements.Add(element, 1);
                        }
                    }
                }
            }
        }

        elementDataBag.Clear();

        foreach (var item in randomBagElements)
        {
            int sets = Mathf.CeilToInt(item.Value / 3f);

            if (sets > 0)
            {
                ElementDatabase.Instance.TryGetDataById(item.Key, out ElementData elementData);
                if (elementData == null) continue;

                for (int i = 0; i < sets; i++)
                {
                    elementDataBag.Add(elementData);
                }
            }
        }

        int removeableSets = Mathf.Min(randomBagElements.Count, removeSets);

        elementPositions.Clear();

        for (int i = 0; i < removeableSets; i++)
        {
            ElementData elementToRemove = elementDataBag.Next();

            int removedAmount = FindCompletElementSet(cells, elementToRemove.Id, elementPositions);

            //Log.Info(Utility.Text.Format("[LevelHelper] Find {0} complete elements with id {1}.", removedAmount, elementToRemove.Id));
        }

        return elementPositions;
    }

    private static int FindCompletElementSet(List<Cell> cells, int elementId, List<ElementPosition> result)
    {

        int removedAmount = 0;

        int maxLayer = 0;

        foreach (var item in cells)
        {
            if (item.LayerCount > maxLayer)
            {
                maxLayer = item.LayerCount;
            }
        }

        for (int i = 0; i < maxLayer; i++)
        {

            foreach (var cell in cells)
            {

                if (i < cell.LayerCount)
                {

                    int[] layerData = cell.LayerDatas[i];

                    for (int j = 0; j < layerData.Length; j++)
                    {
                        if (layerData[j] == elementId)
                        {

                            result.Add(new ElementPosition(cell, i, j, cell.LayerDatas[i][j]));

                            removedAmount++;

                            if (removedAmount == 3) return removedAmount;

                        }
                    }
                }
            }
        }

        return removedAmount;
    }

    public static List<Slot> RemoveElements(List<Cell> cells, List<ElementPosition> elementPositions)
    {
        slots.Clear();

        foreach (ElementPosition elementPosition in elementPositions)
        {
            Cell cell = elementPosition.Cell;
            int layer = elementPosition.Layer;
            int index = elementPosition.Index;
            int element = elementPosition.Element;

            cell.LayerDatas[layer][index] = 0;

            if (layer == 0) cell.Slots[index].DestroyElement();
            else if (layer == 1) cell.Slots[index].DestroyPendingElement();

            slots.Add(cell.Slots[index]);
        }

        //Log.Info(Utility.Text.Format("[LevelHelper] Remove {0} elements.", elementPositions.Count));

        Recheck(cells);

        return slots;
    }


    public static List<ElementPosition> FindReplaceRandomSets(List<Cell> cells, int replaceSets, out int replaceElementId)
    {
        int maxLayer = 0;

        foreach (Cell item in cells)
        {
            if (item.LayerCount > maxLayer)
            {
                maxLayer = item.LayerCount;
            }
        }

        randomBagElements.Clear();

        for (int i = 0; i < maxLayer; i++)
        {
            foreach (Cell cell in cells)
            {
                if (i < cell.LayerCount)
                {
                    foreach (int element in cell.GetLayer(i))
                    {
                        if (element != 0)
                        {
                            if (!randomBagElements.ContainsKey(element))
                            {
                                randomBagElements.Add(element, 1);
                            }
                            else
                            {
                                randomBagElements[element]++;
                            }
                        }
                    }
                }
            }

            if (randomBagElements.Count >= (replaceSets + 1)) break;
        }

        elementDataBag.Clear();

        foreach (var item in randomBagElements)
        {
            int sets = Mathf.CeilToInt(item.Value / 3f);
            ElementDatabase.Instance.TryGetDataById(item.Key, out ElementData elementData);
            if (elementData == null) continue;

            for (int i = 0; i < sets; i++)
            {
                elementDataBag.Add(elementData);
            }
        }

        ElementData toElementData = elementDataBag.Next();
        replaceElementId = toElementData.Id;

        for (int i = elementDataBag.Count - 1; i >= 0; i--)
        {
            if (elementDataBag[i].Id == replaceElementId)
            {
                elementDataBag.RemoveAt(i);
            }
        }

        int replaceableSets = Mathf.Min(replaceSets, elementDataBag.Count);

        //Log.Info(Utility.Text.Format("[LevelHelper] Find {0} replace sets.", replaceableSets));

        elementPositions.Clear();

        for (int i = 0; i < replaceableSets; i++)
        {
            ElementData fromElementData = elementDataBag.Next();
            int replacedAmount = FindReplaceElementSet(cells, fromElementData.Id, toElementData.Id, maxLayer, elementPositions);

            //Log.Info(Utility.Text.Format("[LevelHelper] Find {0} replace elements form id {1} to id {2}.", replacedAmount, fromElementData.Id, toElementData.Id));
        }

        return elementPositions;
    }

    public static int FindReplaceElementSet(List<Cell> cells, int fromElementId, int toElementId, int maxLayer, List<ElementPosition> result)
    {
        int replacedAmount = 0;

        for (int i = 0; i < maxLayer; i++)
        {
            foreach (Cell cell in cells)
            {
                if (i < cell.LayerCount)
                {
                    int[] layerData = cell.LayerDatas[i];

                    for (int j = 0; j < layerData.Length; j++)
                    {
                        if (layerData[j] == fromElementId)
                        {

                            replacedAmount++;
                            result.Add(new ElementPosition(cell, i, j, cell.LayerDatas[i][j]));

                            if (replacedAmount == 3) return replacedAmount;
                        }
                    }
                }
            }
        }

        return replacedAmount;
    }

    public static List<Slot> ReplaceElements(List<Cell> cells, List<ElementPosition> elementPositions, int replaceElementId)
    {
        slots.Clear();

        foreach (ElementPosition elementPosition in elementPositions)
        {
            Cell cell = elementPosition.Cell;
            int layer = elementPosition.Layer;
            int index = elementPosition.Index;
            int element = elementPosition.Element;

            cell.LayerDatas[layer][index] = replaceElementId;

            if (layer == 0) cell.Slots[index].ChangeElement(replaceElementId);
            else if (layer == 1) cell.Slots[index].ChangePendingElement(replaceElementId);

            slots.Add(cell.Slots[index]);
        }

        //Log.Info(Utility.Text.Format("[LevelHelper] Replace {0} elements.", elementPositions.Count));

        return slots;
    }



    public static void Recheck(List<Cell> cells)
    {
        List<Cell> removedCells = TryRemoveEmptyLayer(cells);

        if (removedCells.Count > 0)
        {
            foreach (var item in removedCells)
            {
                item.FillElements();
            }
        }
    }



    public static bool FindHints(List<Cell> cells, out Slot from, out Slot to)
    {
        order.Clear();
        order.AddRange(cells);
        order.Sort(Cell.hintsComparer);

        foreach (Cell cell in order)
        {
            if (cell.LayerCount > 0 && !cell.IsFull)
            {
                var layerData = cell.LayerDatas[0];

                for (int i = 0; i < layerData.Length; i++)
                {
                    if (layerData[i] != 0)
                    {
                        from = FindSlot(cells, layerData[i], cell);
                        to = cell.GetEmptySlot();
                        if (from != null && to != null)
                        {
                            return true;
                        }
                    }
                }
            }
        }

        order.Sort(Cell.amountComparer);

        foreach (Cell cell in order)
        {
            if (cell.LayerCount > 0 && !cell.IsFull)
            {
                var layerData = cell.LayerDatas[0];

                for (int i = 0; i < layerData.Length; i++)
                {
                    if (layerData[i] == 0)
                    {
                        from = FindAnySlot(order, cell);
                        to = cell.Slots[i];
                        if (from != null && to != null)
                        {
                            return true;
                        }
                    }
                }
            }
        }

        from = to = null;
        return false;
    }

    private static Slot FindSlot(List<Cell> cells, int elementId, Cell ignoreCell)
    {
        foreach (var cell in cells)
        {
            if (cell == ignoreCell) continue;

            if (cell.LayerCount > 0)
            {
                var layerData = cell.LayerDatas[0];

                for (int i = 0; i < layerData.Length; i++)
                {
                    if (layerData[i] == elementId)
                    {
                        return cell.Slots[i];
                    }
                }
            }
        }
        return null;
    }

    private static Slot FindAnySlot(List<Cell> cells, Cell ignoreCell)
    {
        for (int i = cells.Count - 1; i >= 0; i--)
        {
            Cell cell = cells[i];
            if (cell == ignoreCell) continue;

            if (cell.LayerCount > 0)
            {
                var layerData = cell.LayerDatas[0];

                for (int j = 0; j < layerData.Length; j++)
                {
                    if (layerData[j] != 0)
                    {
                        return cell.Slots[j];
                    }
                }
            }
        }
        return null;
    }

    private static List<Cell> TryRemoveEmptyLayer(List<Cell> cells)
    {
        order.Clear();

        for (int i = 0; i < cells.Count; i++)
        {
            bool refresh = false;

            for (int j = cells[i].LayerCount - 1; j >= 0; j--)
            {
                if (IsLayerEmpty(cells[i].LayerDatas[j]))
                {
                    cells[i].LayerDatas.RemoveAt(j);

                    if (j <= 1) refresh = true;
                }
            }

            if (refresh)
            {
                order.Add(cells[i]);
            }
        }

        return order;
    }

    public static bool IsLayerEmpty(int[] layer)
    {
        foreach (var item in layer)
        {
            if (item != 0) return false;
        }
        return true;
    }
}

public class ElementPosition
{
    private Cell cell;
    private int layer;
    private int index;
    private int element;

    public Cell Cell => cell;
    public int Layer => layer;
    public int Index => index;
    public int Element => element;

    public ElementPosition(Cell cell, int layer, int index, int element)
    {
        this.cell = cell;
        this.layer = layer;
        this.index = index;
        this.element = element;
    }
}

public enum LevelDifficulty
{
    None = 0,
    Normal = 1,
    Hard = 2
}

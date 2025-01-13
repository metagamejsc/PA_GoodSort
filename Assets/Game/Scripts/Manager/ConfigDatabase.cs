using UnityEngine;
using HAVIGAME;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ConfigDatabase", menuName = "Database/ConfigDatabase")]
public class ConfigDatabase : Database<ConfigDatabase>
{
    [SerializeField] private int maxLevel;
    [SerializeField] private ItemStack[] defaultInventory;
    [SerializeField] private string defaultValueFormat = "#,##0";
    [SerializeField] private Material uiGrayscale;
    [SerializeField] private ModelData[] defaultWalls;
    [SerializeField] private ModelData[] defaultPieces;
    [SerializeField] private int heartRegenCooldown = 300;
    [SerializeField] private int maxHeart = 5;
    [SerializeField] private int levelWinstreak = 12;
    [SerializeField] private int levelStarterPack = 5;
    [SerializeField] private int levelSpecialPack = 10;
    [SerializeField] private int levelRainOfBooster = 20;
    [SerializeField] private List<DoubleItem> doubleItems;
    [SerializeField] private AudioConfigData audioConfig;
    [SerializeField] private VFXConfigData vfxConfig;
    public int MaxLevel => maxLevel;

    public ItemStack[] DefaultInventory => defaultInventory;

    public string DefaultValueFormat => defaultValueFormat;

    public ModelData[] DefaultWalls => defaultWalls;
    public ModelData[] DefaultPieces => defaultPieces;

    public int HeartRegenCooldown => heartRegenCooldown;
    public int MaxHeart => maxHeart;
    public int LevelWinstreak => levelWinstreak;
    public int LevelStarterPack => levelStarterPack;
    public int LevelSpecialPack => levelSpecialPack;
    public int LevelRainOfBooster => levelRainOfBooster;

    public AudioConfigData AudioConfig => audioConfig;
    public VFXConfigData VfxConfig => vfxConfig;
    public Material UiGrayscale => uiGrayscale;
    public List<DoubleItem> DoubleItems => doubleItems;


    [System.Serializable]
    public class AudioConfigData
    {
        [Header("[Music]")]
        public GameAudio home;
        public GameAudio loading;
        public GameAudio ingame;
        public GameAudio victory;
        public GameAudio lose;
        public GameAudio building;


        [Header("[Sound FX]")]

        [Header("UI")]
        public GameAudio buttonPress;
        public GameAudio openChest;
        public GameAudio iapComplete;

        [Header("Ingame")]
        public GameAudio pickElement;
        public GameAudio dropElement;
        public GameAudio mergeElement;
        public GameAudio starCollect;
        public GameAudio itemCollect;
        public GameAudio tickSound;
        public GameAudio lastTickSound;
        public GameAudio breakSound;

        [Header("Battle")]
        public GameAudio startPhase;
        public GameAudio endPhase;
        public GameAudio loseBattle;
        public GameAudio winBattle;

        [Header("Booster")]
        public GameAudio smallHammer;
        public GameAudio magicWand;
        public GameAudio timeFreeze;
        public GameAudio reroll;
        public GameAudio bigHammer;
        public GameAudio moreTime;
        public GameAudio doubleStar;

        [Header("Home")]
        public GameAudio buildFurniture;
        public GameAudio unlockFurniture;
        public GameAudio completeRoom;
        public GameAudio unlockRoom;

        public GameAudio bling;
        public GameAudio unlock;
        public GameAudio firePaper;

        [Header("Card")]
        public GameAudio card1;
        public GameAudio card2;
        public GameAudio card3;
        public GameAudio card4;
        public GameAudio card5;

        public GameAudio unlockAnimCard;

        [Header("Battle")]
        public GameAudio battleSearch;
        public GameAudio searchBot;
        public GameAudio doneSearch;
    }

    [System.Serializable]
    public class GameAudio
    {


       
    }


    [System.Serializable]
    public class VFXConfigData
    {
        [Header("Ingame")]
        public GameVFX merge;
        public GameVFX merge2;
        public GameVFX merge3;

        public GameVFX[] mergeComboText;

        public GameVFX dragHighlight;



        [Header("Home")]
        public GameVFX buildFurniture;
    }

    [System.Serializable]
    public class GameVFX
    {
        [SerializeField] public ParticleSystem[] particles;
        [SerializeField] public GameAudio audios;


        public ParticleSystem Play(Vector3 position, int capacity = 4)
        {
            if (particles.Length > 0)
            {
                
            }

            return null;
        }

        public ParticleSystem Play(Vector3 position, Quaternion rotation)
        {
            if (particles.Length > 0)
            {
               
            }

            return null;
        }

        public ParticleSystem Play(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            if (particles.Length > 0)
            {
               
            }

            return null;
        }

        public void PlayAudio()
        {
            if (audios != null)
            {
                
            }
        }
    }
    [System.Serializable]
    public struct DoubleItem
    {
        [SerializeField, ConstantField(typeof(ItemID))] private int id;

        public int Id => id;
    }


}

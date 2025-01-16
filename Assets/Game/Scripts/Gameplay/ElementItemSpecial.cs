using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public interface ICollectable
{
    
}

public class ElementItemSpecial : ElementItem, ICollectable
{ 
    private int id = 0;

    [SerializeField] private GameObject dropPrefab;
    //[SerializeField] private UIParticle blinkParticle;
    
}

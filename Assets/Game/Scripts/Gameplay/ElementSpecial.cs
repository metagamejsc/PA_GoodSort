using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public interface ICollectable
{
    public void Collect(BagColllector bagColllector);
}

public class ElementSpecial : Element, ICollectable
{
    private int id = 0;

    [SerializeField] private GameObject dropPrefab;
    //[SerializeField] private UIParticle blinkParticle;

    public void Init(int id)
    {
        this.id = id;
    }

    public void Collect(BagColllector bagColllector)
    {
        bagColllector.AddItem(id, 1);
        this.gameObject.SetActive(false);

        /*GameObject dropPrefabClone = Instantiate(dropPrefab, bagColllector.Container.ImgIcon.transform);
        dropPrefabClone.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, -1);

        dropPrefabClone.transform.DOLocalMove(new Vector3(0, 0, -5), 1.5f).SetEase(Ease.InBack).OnComplete(() =>
        {
            //ConfigDatabase.Instance.AudioConfig.itemCollect.Play();
            /*bagColllector.Container.SetModel(bagColllector.GetAmountById(id));
            bagColllector.Container.Show();#1#
            //UIParticle gameObject = Instantiate(blinkParticle, bagColllector.Container.ImgIcon.transform);
            gameObject.transform.localPosition = Vector3.zero;
            //gameObject.Play();
            Destroy(dropPrefabClone);
        });*/
    }
}

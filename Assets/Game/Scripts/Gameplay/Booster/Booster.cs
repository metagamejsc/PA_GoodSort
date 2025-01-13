using System.Collections.Generic;
using UnityEngine;

public abstract class Booster : MonoBehaviour {
    public static readonly IComparer<Booster> comparer = new BoosterComparer();

    public abstract int Id { get; }
    public virtual int Order => 0;

    public virtual bool CanUse {
        get
        {

            return true;
        }
    }

    public virtual void Initialize() {
    }

    public virtual void Destroy() {

    }

    public abstract void Use(System.Action<bool> callback);

    private class BoosterComparer : IComparer<Booster> {
        public int Compare(Booster x, Booster y) {
            return x.Order.CompareTo(y.Order);
        }
    }
}

using UnityEngine;
using Spine.Unity;
using Spine;
using System;

public class SkeletonGraphicUI : MonoBehaviour {
    [SerializeField] private SkeletonGraphic skeletonGraphic;

    public void ClearTrack()
    {
        skeletonGraphic.AnimationState.ClearTrack(0);
    }

    public void PlayAnimation(string animation, bool loop = true, Action onCompleted = null) {
        TrackEntry trackEntry =  skeletonGraphic.AnimationState.SetAnimation(0, animation, loop);

        if (onCompleted != null) {
            trackEntry.Complete += (e) => { onCompleted?.Invoke(); };
        }
    }

    public void ChangeSkin(string skin) {
        skeletonGraphic.Skeleton.SetSkin(skin);
        skeletonGraphic.Skeleton.SetSlotsToSetupPose();
    }

    public void ChangeSkeletonData(SkeletonDataAsset skeletonData) {
        skeletonGraphic.skeletonDataAsset = skeletonData;
        skeletonGraphic.Initialize(true);
    }
}

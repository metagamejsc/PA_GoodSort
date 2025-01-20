using UnityEngine;

public abstract class Tutorial : MonoBehaviour {
    public abstract bool Playable { get; }
    public abstract bool IsPlaying { get; }
    public virtual void OnLevelStarted() { }
    public virtual void OnLevelFinished() { }
    public abstract void StartTutorial(float delay);
    public abstract void StopTutorial();
}

using System.Collections;
using UnityEngine;

// Hit stop: on a strong hit the game stops for a moment, so the hit feels heavier.
// Time ALWAYS comes back to normal:
// - only starts when time is normal (not on pause, not on the results screen, not during another stop);
// - pause and the results screen call Cancel() and then set the time themselves;
// - if the level is unloaded in the middle of a stop, OnDisable gives the time back.
// On the LevelManager object (tag GameController).
public class HitStop : MonoBehaviour
{
    [SerializeField] float stopTime = 0.05f;   // real seconds

    bool stopping;                             // a stop is running now

    // Strong events call this: boss hit, Aru hurt, enemy defeated
    public static void Play()
    {
        GameObject manager = GameObject.FindWithTag("GameController");
        if (manager != null) manager.GetComponent<HitStop>().Begin();
    }

    void Begin()
    {
        if (!SaveSystem.Current.effectsOn) return;      // "Effects" toggle is off
        if (stopping || Time.timeScale != 1f) return;   // already stopped, or pause / results: do nothing
        StartCoroutine(Stop());
    }

    IEnumerator Stop()
    {
        stopping = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(stopTime);   // real time: game time is standing
        stopping = false;
        Time.timeScale = 1f;
    }

    // Pause or results opened during the stop: forget the stop, they own the time now
    public void Cancel()
    {
        StopAllCoroutines();
        stopping = false;
    }

    void OnDisable()
    {
        if (stopping) Time.timeScale = 1f;   // level unloaded in the middle of the stop
        Cancel();
    }
}

using TMPro;
using UnityEngine;

// Shows the average FPS in the corner of the screen, e.g. "58 FPS".
// Uses unscaled time, so pause (timeScale = 0) and hit stop do not break the number.
// The text is shown only when the "FPS" toggle is on (SaveSystem.Current.showFps).
public class FpsCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI fpsText;
    [SerializeField] float updateInterval = 0.5f;   // seconds between text updates

    int frames;     // frames counted since the last update
    float time;     // real seconds passed since the last update

    void Awake()
    {
        // Android caps games at 30 FPS by default, ask for 60
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        // Turn the text object on or off to match the saved setting
        bool show = SaveSystem.Current.showFps;
        if (fpsText.gameObject.activeSelf != show)
        {
            fpsText.gameObject.SetActive(show);
            frames = 0;     // start a fresh measurement when the text appears
            time = 0f;
        }
        if (!show) return;  // hidden: no counting

        frames++;
        time += Time.unscaledDeltaTime;   // real time, ignores Time.timeScale

        if (time >= updateInterval)
        {
            int fps = Mathf.RoundToInt(frames / time);   // average over the interval
            fpsText.text = fps + " FPS";
            fpsText.color = fps >= 30 ? Color.green : Color.red;

            frames = 0;
            time = 0f;
        }
    }
}

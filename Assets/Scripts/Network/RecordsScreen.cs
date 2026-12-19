using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Экран «Рекорды» и поле имени игрока в главном меню. UI строится кодом при загрузке сцены MainMenu,
// поэтому сцену руками менять не нужно. Три состояния: загрузка → список → ошибка с кнопкой «Повторить».
public class RecordsScreen : MonoBehaviour
{
    TMP_FontAsset font;
    GameObject panel;
    TMP_Text statusText;    // «Загрузка...» / ошибка
    TMP_Text listText;      // сами рекорды
    GameObject retryButton;
    RectTransform spinner;

    // Unity вызывает это само после загрузки первой сцены; дальше слушаем смену сцен
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) => TryCreate(scene);
        TryCreate(SceneManager.GetActiveScene());
    }

    static void TryCreate(Scene scene)
    {
        if (scene.name != "MainMenu") return;
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;
        canvas.gameObject.AddComponent<RecordsScreen>();
    }

    void Start()
    {
        TMP_Text anyText = FindAnyObjectByType<TMP_Text>();     // шрифт меню (с кириллицей)
        font = anyText != null ? anyText.font : TMP_Settings.defaultFontAsset;

        // Кнопка «Рекорды» и поле имени — в правом верхнем углу
        CreateButton(transform, "Рекорды", new Vector2(1f, 1f), new Vector2(-130f, -50f), new Vector2(220f, 70f), Open);
        CreateNameInput(transform, new Vector2(1f, 1f), new Vector2(-130f, -130f));

        // Панель рекордов (скрыта)
        panel = new GameObject("RecordsPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(transform, false);
        Stretch(panel.GetComponent<RectTransform>());
        panel.GetComponent<Image>().color = new Color(0.03f, 0.05f, 0.12f, 0.95f);

        CreateText(panel.transform, "Рекорды", 56, new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(800f, 80f));
        listText = CreateText(panel.transform, "", 30, new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(900f, 560f));
        statusText = CreateText(panel.transform, "", 36, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(900f, 80f));

        GameObject spin = new GameObject("Spinner", typeof(RectTransform), typeof(Image));
        spin.transform.SetParent(panel.transform, false);
        spinner = spin.GetComponent<RectTransform>();
        spinner.sizeDelta = new Vector2(60f, 60f);
        spinner.anchoredPosition = new Vector2(0f, -60f);
        spin.GetComponent<Image>().color = new Color(1f, 0.85f, 0.4f);

        retryButton = CreateButton(panel.transform, "Повторить", new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), new Vector2(260f, 70f), Load);
        // Слева сверху: внизу по центру кнопку закрывает рекламный баннер
        CreateButton(panel.transform, "Назад", new Vector2(0f, 1f), new Vector2(130f, -50f), new Vector2(220f, 70f), Close);
        panel.SetActive(false);
    }

    void Update()
    {
        // Спиннер крутится и в паузе (unscaledDeltaTime)
        if (spinner != null && spinner.gameObject.activeSelf) spinner.Rotate(0f, 0f, -270f * Time.unscaledDeltaTime);
    }

    void Open()
    {
        panel.SetActive(true);
        panel.transform.SetAsLastSibling();
        Load();
    }

    void Close()
    {
        StopAllCoroutines();
        panel.SetActive(false);
    }

    // Состояние 1: загрузка
    void Load()
    {
        listText.text = "";
        statusText.text = "Загрузка...";
        spinner.gameObject.SetActive(true);
        retryButton.SetActive(false);
        StartCoroutine(ScoreApi.LoadTop(ShowList, ShowError));
    }

    // Состояние 2: список
    void ShowList(List<ScoreEntry> scores)
    {
        spinner.gameObject.SetActive(false);
        statusText.text = scores.Count == 0 ? "Пока нет рекордов" : "";
        string lines = "";
        for (int i = 0; i < scores.Count; i++)
            lines += (i + 1) + ". " + scores[i].name + " — " + scores[i].score + "  (ур. " + scores[i].level + ")\n";
        listText.text = lines;
    }

    // Состояние 3: ошибка
    void ShowError(string error)
    {
        Debug.LogWarning("Records not loaded: " + error);
        spinner.gameObject.SetActive(false);
        statusText.text = "Нет соединения с интернетом";
        retryButton.SetActive(true);
    }

    // ---------- построение UI ----------

    void CreateNameInput(Transform parent, Vector2 anchor, Vector2 position)
    {
        GameObject go = new GameObject("NameInput", typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(220f, 60f);
        go.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.9f);

        GameObject area = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        area.transform.SetParent(go.transform, false);
        RectTransform areaRect = area.GetComponent<RectTransform>();
        Stretch(areaRect);
        areaRect.offsetMin = new Vector2(10f, 5f);
        areaRect.offsetMax = new Vector2(-10f, -5f);

        TMP_Text text = CreateText(area.transform, "", 28, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Stretch(text.rectTransform);
        text.color = Color.black;

        TMP_InputField input = go.GetComponent<TMP_InputField>();
        input.textViewport = areaRect;
        input.textComponent = text;
        input.characterLimit = 16;
        input.text = SaveSystem.Current.playerName;
        // Имя сохраняется в save.json, когда игрок закончил ввод
        input.onEndEdit.AddListener(value =>
        {
            SaveSystem.Current.playerName = value.Trim();
            SaveSystem.Save();
        });
    }

    GameObject CreateButton(Transform parent, string label, Vector2 anchor, Vector2 position, Vector2 size, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        go.GetComponent<Image>().color = new Color(0.15f, 0.25f, 0.5f);
        go.GetComponent<Button>().onClick.AddListener(onClick);

        TMP_Text text = CreateText(go.transform, label, 32, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Stretch(text.rectTransform);
        return go;
    }

    TMP_Text CreateText(Transform parent, string value, float fontSize, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        if (font != null) text.font = font;
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        return text;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}

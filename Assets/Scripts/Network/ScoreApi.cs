using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

// Онлайн-рекорды через REST API Firebase Realtime Database (UnityWebRequest, без SDK).
// POST {base}/shyraq_scores.json — добавить запись; GET с orderBy/limitToLast — топ-20.
// Любая сетевая ошибка не роняет игру: вызывается onError, и экран показывает «Нет соединения».
public static class ScoreApi
{
    const string BaseUrl = "https://narxoz-store-default-rtdb.europe-west1.firebasedatabase.app";
    const int TimeoutSeconds = 10;
    const int TopCount = 20;

    // Отправить результат уровня. Ответ не ждём: без сети запись просто не уйдёт
    public static IEnumerator PostScore(string playerName, int score, int level)
    {
        ScoreEntry entry = new ScoreEntry();
        entry.name = string.IsNullOrEmpty(playerName) ? "Player" : playerName;
        entry.score = score;
        entry.level = level;
        entry.createdAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        string json = JsonUtility.ToJson(entry);
        using (UnityWebRequest request = new UnityWebRequest(BaseUrl + "/shyraq_scores.json", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = TimeoutSeconds;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning("Score not sent: " + request.error);
        }
    }

    // Загрузить топ-20. Успех — onSuccess(список по убыванию очков), иначе onError(текст ошибки)
    public static IEnumerator LoadTop(Action<List<ScoreEntry>> onSuccess, Action<string> onError)
    {
        // orderBy="score": кавычки обязательны, в URL их экранируем как %22
        string url = BaseUrl + "/shyraq_scores.json?orderBy=" + UnityWebRequest.EscapeURL("\"score\"")
            + "&limitToLast=" + TopCount;

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = TimeoutSeconds;
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                onError(request.error);
                yield break;
            }

            List<ScoreEntry> list;
            try
            {
                list = Parse(request.downloadHandler.text);
            }
            catch (Exception e)
            {
                onError("Bad JSON: " + e.Message);
                yield break;
            }
            onSuccess(list);
        }
    }

    // Ответ — словарь {"-Nabc": {name, score, level, createdAt}, ...} или null, если записей нет.
    // JsonUtility словари не читает, поэтому Newtonsoft (JObject).
    public static List<ScoreEntry> Parse(string json)
    {
        List<ScoreEntry> list = new List<ScoreEntry>();
        if (string.IsNullOrEmpty(json) || json.Trim() == "null") return list;

        JObject root = JObject.Parse(json);
        foreach (KeyValuePair<string, JToken> pair in root)
        {
            JObject item = pair.Value as JObject;
            if (item == null) continue;                 // мусорная запись — пропускаем

            ScoreEntry entry = new ScoreEntry();
            entry.name = (string)item["name"] ?? "?";
            entry.score = ReadInt(item["score"]);
            entry.level = ReadInt(item["level"]);
            entry.createdAt = (long)ReadDouble(item["createdAt"]);
            list.Add(entry);
        }

        list.Sort((a, b) => b.score.CompareTo(a.score));    // по убыванию очков
        return list;
    }

    // score может прийти числом, дробным числом или строкой — читаем безопасно, иначе 0
    static int ReadInt(JToken token)
    {
        return (int)ReadDouble(token);
    }

    static double ReadDouble(JToken token)
    {
        if (token == null) return 0;
        if (token.Type == JTokenType.Integer || token.Type == JTokenType.Float) return token.Value<double>();
        double value;
        if (double.TryParse(token.ToString(), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out value)) return value;
        return 0;
    }
}

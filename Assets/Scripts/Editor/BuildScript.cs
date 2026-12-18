using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Сборка APK из командной строки:
// Unity.exe -batchmode -quit -projectPath . -executeMethod BuildScript.BuildAndroid
// Сцены берутся из File > Build Profiles (включённые), APK кладётся в Builds/Shyraq.apk.
public static class BuildScript
{
    public static void BuildAndroid()
    {
        // Без модуля Android Build Support Unity «соберёт» не ту платформу — сразу останавливаемся
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogError("Android Build Support is not installed for this Unity version");
            EditorApplication.Exit(1);
            return;
        }

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = scenes;
        options.locationPathName = "Builds/Shyraq.apk";
        options.target = BuildTarget.Android;
        // Флаг -development в командной строке — отладочная сборка
        bool development = System.Environment.GetCommandLineArgs().Contains("-development");
        options.options = development ? BuildOptions.Development : BuildOptions.None;

        EditorUserBuildSettings.buildAppBundle = false;     // нужен .apk, а не .aab

        // Пароль keystore в проекте не хранится. Есть переменная SHYRAQ_KEYSTORE_PASS — подписываем релизным ключом,
        // нет — тестовый APK подписывается debug-ключом (настройка возвращается после сборки)
        string pass = System.Environment.GetEnvironmentVariable("SHYRAQ_KEYSTORE_PASS");
        bool customKeystore = PlayerSettings.Android.useCustomKeystore;
        if (string.IsNullOrEmpty(pass)) PlayerSettings.Android.useCustomKeystore = false;
        else
        {
            PlayerSettings.Android.keystorePass = pass;
            PlayerSettings.Android.keyaliasPass = pass;
        }

        BuildReport report = BuildPipeline.BuildPlayer(options);
        PlayerSettings.Android.useCustomKeystore = customKeystore;
        Debug.Log("Build result: " + report.summary.result + ", size " + report.summary.totalSize + " bytes");

        // В batchmode код выхода говорит скрипту, удалась ли сборка
        if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}

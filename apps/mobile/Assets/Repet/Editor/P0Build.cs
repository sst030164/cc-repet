using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Repet.P0.EditorTools
{
    /// <summary>
    /// P0 試作の Android ビルド。
    /// 実行: unity-run -batchmode -nographics -quit -projectPath ... -logFile ...
    ///       -executeMethod Repet.P0.EditorTools.P0Build.BuildAndroid -repetOutput /abs/path/repet-p0.apk
    /// 成功で終了コード 0、失敗で 1。
    /// </summary>
    public static class P0Build
    {
        private const string Log = "[P0Build]";

        public static void BuildAndroid()
        {
            int exitCode = 1;
            try
            {
                string output = Argument("-repetOutput") ?? Environment.GetEnvironmentVariable("REPET_OUTPUT");
                if (string.IsNullOrEmpty(output) || !Path.IsPathRooted(output))
                {
                    throw new ArgumentException("-repetOutput に APK の絶対パスを指定してください");
                }

                Directory.CreateDirectory(Path.GetDirectoryName(output));
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                {
                    throw new InvalidOperationException("Android へのビルドターゲット切替に失敗（Android Build Support 未導入の可能性）");
                }

                P0ProjectSetup.Run();
                EditorUserBuildSettings.buildAppBundle = false;

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { P0ProjectSetup.ScenePath },
                    locationPathName = output,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None,
                };
                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;
                Debug.Log($"{Log} result={summary.result} errors={summary.totalErrors} warnings={summary.totalWarnings} " +
                          $"time={summary.totalTime.TotalSeconds:0.0}s size={summary.totalSize} output={output}");
                exitCode = summary.result == BuildResult.Succeeded ? 0 : 1;
            }
            catch (Exception exception)
            {
                Debug.LogError($"{Log} ERROR: {exception.GetType().Name}: {exception.Message}");
            }

            EditorApplication.Exit(exitCode);
        }

        private static string Argument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }
}

using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Repet.P0.EditorTools
{
    /// <summary>
    /// P0 試作のビルド。GUI 操作を前提とせず、-executeMethod から呼ぶ。成功で終了コード 0、失敗で 1。
    ///
    /// WebGL（Pages 公開用の 3D ビューワー。ADR-0009。Muse で実行）:
    ///   unity-run -batchmode -nographics -quit -projectPath ... -logFile ... -buildTarget WebGL
    ///     -executeMethod Repet.P0.EditorTools.P0Build.BuildWebGL -repetOutput /abs/dir
    ///
    /// Android（ネイティブ AR。実行環境は D53 で決める）:
    ///   ... -buildTarget Android -executeMethod Repet.P0.EditorTools.P0Build.BuildAndroid -repetOutput /abs/path.apk
    /// </summary>
    public static class P0Build
    {
        private const string Log = "[P0Build]";

        public static void BuildWebGL()
        {
            Run(BuildTarget.WebGL, BuildTargetGroup.WebGL, output =>
            {
                if (Directory.Exists(output) && Directory.GetFileSystemEntries(output).Length > 0)
                {
                    throw new InvalidOperationException($"出力先が空ではありません: {output}");
                }

                Directory.CreateDirectory(output);
                // cc-muse で表示確認済みの設定（threadsSupport 無効、圧縮なし、Wasm）。
                // 圧縮なしにすることで、GitHub Pages が Content-Encoding を付けない問題を避ける。
                PlayerSettings.WebGL.threadsSupport = false;
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
                PlayerSettings.WebGL.decompressionFallback = false;
                PlayerSettings.WebGL.dataCaching = true;
                // 画面いっぱいに広がるテンプレート（Assets/WebGLTemplates/Repet）。標準テンプレートは 960x600 固定で縦長画面からはみ出す
                PlayerSettings.WebGL.template = "PROJECT:Repet";
                Debug.Log($"{Log} WebGL settings: threads=false compression=Disabled linker=Wasm template={PlayerSettings.WebGL.template}");
            });
        }

        public static void BuildAndroid()
        {
            Run(BuildTarget.Android, BuildTargetGroup.Android, output =>
            {
                Directory.CreateDirectory(Path.GetDirectoryName(output));
                EditorUserBuildSettings.buildAppBundle = false;
            });
        }

        private static void Run(BuildTarget target, BuildTargetGroup group, Action<string> prepare)
        {
            int exitCode = 1;
            try
            {
                string output = Argument("-repetOutput") ?? Environment.GetEnvironmentVariable("REPET_OUTPUT");
                if (string.IsNullOrEmpty(output) || !Path.IsPathRooted(output))
                {
                    throw new ArgumentException("-repetOutput に出力先の絶対パスを指定してください");
                }

                if (!BuildPipeline.IsBuildTargetSupported(group, target))
                {
                    throw new InvalidOperationException($"{target} Build Support が導入されていません");
                }

                if (EditorUserBuildSettings.activeBuildTarget != target
                    && !EditorUserBuildSettings.SwitchActiveBuildTarget(group, target))
                {
                    throw new InvalidOperationException($"{target} へのビルドターゲット切替に失敗しました");
                }

                P0ProjectSetup.Run();
                prepare(output);

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { P0ProjectSetup.ScenePath },
                    locationPathName = output,
                    target = target,
                    targetGroup = group,
                    options = BuildOptions.None,
                };
                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;
                Debug.Log($"{Log} target={target} result={summary.result} errors={summary.totalErrors} " +
                          $"warnings={summary.totalWarnings} time={summary.totalTime.TotalSeconds:0.0}s " +
                          $"size={summary.totalSize} output={output}");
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

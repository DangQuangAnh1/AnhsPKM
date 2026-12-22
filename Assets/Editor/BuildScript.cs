#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace Vqsv.EditorTools
{
    // Gọi bằng: bash tools/unity.sh build-apk. Khóa ký đọc từ biến môi trường, không lưu trong repo.
    public static class BuildScript
    {
        public static void BuildApk()
        {
            string ks = Environment.GetEnvironmentVariable("VQSV_KEYSTORE");
            if (!string.IsNullOrEmpty(ks))
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = ks;
                PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("VQSV_KEYSTORE_PASS");
                PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("VQSV_KEY_ALIAS");
                PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("VQSV_KEY_PASS");
            }
            EditorUserBuildSettings.buildAppBundle = false;
            string[] scenes = Array.ConvertAll(Array.FindAll(EditorBuildSettings.scenes, s => s.enabled), s => s.path);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "build/vqsv.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
#endif

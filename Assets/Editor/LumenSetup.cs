using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class LumenSetup {
 [MenuItem("DreamJumb/Open Home Scene")]
 public static void OpenHome() {
  if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
   EditorSceneManager.OpenScene(LumenGame.PageScenePath(0));
 }

 [MenuItem("DreamJumb/Register Game Scenes")]
 public static void RegisterScenes() {
  var scenes = new List<EditorBuildSettingsScene>();
  for (int i = 0; i < LumenGame.PageSceneCount; i++)
   scenes.Add(new EditorBuildSettingsScene(LumenGame.PageScenePath(i), true));
  for (int i = 1; i <= MapCatalog.All.Length; i++)
   scenes.Add(new EditorBuildSettingsScene(LumenGame.StageScenePath(i), true));
  EditorBuildSettings.scenes = scenes.ToArray();
 }

 [MenuItem("DreamJumb/Build Android APK")]
 public static void BuildAndroidApk() {
  RegisterScenes();
  string directory = Path.Combine("Builds", "Android", PlayerSettings.bundleVersion);
  Directory.CreateDirectory(directory);
  string output = Path.Combine(directory, "DreamJumb.apk");
  var scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, scene => scene.path);
  bool oldBundleSetting = EditorUserBuildSettings.buildAppBundle;
  bool oldExportSetting = EditorUserBuildSettings.exportAsGoogleAndroidProject;
  try {
   EditorUserBuildSettings.buildAppBundle = false;
   EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
   var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
    scenes = scenes,
    locationPathName = output,
    target = BuildTarget.Android,
    options = BuildOptions.None
   });
   if (report.summary.result != BuildResult.Succeeded)
    throw new System.InvalidOperationException($"Build Android thất bại ({report.summary.result}). Xem Unity Console.");
   Debug.Log("Đã xuất APK " + Path.GetFullPath(output));
  } finally {
   EditorUserBuildSettings.buildAppBundle = oldBundleSetting;
   EditorUserBuildSettings.exportAsGoogleAndroidProject = oldExportSetting;
  }
 }
}

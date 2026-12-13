using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace NeonCity.Editor {
public static class AndroidBuild {
 public static void PerformBuild(){
  const string scenePath="Assets/Scenes/NeonCity_Playable.unity";
  if(!File.Exists(scenePath)) NeonCitySetup.Generate();
  PlayerSettings.companyName="ZennnBu";
  PlayerSettings.productName="NEON CITY";
  PlayerSettings.applicationIdentifier="com.zennnbu.neoncity";
  PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
  PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
  var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
  Directory.CreateDirectory("Build/Android");
  var options=new BuildPlayerOptions{scenes=scenes,locationPathName="Build/Android/NeonCity.apk",target=BuildTarget.Android,options=BuildOptions.None};
  BuildReport report=BuildPipeline.BuildPlayer(options);
  if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("NEON CITY Android build failed: "+report.summary.result);
  Debug.Log("NEON CITY APK created: Build/Android/NeonCity.apk");
 }
}
}
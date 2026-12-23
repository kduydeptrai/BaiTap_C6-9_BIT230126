using UnityEngine;
using UnityEngine.Profiling;

public partial class LumenGame {
 const string PerformanceDisplayKey = "Lumen.PerformanceDisplay";
 bool showPerformanceDisplay;
 int lastPerformanceFrame = -1;
 int sampleFrames, measuredFrames;
 double sampleSeconds, measuredSeconds;
 double lowestSampleFps = double.PositiveInfinity;
 long peakUnityBytes;
 string performanceText = "Đang đo FPS và bộ nhớ…";

 void SetPerformanceDisplay(bool enabled) {
  showPerformanceDisplay = enabled;
  PlayerPrefs.SetInt(PerformanceDisplayKey, enabled ? 1 : 0);
  QueuePreferencesFlush();
  lastPerformanceFrame = -1;
  sampleFrames = measuredFrames = 0;
  sampleSeconds = measuredSeconds = 0;
  lowestSampleFps = double.PositiveInfinity;
  peakUnityBytes = 0;
  performanceText = "Đang đo FPS và bộ nhớ…";
 }

 void SamplePerformance() {
  if (lastPerformanceFrame != Time.frameCount - 1) {
   sampleFrames = 0;
   sampleSeconds = 0;
   lastPerformanceFrame = Time.frameCount;
   return;
  }

  lastPerformanceFrame = Time.frameCount;
  sampleFrames++;
  sampleSeconds += Time.unscaledDeltaTime;
  if (sampleSeconds < 1) return;

  measuredFrames += sampleFrames;
  measuredSeconds += sampleSeconds;
  double currentFps = sampleFrames / sampleSeconds;
  lowestSampleFps = System.Math.Min(lowestSampleFps, currentFps);
  long unityBytes = Profiler.GetTotalAllocatedMemoryLong();
  peakUnityBytes = System.Math.Max(peakUnityBytes, unityBytes);
  const double bytesPerMiB = 1024d * 1024d;
  performanceText = $"FPS {currentFps:F1}  •  TB {measuredFrames / measuredSeconds:F1}  •  Thấp {lowestSampleFps:F1}\n"
                  + $"Unity {unityBytes / bytesPerMiB:F1} MiB  •  Đỉnh {peakUnityBytes / bytesPerMiB:F1} MiB  •  {measuredSeconds:F0}s";
  sampleFrames = 0;
  sampleSeconds = 0;
 }

 void DrawPerformanceDisplay() {
  if (!showPerformanceDisplay) return;
  var box = new Rect(838, 64, 416, 52);
  Fill(box, panel);
  GUI.Label(new Rect(850, 66, 394, 48), performanceText, small);
 }
}

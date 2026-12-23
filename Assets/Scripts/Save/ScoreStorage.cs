using System;
using System.Collections.Generic;
using UnityEngine;

public partial class LumenGame {
 const string BestScoreKey = "LumenBest";
 const string LeaderboardKey = "Lumen.Leaderboard.V1";
 const int LeaderboardLimit = 5;
 readonly RankedResults leaderboard = new RankedResults();

 [Serializable]
 sealed class RankedResult {
  public int score;
  public int stage;
  public int hero;
 }

 [Serializable]
 sealed class RankedResults {
  public List<RankedResult> entries = new List<RankedResult>(LeaderboardLimit);
 }

 void LoadBest() {
  best = Mathf.Max(0, PlayerPrefs.GetInt(BestScoreKey, 0));
  string json = PlayerPrefs.GetString(LeaderboardKey, "");
  if (json.Length == 0) return;
  try {
   var saved = JsonUtility.FromJson<RankedResults>(json);
   if (saved?.entries == null) return;
   foreach (var entry in saved.entries) InsertLeaderboardResult(entry);
  } catch (ArgumentException) {
   Debug.LogWarning("DreamJumb: không đọc được bảng xếp hạng đã lưu.");
  }
 }

 void RecordBest() {
  if (score <= best) return;
  best = score;
  PlayerPrefs.SetInt(BestScoreKey, best);
  QueuePreferencesFlush();
 }

 void RecordLeaderboardResult() {
  var entry = new RankedResult { score = score, stage = stage, hero = heroIndex };
  if (!InsertLeaderboardResult(entry)) return;
  PlayerPrefs.SetString(LeaderboardKey, JsonUtility.ToJson(leaderboard));
  QueuePreferencesFlush();
 }

 bool InsertLeaderboardResult(RankedResult entry) {
  if (entry == null || entry.score < 0 || entry.stage < 1 || entry.stage > MapCatalog.All.Length
      || entry.hero < 0 || entry.hero >= HeroCatalog.All.Length) return false;

  var entries = leaderboard.entries;
  int place = entries.FindIndex(other => other.score < entry.score);
  if (place < 0) place = entries.Count;
  if (place >= LeaderboardLimit) return false;
  entries.Insert(place, entry);
  if (entries.Count > LeaderboardLimit) entries.RemoveAt(LeaderboardLimit);
  return true;
 }
}

using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

public partial class LumenGame
{
    // A10: Lop du lieu dung de luu JSON
    [Serializable]
    private class JsonSaveData
    {
        public int version = 1;
        public int layoutVersion;

        public int level;
        public int heroIndex;
        public int hp;
        public int score;

        public bool checkpointReached;

        public int bossHp = -1;

        public List<int> collectedGems =
            new List<int>();

        public List<int> defeatedEnemies =
            new List<int>();
    }

    // Trang thai can cap nhat file JSON
    private bool jsonProgressDirty;
    private bool jsonWriteFailed;

    // Duong dan file luu game
    private string JsonSavePath =>
        Path.Combine(
            Application.persistentDataPath,
            "DreamJumbSave.json"
        );

    // Kiem tra file JSON co ton tai khong
    private bool HasJsonSave =>
        !jsonProgressDirty
        && !jsonWriteFailed
        && File.Exists(JsonSavePath);

    // Chuyen danh sach ID dang chuoi thanh List
    List<int> ParseSavedIds(string value)
    {
        List<int> result = new List<int>();

        foreach (string id in value.Split(','))
        {
            if (int.TryParse(id, out int number)
                && number >= 0)
            {
                result.Add(number);
            }
        }

        return result;
    }

    // A10: Luu du lieu thanh file JSON
    void WriteJsonProgress()
    {
        try
        {
            // Khong con luot choi de tiep tuc
            if (PlayerPrefs.GetInt(
                    SavePrefix + "Exists", 0) != 1)
            {
                if (File.Exists(JsonSavePath))
                    File.Delete(JsonSavePath);

                jsonWriteFailed = false;
                return;
            }

            // Tao doi tuong chua du lieu luu
            JsonSaveData data = new JsonSaveData();

            data.version = 1;

            data.layoutVersion =
                PlayerPrefs.GetInt(
                    SavePrefix + "LayoutVersion", 2
                );

            data.level = PlayerPrefs.GetInt(
                SavePrefix + "Map", 1
            );

            data.heroIndex = PlayerPrefs.GetInt(
                SavePrefix + "Hero", 0
            );

            data.hp = PlayerPrefs.GetInt(
                SavePrefix + "HP", 1
            );

            data.score = PlayerPrefs.GetInt(
                SavePrefix + "Score", 0
            );

            data.checkpointReached =
                PlayerPrefs.GetInt(
                    SavePrefix + "Checkpoint", 0
                ) == 1;

            data.bossHp = PlayerPrefs.GetInt(
                SavePrefix + "BossHp", -1
            );

            data.collectedGems = ParseSavedIds(
                PlayerPrefs.GetString(
                    SavePrefix + "Gems", ""
                )
            );

            data.defeatedEnemies = ParseSavedIds(
                PlayerPrefs.GetString(
                    SavePrefix + "Enemies", ""
                )
            );

            // Chuyen doi tuong thanh chuoi JSON
            string json = JsonUtility.ToJson(
                data,
                true
            );

            // Tao thu muc neu chua ton tai
            Directory.CreateDirectory(
                Application.persistentDataPath
            );

            // Ghi JSON xuong file
            File.WriteAllText(
                JsonSavePath,
                json
            );

            jsonWriteFailed = false;

            Debug.Log(
                "A10 - Da luu JSON: " + JsonSavePath
            );
        }
        catch (Exception error)
        {
            jsonWriteFailed = true;

            Debug.LogError(
                "Loi luu JSON: " + error.Message
            );
        }
        finally
        {
            jsonProgressDirty = false;
        }
    }

    // A10: Doc va khoi phuc du lieu tu JSON
    bool LoadJsonProgress()
    {
        if (jsonWriteFailed)
            return false;

        // Kiem tra file ton tai
        if (!File.Exists(JsonSavePath))
        {
            Debug.Log(
                "Chua co file JSON. Su dung PlayerPrefs."
            );

            return false;
        }

        try
        {
            // Doc noi dung file
            string json =
                File.ReadAllText(JsonSavePath);

            // Chuyen JSON thanh doi tuong
            JsonSaveData data =
                JsonUtility.FromJson<JsonSaveData>(
                    json
                );

            // Kiem tra du lieu hop le
            if (data == null
                || data.version != 1
                || data.level < 1
                || data.level > MapCatalog.All.Length)
            {
                Debug.LogWarning(
                    "Du lieu JSON khong hop le."
                );

                return false;
            }

            // Khoi phuc du lieu cho he thong
            // ContinueGame co san cua BTL
            PlayerPrefs.SetInt(
                SavePrefix + "Exists", 1
            );

            PlayerPrefs.SetInt(
                SavePrefix + "LayoutVersion",
                data.layoutVersion
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Map",
                data.level
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Hero",
                data.heroIndex
            );

            PlayerPrefs.SetInt(
                SavePrefix + "HP",
                data.hp
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Score",
                data.score
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Checkpoint",
                data.checkpointReached ? 1 : 0
            );

            if (data.bossHp >= 0)
            {
                PlayerPrefs.SetInt(
                    SavePrefix + "BossHp",
                    data.bossHp
                );
            }
            else
            {
                PlayerPrefs.DeleteKey(
                    SavePrefix + "BossHp"
                );
            }

            PlayerPrefs.SetString(
                SavePrefix + "Gems",
                string.Join(
                    ",",
                    data.collectedGems
                        ?? new List<int>()
                )
            );

            PlayerPrefs.SetString(
                SavePrefix + "Enemies",
                string.Join(
                    ",",
                    data.defeatedEnemies
                        ?? new List<int>()
                )
            );

            QueuePreferencesFlush();

            Debug.Log(
                "A10 - Da doc JSON: Man "
                + data.level
                + ", Diem "
                + data.score
            );

            return true;
        }
        catch (Exception error)
        {
            Debug.LogWarning(
                "Loi doc JSON: " + error.Message
            );

            return false;
        }
    }
}
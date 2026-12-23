using UnityEngine;
using System.Collections.Generic;

public partial class LumenGame
{
    const string SavePrefix = "Lumen.Session.";

    // A9 + A10: Kiem tra du lieu luu
    bool HasSave =>
        PlayerPrefs.GetInt(
            SavePrefix + "Exists", 0
        ) == 1
        || HasJsonSave;

    int completedMask;

    // ==================================
    // LUU TIEN TRINH GAME
    // ==================================

    void SaveProgress()
    {
        if (restoringSavedRun
            || !started
            || lost
            || won)
        {
            return;
        }

        // A10: Danh dau can cap nhat JSON
        jsonProgressDirty = true;

        // A9: Luu du lieu bang PlayerPrefs
        PlayerPrefs.SetInt(
            SavePrefix + "LayoutVersion", 2
        );

        PlayerPrefs.SetInt(
            SavePrefix + "Exists", 1
        );

        PlayerPrefs.SetInt(
            SavePrefix + "Hero", heroIndex
        );

        PlayerPrefs.SetInt(
            SavePrefix + "Map", stage
        );

        PlayerPrefs.SetInt(
            SavePrefix + "HP",
            Mathf.Max(1, hp)
        );

        PlayerPrefs.SetInt(
            SavePrefix + "Score", score
        );

        PlayerPrefs.SetInt(
            SavePrefix + "Checkpoint",
            checkpointSet ? 1 : 0
        );

        PlayerPrefs.SetInt(
            SavePrefix + "BossHp", bossHp
        );

        // Luu danh sach tinh the da thu thap
        var collected = new List<string>();

        for (int i = 0; i < items.Count; i++)
        {
            if (!items[i].go.activeSelf)
            {
                collected.Add(i.ToString());
            }
        }

        PlayerPrefs.SetString(
            SavePrefix + "Gems",
            string.Join(",", collected)
        );

        // Luu danh sach quai vat da bi tieu diet
        var defeated = new List<string>();

        for (int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].body.gameObject.activeSelf)
            {
                defeated.Add(i.ToString());
            }
        }

        PlayerPrefs.SetString(
            SavePrefix + "Enemies",
            string.Join(",", defeated)
        );

        QueuePreferencesFlush();
    }

    // ==================================
    // QUAN LY THOI DIEM GHI DU LIEU
    // ==================================

    bool restoringSavedRun;

    float preferencesDeadline = -1f;

    void QueuePreferencesFlush()
    {
        if (preferencesDeadline < 0)
        {
            preferencesDeadline =
                Time.realtimeSinceStartup + 0.75f;
        }
    }

    void FlushPreferences()
    {
        if (preferencesDeadline < 0
            && !jsonProgressDirty)
        {
            return;
        }

        // A9: Ghi du lieu PlayerPrefs
        if (preferencesDeadline >= 0)
        {
            PlayerPrefs.Save();
        }

        // A10: Ghi du lieu JSON
        if (jsonProgressDirty)
        {
            WriteJsonProgress();
        }

        preferencesDeadline = -1f;
    }

    void TickPreferences()
    {
        if (preferencesDeadline >= 0
            && Time.realtimeSinceStartup
                >= preferencesDeadline
            && !IsTransitioning
            && !loadingPresentation)
        {
            FlushPreferences();
        }
    }

    // ==================================
    // TIEP TUC GAME
    // ==================================

    void ContinueGame()
    {
        // Luu cac thay doi dang cho xu ly
        FlushPreferences();

        if (!HasSave)
            return;

        // A10: Uu tien doc du lieu tu JSON
        bool loadedFromJson =
            LoadJsonProgress();

        // Du phong bang PlayerPrefs
        if (!loadedFromJson
            && PlayerPrefs.GetInt(
                SavePrefix + "Exists", 0
            ) != 1)
        {
            Debug.LogWarning(
                "Khong co du lieu luu hop le."
            );

            return;
        }

        // Bat dau qua trinh khoi phuc game
        BeginSceneTransition(() =>
        {
            restoringSavedRun = true;

            StartCoroutine(
                RunPresentationSteps(
                    ContinueGameSteps(),
                    true
                )
            );
        });
    }

    // ==================================
    // KHOI PHUC TIEN TRINH
    // ==================================

    IEnumerator<object> ContinueGameSteps()
    {
        if (!HasSave)
            yield break;

        // Khoi phuc nhan vat
        heroIndex = Mathf.Clamp(
            PlayerPrefs.GetInt(
                SavePrefix + "Hero", 0
            ),
            0,
            HeroCatalog.All.Length - 1
        );

        // Khoi phuc man choi
        int savedStage = PlayerPrefs.GetInt(
            SavePrefix + "Map", 1
        );

        int map = Mathf.Clamp(
            savedStage,
            1,
            MapCatalog.All.Length
        );

        bool restore =
            savedStage == map
            && CanPlay(map)
            && PlayerPrefs.GetInt(
                SavePrefix + "LayoutVersion", 0
            ) == 2;

        // Kiem tra man choi da duoc mo khoa
        if (!CanPlay(map))
        {
            int next = FirstUnfinished();

            map = next > 0 ? next : 1;
        }

        started = true;
        paused = false;

        // Tao lai man choi
        using (var build =
            BuildLevelSteps(map, true))
        {
            while (build.MoveNext())
            {
                yield return build.Current;
            }
        }

        if (!restore)
            yield break;

        // Khoi phuc mau nhan vat
        hp = Mathf.Clamp(
            PlayerPrefs.GetInt(
                SavePrefix + "HP",
                SelectedHero.Health
            ),
            1,
            SelectedHero.Health
        );

        // Khoi phuc diem
        score = PlayerPrefs.GetInt(
            SavePrefix + "Score", 0
        );

        // Khoi phuc mau Boss
        RestoreStageBoss(
            PlayerPrefs.GetInt(
                SavePrefix + "BossHp",
                bossMaxHp
            )
        );

        // Khoi phuc Checkpoint
        if (PlayerPrefs.GetInt(
            SavePrefix + "Checkpoint", 0
        ) == 1)
        {
            checkpointSet = true;

            spawn = new Vector2(
                CurrentMap.Checkpoint + 0.25f,
                1.7f
            );

            body.position = spawn;

            hero.transform.position = spawn;

            SnapCamera();

            checkpoint.sprite =
                LumenSpriteLibrary.Get(
                    "World/Checkpoint_Active",
                    () => LumenArt.Sign(true)
                );
        }

        // Khoi phuc cac tinh the da thu thap
        foreach (
            var v in PlayerPrefs.GetString(
                SavePrefix + "Gems", ""
            ).Split(',')
        )
        {
            if (int.TryParse(v, out int i)
                && i >= 0
                && i < items.Count)
            {
                items[i].go.SetActive(false);
            }
        }

        // Khoi phuc quai vat da bi tieu diet
        foreach (
            var v in PlayerPrefs.GetString(
                SavePrefix + "Enemies", ""
            ).Split(',')
        )
        {
            if (int.TryParse(v, out int i)
                && i >= 0
                && i < enemies.Count)
            {
                enemies[i].body.gameObject
                    .SetActive(false);
            }
        }
    }

    // ==================================
    // BAT DAU MAN CHOI MOI
    // ==================================

    void StartMap(int number)
    {
        if (!CanPlay(number))
            return;

        BeginSceneTransition(() =>
        {
            restoringSavedRun = true;

            StartCoroutine(
                RunPresentationSteps(
                    StartMapSteps(number),
                    true
                )
            );
        });
    }

    IEnumerator<object> StartMapSteps(int number)
    {
        started = true;
        paused = false;

        menuPage = MenuPage.Home;

        using (var build =
            BuildLevelSteps(number, true))
        {
            while (build.MoveNext())
            {
                yield return build.Current;
            }
        }

        restoringSavedRun = false;

        SaveProgress();
    }

    // ==================================
    // HOAN THANH MAN CHOI
    // ==================================

    void FinishMap()
    {
        if (won)
            return;

        won = true;

        body.simulated = false;

        menuPage = MenuPage.Result;

        RecordStageResult();

        // Luu trang thai hoan thanh man
        completedMask |= 1 << (stage - 1);

        PlayerPrefs.SetInt(
            "Lumen.Completed",
            completedMask
        );

        RecordBest();

        RecordLeaderboardResult();

        PlayEffect("win");

        // Tim man choi tiep theo
        int next = FirstUnfinished();

        if (next > 0)
        {
            PlayerPrefs.DeleteKey(
                SavePrefix + "BossHp"
            );

            PlayerPrefs.SetInt(
                SavePrefix + "LayoutVersion", 2
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Exists", 1
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Hero", heroIndex
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Map", next
            );

            PlayerPrefs.SetInt(
                SavePrefix + "HP",
                SelectedHero.Health
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Score", 0
            );

            PlayerPrefs.SetInt(
                SavePrefix + "Checkpoint", 0
            );

            PlayerPrefs.SetString(
                SavePrefix + "Gems", ""
            );

            PlayerPrefs.SetString(
                SavePrefix + "Enemies", ""
            );
        }
        else
        {
            // Khong con man choi de tiep tuc
            PlayerPrefs.SetInt(
                SavePrefix + "Exists", 0
            );
        }

        // A10: Cap nhat file JSON
        // sau khi hoan thanh man choi
        jsonProgressDirty = true;

        QueuePreferencesFlush();
    }

    // ==================================
    // QUAY VE MENU CHINH
    // ==================================

    void ReturnHome()
    {
        SaveProgress();

        started = false;
        paused = false;

        won = false;
        lost = false;

        menuPage = MenuPage.Home;

        if (body)
        {
            body.simulated = false;
        }
    }

    // ==================================
    // LUU KHI TAM DUNG UNG DUNG
    // ==================================

    void OnApplicationPause(bool state)
    {
        if (state)
        {
            SaveProgress();

            StoreSettings();

            FlushPreferences();
        }
    }

    // ==================================
    // LUU KHI THOAT GAME
    // ==================================

    void OnApplicationQuit()
    {
        SaveProgress();

        StoreSettings();

        FlushPreferences();
    }
}
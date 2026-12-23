using UnityEngine;

public partial class LumenGame
{
    enum MenuPage
    {
        Home, Maps, Stages, Characters,
        Settings, Controls, Pause, Result
    }

    MenuPage menuPage = MenuPage.Home;
    MenuPage settingsReturn = MenuPage.Home;

    int selectedMap = 1;
    int selectedRegion = 0;

    GUIStyle small, heading, center, description, navButton;
    GUIStyle stageLabel, stageStars, resultStarsStyle;
    GUIStyle settingsToggle, transitionLabel;

    readonly Texture2D[] mapPreviews =
        new Texture2D[MapCatalog.All.Length];

    readonly bool[] mapPreviewLoaded =
        new bool[MapCatalog.All.Length];

    readonly Color panel =
        new Color(.045f, .105f, .16f, .96f);

    readonly Color muted =
        new Color(.57f, .7f, .76f);

    Color accent =
        new Color(.44f, .96f, .81f);

    Font uiRegular, uiBold;

    void Fill(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, white);
        GUI.color = Color.white;
    }

    void InitStyles()
    {
        if (title != null) return;

        uiRegular = Resources.Load<Font>(
            "Lumen/Fonts/NotoSans-Regular"
        );

        uiBold = Resources.Load<Font>(
            "Lumen/Fonts/NotoSans-Bold"
        );

        if (!uiRegular) uiRegular = GUI.skin.font;
        if (!uiBold) uiBold = uiRegular;

        title = new GUIStyle(GUI.skin.label)
        {
            font = uiBold,
            fontSize = 56,
            alignment = TextAnchor.MiddleCenter
        };

        heading = new GUIStyle(GUI.skin.label)
        {
            font = uiBold,
            fontSize = 34
        };

        label = new GUIStyle(GUI.skin.label)
        {
            font = uiBold,
            fontSize = 22
        };

        small = new GUIStyle(GUI.skin.label)
        {
            font = uiRegular,
            fontSize = 17
        };

        center = new GUIStyle(label)
        {
            alignment = TextAnchor.MiddleCenter
        };

        description = new GUIStyle(small)
        {
            wordWrap = true
        };

        button = new GUIStyle(GUI.skin.button)
        {
            font = uiBold,
            fontSize = 21
        };

        navButton = new GUIStyle(button)
        {
            fontSize = 18
        };

        stageLabel = new GUIStyle(label)
        {
            fontSize = 19
        };

        stageStars = new GUIStyle(center)
        {
            fontSize = 31
        };

        stageStars.normal.textColor =
            new Color(1, .78f, .25f);

        resultStarsStyle = new GUIStyle(title)
        {
            fontSize = 64
        };

        resultStarsStyle.normal.textColor =
            new Color(1, .79f, .25f);

        settingsToggle = new GUIStyle(GUI.skin.toggle)
        {
            font = uiBold,
            fontSize = 18
        };

        transitionLabel = new GUIStyle(center);

        SetTextColor(title, accent);
        SetTextColor(heading, accent);
        SetTextColor(label, Color.white);
        SetTextColor(small, muted);
        SetTextColor(center, Color.white);
        SetTextColor(description, muted);
        SetTextColor(button, Color.white);
        SetTextColor(navButton, Color.white);

        GUI.skin.font = uiRegular;
    }

    void SetTextColor(GUIStyle style, Color color)
    {
        style.normal.textColor = color;
        style.hover.textColor = color;
        style.active.textColor = color;
        style.focused.textColor = color;

        style.onNormal.textColor = color;
        style.onHover.textColor = color;
        style.onActive.textColor = color;
        style.onFocused.textColor = color;
    }

    bool Btn(
        Rect r,
        string text,
        bool primary = false,
        bool enabled = true)
    {
        bool old = GUI.enabled;

        GUI.enabled = old && enabled;

        if (primary && GUI.enabled)
            GUI.backgroundColor = accent;

        bool pressed = GUI.Button(r, text, button);

        GUI.backgroundColor = Color.white;
        GUI.enabled = old;

        return pressed;
    }

    void Header(
        string eyebrow,
        string name,
        string detail)
    {
        GUI.Label(
            new Rect(64, 32, 1100, 30),
            eyebrow, small
        );

        GUI.Label(
            new Rect(64, 60, 1150, 58),
            name, heading
        );

        GUI.Label(
            new Rect(64, 119, 1150, 35),
            detail, small
        );

        Fill(
            new Rect(64, 159, 1152, 2),
            new Color(.17f, .38f, .42f)
        );
    }

    public static void DrawActiveView(
        DreamJumbSceneView view)
    {
        if (!instance || instance.white == null)
            return;

        instance.accent = view.Accent;

        instance.RenderSceneView(
            view.gameObject.scene.path
        );
    }

    void OnGUI()
    {
        if (white == null || center == null)
            return;

        int depth = GUI.depth;

        GUI.depth = -100;

        DrawSceneTransition();

        if (Event.current.type == EventType.Repaint
            && Time.unscaledTime < navigationMessageUntil)
        {
            GUI.Label(
                new Rect(
                    0,
                    Screen.height - 54,
                    Screen.width,
                    40
                ),
                navigationMessage,
                center
            );
        }

        GUI.depth = depth;
    }

    void RenderSceneView(string path)
    {
        GUI.color = Color.white;
        GUI.contentColor = Color.white;
        GUI.backgroundColor = Color.white;

        InitStyles();

        title.normal.textColor = accent;
        heading.normal.textColor = accent;

        Matrix4x4 old = GUI.matrix;

        Rect frame = GuiFrame();

        float scale = frame.width / 1280f;

        int pageIndex = System.Array.FindIndex(
            PageScenes,
            name => path == "Assets/Scenes/UI/"
                + name + ".unity"
        );

        bool game = pageIndex < 0;

        // Khong ve IMGUI de tranh che PauseCanvas
        if (pageIndex == (int)MenuPage.Pause
            && pauseCanvas != null
            && pauseCanvas.gameObject.activeInHierarchy)
        {
            return;
        }

        if (!game)
            DrawCavernBackdrop();

        GUI.matrix = Matrix4x4.TRS(
            new Vector3(frame.x, frame.y, 0),
            Quaternion.identity,
            new Vector3(scale, scale, 1)
        );

        bool enabled = GUI.enabled;

        GUI.enabled = enabled
            && !IsTransitioning
            && !loadingPresentation
            && path == DesiredScenePath();

        if (game)
        {
            if (body && !restoringSavedRun)
                DrawHUD();
        }
        else
        {
            switch ((MenuPage)pageIndex)
            {
                case MenuPage.Home:
                    DrawHome();
                    break;

                case MenuPage.Characters:
                    DrawCharacters();
                    break;

                case MenuPage.Maps:
                    DrawMaps();
                    break;

                case MenuPage.Stages:
                    DrawStages();
                    break;

                case MenuPage.Settings:
                    DrawSettings();
                    break;

                case MenuPage.Controls:
                    DrawControlsSettings();
                    break;

                case MenuPage.Pause:
                    // PauseCanvas quan ly giao dien Pause
                    break;

                case MenuPage.Result:
                    DrawResult();
                    break;
            }
        }

        GUI.enabled = enabled;
        GUI.matrix = old;
    }

    // ==============================
    // HUD TRONG MAN CHOI
    // ==============================

    void DrawHUD()
    {
        // Chi ve HUD IMGUI cu khi Canvas chua hoat dong.
        // HUD moi do CanvasHUD.cs quan ly.
        if (gameplayCanvas == null ||
            !gameplayCanvas.gameObject.activeInHierarchy)
        {
            Fill(
                new Rect(0, 0, 1280, 58),
                panel
            );

            GUI.Label(
                new Rect(20, 11, 325, 38),
                SelectedHero.Name + "  "
                + new string(
                    '●',
                    Mathf.Max(0, hp)
                )
                + new string(
                    '○',
                    Mathf.Max(
                        0,
                        SelectedHero.Health - hp
                    )
                ),
                label
            );

            GUI.Label(
                new Rect(355, 14, 395, 35),
                CurrentMap.Name + "  •  Màn "
                + ((stage - 1)
                    % MapCatalog.StagesPerRegion + 1),
                small
            );

            GUI.Label(
                new Rect(840, 10, 340, 38),
                "Tinh thể " + CollectedGems()
                + "/" + mainGemCount
                + "  •  Điểm " + score,
                label
            );

            // Chi hien nut Pause IMGUI
            // khi HUD Canvas chua hoat dong.
            if (Btn(
                new Rect(1192, 7, 66, 44),
                "II"))
            {
                PauseGame();
            }
        }

        // Giu nguyen cac chuc nang khac cua BTL
        DrawPerformanceDisplay();
        DrawSecretNotice();
        DrawBossStatus();
        DrawMobileControls();

        if (shielded)
        {
            GUI.Label(
                new Rect(25, 72, 450, 35),
                "KHIÊN ĐANG HOẠT ĐỘNG",
                label
            );
        }
    }

    // ==============================
    // MENU CHINH
    // ==============================

    bool showLeaderboard;

    void DrawHome()
    {
        if (showLeaderboard)
        {
            DrawLeaderboard();
            return;
        }

        GUI.Label(
            new Rect(0, 58, 1280, 78),
            "DREAMJUMB",
            title
        );

        GUI.Label(
            new Rect(0, 143, 1280, 40),
            "HÀNH TRÌNH KHÁM PHÁ HANG ĐỘNG",
            center
        );

        Fill(
            new Rect(384, 205, 512, 413),
            new Color(.24f, .58f, .55f, .55f)
        );

        Fill(
            new Rect(386, 207, 508, 409),
            panel
        );

        if (Btn(
            new Rect(420, 230, 440, 53),
            "CHƠI MỚI",
            true))
        {
            selectedRegion = 0;
            selectedMap = 1;
            heroIndex = 0;
            menuPage = MenuPage.Maps;
        }

        if (Btn(
            new Rect(420, 295, 440, 53),
            HasSave
                ? "TIẾP TỤC"
                : "TIẾP TỤC (CHƯA CÓ LƯU)",
            false,
            HasSave))
        {
            ContinueGame();
        }

        if (Btn(
            new Rect(420, 360, 440, 53),
            "BẢNG XẾP HẠNG"))
        {
            showLeaderboard = true;
        }

        if (Btn(
            new Rect(420, 425, 440, 53),
            "CÀI ĐẶT"))
        {
            settingsReturn = MenuPage.Home;
            menuPage = MenuPage.Settings;
        }

        if (Btn(
            new Rect(420, 490, 440, 53),
            "THOÁT GAME"))
        {
            Application.Quit();
        }

        GUI.Label(
            new Rect(420, 554, 440, 40),
            "Điểm cao nhất: " + best,
            center
        );
    }

    // ==============================
    // BANG XEP HANG
    // ==============================

    void DrawLeaderboard()
    {
        Header(
            "THÀNH TÍCH",
            "Bảng xếp hạng",
            "5 lượt hoàn thành màn có điểm cao nhất trên thiết bị này"
        );

        Fill(
            new Rect(64, 186, 1152, 372),
            panel
        );

        GUI.Label(
            new Rect(90, 199, 110, 32),
            "Hạng", small
        );

        GUI.Label(
            new Rect(224, 199, 390, 32),
            "Màn chơi", small
        );

        GUI.Label(
            new Rect(660, 199, 260, 32),
            "Nhân vật", small
        );

        GUI.Label(
            new Rect(1004, 199, 180, 32),
            "Điểm", small
        );

        var entries = leaderboard.entries;

        if (entries.Count == 0)
        {
            GUI.Label(
                new Rect(120, 300, 1040, 50),
                "Hoàn thành một màn để xuất hiện trên bảng xếp hạng.",
                center
            );
        }

        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];

            float y = 240 + i * 59;

            Fill(
                new Rect(80, y, 1120, 49),
                new Color(.09f, .21f, .25f)
            );

            GUI.Label(
                new Rect(90, y, 110, 49),
                (i + 1).ToString(),
                label
            );

            GUI.Label(
                new Rect(224, y, 390, 49),
                MapCatalog.All[entry.stage - 1].Name,
                label
            );

            GUI.Label(
                new Rect(660, y, 260, 49),
                HeroCatalog.All[entry.hero].Name,
                label
            );

            GUI.Label(
                new Rect(1004, y, 180, 49),
                entry.score.ToString(),
                label
            );
        }

        if (Btn(
            new Rect(64, 630, 190, 55),
            "QUAY LẠI"))
        {
            showLeaderboard = false;
        }
    }

    // ==============================
    // CHON NHAN VAT
    // ==============================

    void DrawCharacters()
    {
        Header(
            "BƯỚC 3 / NHÂN VẬT",
            "Chọn nhân vật",
            MapCatalog.All[selectedMap - 1].Name
            + "  •  E: kỹ năng"
        );

        for (int i = 0;
            i < HeroCatalog.All.Length;
            i++)
        {
            var h = HeroCatalog.All[i];

            float x = 64 + i * 294;

            Rect card = new Rect(
                x, 190, 270, 385
            );

            Fill(card, panel);

            Fill(
                new Rect(x, 190, 270, 4),
                i == heroIndex
                    ? h.Accent
                    : new Color(.18f, .32f, .39f)
            );

            var sprite =
                LumenArt.PolishedHero(i, 0, 0);

            if (sprite)
            {
                GUI.DrawTexture(
                    new Rect(
                        x + 82,
                        210,
                        106,
                        135
                    ),
                    sprite.texture,
                    ScaleMode.ScaleToFit
                );
            }

            GUI.Label(
                new Rect(x + 15, 352, 240, 35),
                h.Name + "  /  " + h.Role,
                label
            );

            GUI.Label(
                new Rect(x + 15, 389, 240, 28),
                "Máu " + h.Health
                + "   Tốc " + h.Speed.ToString("0.0")
                + "   Nhảy " + h.Jump.ToString("0.0"),
                small
            );

            GUI.Label(
                new Rect(x + 15, 421, 240, 32),
                h.Skill + " • "
                + h.Cooldown + " giây",
                label
            );

            GUI.Label(
                new Rect(x + 15, 458, 240, 56),
                h.Description,
                description
            );

            if (Btn(
                new Rect(x + 15, 521, 240, 43),
                i == heroIndex
                    ? "ĐÃ CHỌN"
                    : "CHỌN",
                i == heroIndex))
            {
                heroIndex = i;
            }
        }

        if (Btn(
            new Rect(64, 633, 190, 53),
            "QUAY LẠI"))
        {
            menuPage = MenuPage.Stages;
        }

        if (Btn(
            new Rect(970, 633, 246, 53),
            "BẮT ĐẦU CHƠI",
            true,
            CanPlay(selectedMap)))
        {
            StartMap(selectedMap);
        }
    }

    // ==============================
    // CHON BAN DO
    // ==============================

    readonly string[] regionNames =
    {
        "RỪNG & HẦM MỎ",
        "BĂNG & DUNG NHAM",
        "ÁNH TRĂNG & THÀNH TRÌ"
    };

    readonly string[] regionDescriptions =
    {
        "Khởi đầu trong khu rừng rêu và hầm mỏ hổ phách.",
        "Vượt qua khe băng và tàn tích lửa.",
        "Khám phá khu vườn trăng và thành trì cuối cùng."
    };

    void DrawPreview(int index, Rect rect)
    {
        var map = MapCatalog.All[index];

        if (!mapPreviewLoaded[index])
        {
            mapPreviews[index] =
                Resources.Load<Texture2D>(
                    "Lumen/MapPreviews/Map_"
                    + MapCatalog.ArtIndices[index]
                );

            mapPreviewLoaded[index] = true;
        }

        var preview = mapPreviews[index];

        if (preview)
        {
            GUI.DrawTexture(
                rect,
                preview,
                ScaleMode.ScaleToFit
            );
        }
        else
        {
            Fill(rect, map.Color);
        }
    }

    void DrawMaps()
    {
        Header(
            "BƯỚC 1 / BẢN ĐỒ",
            "Chọn bản đồ",
            "Hoàn thành khu vực trước để mở khu vực tiếp theo."
        );

        for (int i = 0;
            i < MapCatalog.RegionCount;
            i++)
        {
            int first =
                i * MapCatalog.StagesPerRegion + 1;

            bool unlocked = CanPlay(first);

            float x = 64 + i * 392;

            Fill(
                new Rect(x, 190, 368, 370),
                panel
            );

            Fill(
                new Rect(x, 190, 368, 4),
                i == selectedRegion
                    ? accent
                    : MapCatalog.All[first - 1].Color
            );

            DrawPreview(
                first - 1,
                new Rect(x + 14, 210, 340, 158)
            );

            if (!unlocked)
            {
                Fill(
                    new Rect(
                        x + 14,
                        210,
                        340,
                        158
                    ),
                    new Color(0, 0, 0, .58f)
                );
            }

            GUI.Label(
                new Rect(x + 14, 389, 340, 34),
                regionNames[i],
                label
            );

            GUI.Label(
                new Rect(x + 14, 432, 335, 56),
                regionDescriptions[i],
                description
            );

            GUI.Label(
                new Rect(x + 14, 490, 335, 30),
                "3 màn  •  ★ "
                + RegionStars(i) + "/9",
                small
            );

            if (Btn(
                new Rect(x + 14, 517, 340, 36),
                !unlocked
                    ? "CHƯA MỞ"
                    : selectedRegion == i
                        ? "ĐÃ CHỌN"
                        : "CHỌN BẢN ĐỒ",
                selectedRegion == i,
                unlocked))
            {
                selectedRegion = i;
                selectedMap = first;
            }
        }

        if (Btn(
            new Rect(64, 630, 190, 55),
            "QUAY LẠI"))
        {
            menuPage = MenuPage.Home;
        }

        if (Btn(
            new Rect(962, 630, 254, 55),
            "CHỌN MÀN",
            true,
            CanPlay(
                selectedRegion
                * MapCatalog.StagesPerRegion + 1
            )))
        {
            selectedMap =
                selectedRegion
                * MapCatalog.StagesPerRegion + 1;

            menuPage = MenuPage.Stages;
        }
    }

    // ==============================
    // CHON MAN CHOI
    // ==============================

    void DrawStages()
    {
        Header(
            "BƯỚC 2 / MÀN CHƠI",
            "Chọn màn chơi",
            regionNames[selectedRegion]
            + "  •  Hoàn thành màn trước để mở màn sau."
        );

        for (int j = 0;
            j < MapCatalog.StagesPerRegion;
            j++)
        {
            int i =
                selectedRegion
                * MapCatalog.StagesPerRegion + j;

            int n = i + 1;

            var map = MapCatalog.All[i];

            bool unlocked = CanPlay(n);

            float x = 64 + j * 392;

            Fill(
                new Rect(x, 190, 368, 390),
                panel
            );

            Fill(
                new Rect(x, 190, 368, 4),
                selectedMap == n
                    ? accent
                    : map.Color
            );

            DrawPreview(
                i,
                new Rect(x + 14, 209, 340, 153)
            );

            if (!unlocked)
            {
                Fill(
                    new Rect(x + 14, 209, 340, 153),
                    new Color(0, 0, 0, .62f)
                );
            }

            GUI.Label(
                new Rect(x + 14, 374, 340, 32),
                "MÀN " + (j + 1)
                + "  •  " + map.Name,
                stageLabel
            );

            GUI.Label(
                new Rect(x + 14, 418, 340, 52),
                map.Description,
                description
            );

            GUI.Label(
                new Rect(x + 14, 471, 340, 44),
                StarText(BestStars(n)),
                stageStars
            );

            GUI.Label(
                new Rect(x + 14, 512, 340, 25),
                !unlocked
                    ? "Hoàn thành màn trước"
                    : IsCompleted(n)
                        ? "Đã hoàn thành"
                        : "Sẵn sàng",
                small
            );

            if (Btn(
                new Rect(x + 14, 539, 340, 35),
                !unlocked
                    ? "CHƯA MỞ"
                    : selectedMap == n
                        ? "ĐÃ CHỌN"
                        : "CHỌN MÀN",
                selectedMap == n,
                unlocked))
            {
                selectedMap = n;
            }
        }

        if (Btn(
            new Rect(64, 630, 190, 55),
            "QUAY LẠI"))
        {
            menuPage = MenuPage.Maps;
        }

        if (Btn(
            new Rect(962, 630, 254, 55),
            "CHỌN NHÂN VẬT",
            true,
            CanPlay(selectedMap)))
        {
            menuPage = MenuPage.Characters;
        }
    }

    // ==============================
    // CAI DAT
    // ==============================

    void DrawSettings()
    {
        Header(
            "TÙY CHỈNH",
            "Cài đặt",
            "Thay đổi được tự động lưu."
        );

        Fill(
            new Rect(64, 190, 554, 390),
            panel
        );

        Fill(
            new Rect(648, 190, 568, 390),
            panel
        );

        GUI.Label(
            new Rect(90, 211, 480, 42),
            "ÂM THANH",
            heading
        );

        GUI.Label(
            new Rect(675, 211, 480, 42),
            "ĐỒ HỌA",
            heading
        );

        masterVolume = VolumeSlider(
            "Tổng",
            masterVolume,
            285
        );

        musicVolume = VolumeSlider(
            "Nhạc nền",
            musicVolume,
            365
        );

        sfxVolume = VolumeSlider(
            "Hiệu ứng",
            sfxVolume,
            445
        );

        GUI.Label(
            new Rect(676, 281, 500, 30),
            "CHẤT LƯỢNG HÌNH ẢNH",
            label
        );

        string[] qs =
        {
            "THẤP",
            "VỪA",
            "CAO"
        };

        for (int i = 0; i < 3; i++)
        {
            if (Btn(
                new Rect(
                    676 + i * 166,
                    322,
                    154,
                    48
                ),
                qs[i],
                visualQuality == i))
            {
                visualQuality = i;
                StoreSettings();
            }
        }

        GUI.Label(
            new Rect(676, 398, 500, 30),
            "GIỚI HẠN KHUNG HÌNH",
            label
        );

        int[] fr = { 30, 60, 120 };

        for (int i = 0; i < 3; i++)
        {
            if (Btn(
                new Rect(
                    676 + i * 166,
                    439,
                    154,
                    48
                ),
                fr[i] + " FPS",
                fpsLimit == fr[i]))
            {
                fpsLimit = fr[i];
                StoreSettings();
            }
        }

        bool fs = GUI.Toggle(
            new Rect(680, 500, 470, 34),
            fullscreen,
            "  Toàn màn hình",
            settingsToggle
        );

        if (fs != fullscreen)
        {
            fullscreen = fs;
            Screen.fullScreen = fs;
        }

        bool measure = GUI.Toggle(
            new Rect(680, 540, 500, 34),
            showPerformanceDisplay,
            "  Hiện FPS và bộ nhớ",
            settingsToggle
        );

        if (measure != showPerformanceDisplay)
        {
            SetPerformanceDisplay(measure);
        }

        if (Btn(
            new Rect(64, 630, 190, 55),
            "QUAY LẠI"))
        {
            StoreSettings();
            menuPage = settingsReturn;
        }

        if (Btn(
            new Rect(912, 630, 304, 55),
            "TÙY CHỈNH ĐIỀU KHIỂN",
            true))
        {
            StoreSettings();
            menuPage = MenuPage.Controls;
        }
    }

    float VolumeSlider(
        string name,
        float v,
        float y)
    {
        GUI.Label(
            new Rect(90, y, 420, 36),
            name + "   "
            + Mathf.RoundToInt(v * 100)
            + "%",
            label
        );

        float next = GUI.HorizontalSlider(
            new Rect(90, y + 44, 485, 24),
            v,
            0,
            1
        );

        if (!Mathf.Approximately(v, next))
        {
            if (name == "Tổng")
                masterVolume = next;

            else if (name == "Nhạc nền")
                musicVolume = next;

            else
                sfxVolume = next;

            ApplyVolumeSettings();
        }

        return next;
    }

    // Khong con ham DrawPause IMGUI cu.
    // Toan bo giao dien Pause da duoc
    // chuyen sang CanvasPause.cs.

    // ==============================
    // KET QUA MAN CHOI
    // ==============================

    void DrawResult()
    {
        Header(
            "PHIÊU LƯU / KẾT QUẢ",
            won
                ? "Hoàn thành màn!"
                : "Bạn đã thất bại",
            CurrentMap.Name + "  •  Điểm " + score
        );

        Fill(
            new Rect(320, 185, 640, 446),
            panel
        );

        GUI.Label(
            new Rect(340, 200, 600, 90),
            StarText(won ? resultStars : 0),
            resultStarsStyle
        );

        if (won)
        {
            GUI.Label(
                new Rect(370, 302, 540, 32),
                "★  Hoàn thành màn",
                label
            );

            GUI.Label(
                new Rect(370, 341, 540, 32),
                (
                    resultCollected
                    >= CampaignRules.GemGoal(resultTotal)
                        ? "★"
                        : "☆"
                )
                + "  Thu thập 75% tinh thể ("
                + resultCollected
                + "/" + resultTotal + ")",
                label
            );

            GUI.Label(
                new Rect(370, 380, 540, 32),
                (
                    hp >= SelectedHero.Health
                        ? "★"
                        : "☆"
                )
                + "  Không mất máu",
                label
            );

            GUI.Label(
                new Rect(370, 426, 540, 29),
                "Kỷ lục màn: "
                + StarText(BestStars(stage)),
                small
            );
        }
        else
        {
            GUI.Label(
                new Rect(340, 348, 600, 40),
                "Hoàn thành màn để nhận sao.",
                center
            );
        }

        GUI.Label(
            new Rect(370, 452, 540, 26),
            "Điểm cao nhất: " + best,
            small
        );

        if (won
            && stage < MapCatalog.All.Length
            && Btn(
                new Rect(350, 484, 580, 50),
                "MÀN TIẾP THEO",
                true,
                CanPlay(stage + 1)
            ))
        {
            StartMap(stage + 1);
        }

        if (Btn(
            new Rect(350, 548, 285, 53),
            lost
                ? "THỬ LẠI"
                : "CHƠI LẠI"))
        {
            StartMap(stage);
        }

        if (Btn(
            new Rect(650, 548, 280, 53),
            "MENU CHÍNH"))
        {
            ReturnHome();
        }
    }
}

// ==================================
// HIEU UNG CHUYEN SCENE
// ==================================

public partial class LumenGame
{
    string navigationMessage;

    float navigationMessageUntil;

    System.Action sceneAction;

    bool quickSceneFade;

    int sceneTransitionPhase;

    float sceneFade;
    float menuFade = 0;

    int lastPresentation = -1;

    bool IsTransitioning =>
        sceneTransitionPhase != 0;

    void BeginSceneTransition(
        System.Action action,
        bool quick = false)
    {
        if (IsTransitioning || action == null)
            return;

        if (pendingUnitySceneOperation != null
            && !pendingUnitySceneOperation.isDone)
        {
            navigationMessage =
                "Unity vẫn đang tải cảnh. Hãy thử lại sau khi tải xong.";

            navigationMessageUntil =
                Time.unscaledTime + 6f;

            return;
        }

        sceneAction = action;
        quickSceneFade = quick;
        sceneTransitionPhase = 1;
        sceneFade = 0;

        ResetTouchControls();

        if (body)
            body.simulated = false;
    }

    bool TickSceneTransition()
    {
        if (sceneTransitionPhase == 0)
            return false;

        float dt = Mathf.Min(
            Time.unscaledDeltaTime,
            .1f
        );

        if (sceneTransitionPhase == 1)
        {
            sceneFade = Mathf.MoveTowards(
                sceneFade,
                1,
                dt / (
                    quickSceneFade
                        ? .11f
                        : .22f
                )
            );

            if (sceneFade >= 1)
            {
                sceneTransitionPhase = 2;

                var action = sceneAction;

                sceneAction = null;

                try
                {
                    action?.Invoke();

                    if (!restoringSavedRun)
                        SyncPresentation();
                }
                catch (System.Exception error)
                {
                    RecoverPresentation(error);
                }

                if (body)
                    body.simulated = false;
            }
        }
        else
        {
            if (loadingPresentation
                || restoringSavedRun)
            {
                return true;
            }

            sceneFade = Mathf.MoveTowards(
                sceneFade,
                0,
                dt / (
                    quickSceneFade
                        ? .17f
                        : .38f
                )
            );

            if (sceneFade <= 0)
            {
                sceneTransitionPhase = 0;

                ResetTouchControls();

                if (body)
                {
                    body.simulated =
                        started
                        && !paused
                        && !won
                        && !lost;
                }
            }
        }

        return true;
    }

    void DrawSceneTransition()
    {
        if (Event.current.type
            != EventType.Repaint)
        {
            return;
        }

        int presentation =
            started
            && !paused
            && !lost
            && !won
                ? 99
                : (int)menuPage;

        if (presentation != lastPresentation)
        {
            lastPresentation = presentation;
            menuFade = .16f;
        }

        menuFade = Mathf.Max(
            0,
            menuFade - Time.unscaledDeltaTime
        );

        float a = IsTransitioning
            ? Mathf.SmoothStep(0, 1, sceneFade)
            : menuFade / .16f * .25f;

        if (a <= 0)
            return;

        Fill(
            new Rect(
                0,
                0,
                Screen.width,
                Screen.height
            ),
            new Color(
                .025f,
                .055f,
                .09f,
                a
            )
        );

        if (IsTransitioning && sceneFade > .8f)
        {
            Rect frame = GuiFrame();

            float k = frame.width / 1280f;

            transitionLabel.fontSize =
                Mathf.Max(
                    12,
                    Mathf.RoundToInt(25 * k)
                );

            GUI.color = new Color(
                1,
                1,
                1,
                Mathf.Clamp01(
                    (sceneFade - .8f) * 5
                )
            );

            GUI.Label(
                new Rect(
                    frame.x,
                    frame.y + frame.height * .46f,
                    frame.width,
                    frame.height * .09f
                ),
                sceneTransitionPhase == 1
                || loadingPresentation
                || restoringSavedRun
                    ? "ĐANG CHUYỂN CẢNH"
                    : started
                        && !paused
                        && !won
                        && !lost
                            ? CurrentMap.Name.ToUpperInvariant()
                            : "DREAMJUMB",
                transitionLabel
            );

            GUI.color = Color.white;
        }
    }
}

// ==================================
// NEN GIAO DIEN
// ==================================

public partial class LumenGame
{
    Texture2D cavernGradient;

    Color CavernPalette
    {
        get
        {
            int region =
                (Mathf.Max(1, stage) - 1)
                / MapCatalog.StagesPerRegion;

            if (region == 0)
                return new Color(.40f, .96f, .69f);

            if (region == 1)
                return new Color(.96f, .62f, .43f);

            return new Color(.70f, .58f, 1f);
        }
    }

    void DrawCavernBackdrop()
    {
        if (Event.current.type
            != EventType.Repaint)
        {
            return;
        }

        if (!cavernGradient)
        {
            cavernGradient = new Texture2D(
                1,
                64,
                TextureFormat.RGBA32,
                false
            );

            cavernGradient.wrapMode =
                TextureWrapMode.Clamp;

            cavernGradient.filterMode =
                FilterMode.Bilinear;

            for (int i = 0; i < 64; i++)
            {
                float t = i / 63f;

                cavernGradient.SetPixel(
                    0,
                    i,
                    new Color(
                        .012f,
                        .033f + .028f * t,
                        .065f + .04f * t,
                        .75f
                        + .19f
                        * Mathf.Abs(t * 2 - 1)
                    )
                );
            }

            cavernGradient.Apply(
                false,
                true
            );
        }

        GUI.DrawTexture(
            new Rect(
                0,
                0,
                Screen.width,
                Screen.height
            ),
            cavernGradient
        );
    }
}
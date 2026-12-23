using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public partial class LumenGame
{
    private Canvas gameplayCanvas;
    private RectTransform hudFrame;

    private Text hpText;
    private Text scoreText;
    private Text mapText;

    // Tao Canvas HUD
    void CreateCanvasHUD()
    {
        if (gameplayCanvas != null) return;

        GameObject root = new GameObject(
            "Gameplay Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        DontDestroyOnLoad(root);

        gameplayCanvas =
            root.GetComponent<Canvas>();

        gameplayCanvas.renderMode =
            RenderMode.ScreenSpaceOverlay;

        gameplayCanvas.sortingOrder = 0;

        // Thiet lap Canvas Scaler
        CanvasScaler scaler =
            root.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ConstantPixelSize;

        scaler.scaleFactor = 1f;

        // Tao EventSystem neu chua co
        if (EventSystem.current == null)
        {
            GameObject events = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(StandaloneInputModule)
            );

            events.transform.SetParent(
                transform, false
            );
        }

        // Tao khung HUD
        GameObject frame = new GameObject(
            "HUD",
            typeof(RectTransform),
            typeof(Image)
        );

        frame.transform.SetParent(
            root.transform, false
        );

        hudFrame =
            frame.GetComponent<RectTransform>();

        // Anchor va Pivot o goc tren ben trai
        hudFrame.anchorMin = new Vector2(0, 1);
        hudFrame.anchorMax = new Vector2(0, 1);
        hudFrame.pivot = new Vector2(0, 1);

        hudFrame.sizeDelta =
            new Vector2(1280, 58);

        // Nen cua HUD
        Image hudImage =
            frame.GetComponent<Image>();

        hudImage.color = panel;
        hudImage.raycastTarget = false;

        // Text hien thi mau va nhan vat
        hpText = CreateHUDText(
            "Health Text",
            new Vector2(0, 1),
            new Vector2(20, -11),
            new Vector2(325, 38),
            22
        );

        // Text hien thi ban do
        mapText = CreateHUDText(
            "Map Text",
            new Vector2(0.5f, 1),
            new Vector2(-87.5f, -14),
            new Vector2(395, 35),
            17
        );

        // Text hien thi diem va tinh the
        scoreText = CreateHUDText(
            "Score Text",
            new Vector2(1, 1),
            new Vector2(-100, -10),
            new Vector2(340, 38),
            22
        );

        // Tao nut Pause
        CreateHUDPauseButton();

        root.SetActive(false);
    }

    // Ham tao Text dung chung
    Text CreateHUDText(
        string name,
        Vector2 anchor,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        GameObject go = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Text)
        );

        go.transform.SetParent(
            hudFrame, false
        );

        RectTransform rect =
            go.GetComponent<RectTransform>();

        // Thiet lap Anchor va Pivot
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;

        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text txt = go.GetComponent<Text>();

        // Su dung font chu co san cua game
        txt.font = Resources.Load<Font>(
            "Lumen/Fonts/NotoSans-Bold"
        );

        if (txt.font == null)
        {
            txt.font =
                Resources.GetBuiltinResource<Font>(
                    "LegacyRuntime.ttf"
                );
        }

        txt.fontSize = fontSize;
        txt.color = Color.white;

        txt.alignment =
            TextAnchor.MiddleLeft;

        // Tu dong dieu chinh co chu neu can
        txt.resizeTextForBestFit = true;

        txt.resizeTextMinSize =
            Mathf.Max(12, fontSize - 5);

        txt.resizeTextMaxSize = fontSize;

        txt.raycastTarget = false;

        return txt;
    }

    // Tao Button Pause trong Canvas HUD
    void CreateHUDPauseButton()
    {
        GameObject go = new GameObject(
            "Pause Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        go.transform.SetParent(
            hudFrame, false
        );

        RectTransform rect =
            go.GetComponent<RectTransform>();

        // Neo nut Pause vao goc tren ben phai
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(1, 1);

        rect.anchoredPosition =
            new Vector2(-22, -7);

        rect.sizeDelta =
            new Vector2(66, 44);

        // Nen cua Button
        Image image = go.GetComponent<Image>();

        image.color = Color.white;

        // Thiet lap Button
        Button btn = go.GetComponent<Button>();

        btn.targetGraphic = image;

        // Mau cac trang thai cua Button
        ColorBlock colors = btn.colors;

        colors.normalColor =
            new Color(0.09f, 0.21f, 0.25f);

        colors.highlightedColor =
            new Color(0.18f, 0.40f, 0.44f);

        colors.pressedColor =
            new Color(0.12f, 0.30f, 0.34f);

        colors.selectedColor =
            colors.highlightedColor;

        colors.fadeDuration = 0.08f;

        btn.colors = colors;

        // Gan su kien OnClick
        btn.onClick.AddListener(PauseGame);

        // Tao Text cua Button
        GameObject textObject = new GameObject(
            "Text",
            typeof(RectTransform),
            typeof(Text)
        );

        textObject.transform.SetParent(
            go.transform, false
        );

        RectTransform textRect =
            textObject.GetComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;

        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text txt = textObject.GetComponent<Text>();

        txt.font = Resources.Load<Font>(
            "Lumen/Fonts/NotoSans-Bold"
        );

        if (txt.font == null)
        {
            txt.font =
                Resources.GetBuiltinResource<Font>(
                    "LegacyRuntime.ttf"
                );
        }

        txt.text = "II";
        txt.fontSize = 22;
        txt.color = Color.white;

        txt.alignment =
            TextAnchor.MiddleCenter;

        txt.raycastTarget = false;
    }

    // Cap nhat Canvas HUD
    void UpdateCanvasHUD()
    {
        bool show = started
            && !paused
            && !won
            && !lost
            && body != null
            && !restoringSavedRun
            && UnityEngine.SceneManagement.SceneManager
                .GetActiveScene().path
                == StageScenePath(stage);

        // Tao Canvas khi can su dung
        if (gameplayCanvas == null)
        {
            if (!show) return;

            CreateCanvasHUD();
        }

        gameplayCanvas.gameObject.SetActive(show);

        if (!show) return;

        // Lay vung man hinh an toan
        Rect safe = Screen.safeArea;

        if (safe.width <= 0 || safe.height <= 0)
        {
            safe = new Rect(
                0,
                0,
                Mathf.Max(1, Screen.width),
                Mathf.Max(1, Screen.height)
            );
        }

        // Tinh ti le UI dua tren do phan giai
        float scale = Mathf.Min(
            safe.width / 1280f,
            safe.height / 720f
        );

        // Neo HUD vao goc tren ben trai
        hudFrame.anchorMin = new Vector2(0, 1);
        hudFrame.anchorMax = new Vector2(0, 1);
        hudFrame.pivot = new Vector2(0, 1);

        // Bam sat mep tren cua vung an toan
        hudFrame.anchoredPosition = new Vector2(
            safe.xMin,
            -(Screen.height - safe.yMax)
        );

        // Tu dong mo rong HUD theo chieu ngang
        hudFrame.sizeDelta = new Vector2(
            safe.width / scale,
            58
        );

        // Giu dung ti le giao dien
        hudFrame.localScale = new Vector3(
            scale,
            scale,
            1
        );

        // Cap nhat mau va ten nhan vat
        hpText.text = SelectedHero.Name + "  "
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
            );

        // Cap nhat ban do va so man
        mapText.text = CurrentMap.Name
            + "  •  Màn "
            + ((stage - 1)
                % MapCatalog.StagesPerRegion + 1);

        mapText.color = muted;

        // Cap nhat tinh the va diem
        scoreText.text = "Tinh thể "
            + CollectedGems()
            + "/" + mainGemCount
            + "  •  Điểm " + score;
    }
}
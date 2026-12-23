using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public partial class LumenGame
{
    private Canvas pauseCanvas;
    private RectTransform pauseFrame;
    private Text pauseDetail;
    private Text pauseStats;
    private Button pauseContinueButton;
    private Font pauseFont;

    // Tao UI mot lan, tai su dung khi doi scene
    void CreatePauseCanvas()
    {
        if (pauseCanvas != null) return;

        GameObject root = new GameObject(
            "PauseCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        root.SetActive(false);
        DontDestroyOnLoad(root);

        pauseCanvas = root.GetComponent<Canvas>();

        pauseCanvas.renderMode =
            RenderMode.ScreenSpaceOverlay;

        pauseCanvas.sortingOrder = 20;

        // Canvas Scaler
        CanvasScaler scaler =
            root.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1280, 720);

        scaler.screenMatchMode =
            CanvasScaler.ScreenMatchMode.Expand;

        // Tao EventSystem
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

        // Tai font chu co san
        pauseFont = Resources.Load<Font>(
            "Lumen/Fonts/NotoSans-Bold"
        );

        if (pauseFont == null)
        {
            pauseFont =
                Resources.GetBuiltinResource<Font>(
                    "LegacyRuntime.ttf"
                );
        }

        // Nen toi phu kin man hinh
        Image shade = CreatePauseImage(
            "Backdrop",
            root.transform,
            new Color(0.018f, 0.045f, 0.075f, 0.87f)
        );

        StretchPauseRect(shade.rectTransform);

        // Tao khung Pause
        GameObject frame = new GameObject(
            "Pause Frame",
            typeof(RectTransform)
        );

        frame.transform.SetParent(
            root.transform, false
        );

        pauseFrame = frame.GetComponent<RectTransform>();

        SetPauseRect(
            pauseFrame,
            Vector2.zero,
            new Vector2(1280, 720)
        );

        Color accentColor =
            new Color(0.44f, 0.96f, 0.81f);

        // Tao Panel nen
        Image panelImage = CreatePauseImage(
            "Pause Panel",
            pauseFrame,
            new Color(0.045f, 0.105f, 0.16f, 0.98f)
        );

        SetPauseRect(
            panelImage.rectTransform,
            Vector2.zero,
            new Vector2(560, 550)
        );

        // Duong vien tren Panel
        Image accentLine = CreatePauseImage(
            "Accent",
            panelImage.transform,
            accentColor
        );

        SetPauseRect(
            accentLine.rectTransform,
            new Vector2(0, 272),
            new Vector2(560, 6)
        );

        accentLine.raycastTarget = false;

        // Tieu de
        CreatePauseText(
            "Title",
            panelImage.transform,
            "TẠM DỪNG",
            new Vector2(0, 205),
            new Vector2(480, 62),
            40,
            accentColor
        );

        // Thong tin ban do va nhan vat
        pauseDetail = CreatePauseText(
            "Map and Hero",
            panelImage.transform,
            "",
            new Vector2(0, 151),
            new Vector2(480, 35),
            20,
            Color.white
        );

        // Thong tin mau, tinh the va diem
        pauseStats = CreatePauseText(
            "Run Stats",
            panelImage.transform,
            "",
            new Vector2(0, 113),
            new Vector2(480, 30),
            17,
            new Color(0.64f, 0.78f, 0.81f)
        );

        // Duong phan cach
        Image divider = CreatePauseImage(
            "Divider",
            panelImage.transform,
            new Color(0.18f, 0.38f, 0.42f)
        );

        SetPauseRect(
            divider.rectTransform,
            new Vector2(0, 85),
            new Vector2(460, 2)
        );

        divider.raycastTarget = false;

        // Nut tiep tuc
        pauseContinueButton = CreatePauseButton(
            panelImage.transform,
            "Continue Button",
            "TIẾP TỤC",
            38,
            ResumeGame,
            true
        );

        // Nut cai dat
        CreatePauseButton(
            panelImage.transform,
            "Settings Button",
            "CÀI ĐẶT",
            -34,
            OpenPauseSettings
        );

        // Nut choi lai
        CreatePauseButton(
            panelImage.transform,
            "Restart Button",
            "CHƠI LẠI MÀN",
            -106,
            RestartPausedStage
        );

        // Nut luu va ve menu
        CreatePauseButton(
            panelImage.transform,
            "Home Button",
            "LƯU VÀ VỀ MENU CHÍNH",
            -178,
            SaveAndReturnHome
        );
    }

    // Thiet lap Anchor va Pivot o giua
    static void SetPauseRect(
        RectTransform rect,
        Vector2 position,
        Vector2 size)
    {
        rect.anchorMin =
            rect.anchorMax =
            rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    // Keo gian RectTransform
    static void StretchPauseRect(
        RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.offsetMin =
            rect.offsetMax =
            Vector2.zero;
    }

    // Ham tao UI Image
    Image CreatePauseImage(
        string name,
        Transform parent,
        Color color)
    {
        GameObject go = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Image)
        );

        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();

        image.color = color;

        return image;
    }

    // Ham tao UI Text
    Text CreatePauseText(
        string name,
        Transform parent,
        string caption,
        Vector2 position,
        Vector2 size,
        int fontSize,
        Color color)
    {
        GameObject go = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Text)
        );

        go.transform.SetParent(parent, false);

        Text txt = go.GetComponent<Text>();

        SetPauseRect(
            txt.rectTransform,
            position,
            size
        );

        txt.font = pauseFont;
        txt.text = caption;
        txt.fontSize = fontSize;
        txt.color = color;

        txt.alignment =
            TextAnchor.MiddleCenter;

        txt.resizeTextForBestFit = true;

        txt.resizeTextMinSize =
            Mathf.Max(12, fontSize - 5);

        txt.resizeTextMaxSize = fontSize;

        txt.raycastTarget = false;

        return txt;
    }

    // Ham tao Button dung chung
    Button CreatePauseButton(
        Transform parent,
        string name,
        string caption,
        float y,
        UnityAction action,
        bool primary = false)
    {
        GameObject go = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        go.transform.SetParent(parent, false);

        SetPauseRect(
            go.GetComponent<RectTransform>(),
            new Vector2(0, y),
            new Vector2(460, 58)
        );

        Image image = go.GetComponent<Image>();

        image.color = Color.white;

        Button btn = go.GetComponent<Button>();

        btn.targetGraphic = image;

        // Mau sac cac trang thai Button
        ColorBlock colors = btn.colors;

        colors.normalColor = primary
            ? new Color(0.44f, 0.96f, 0.81f)
            : new Color(0.09f, 0.21f, 0.25f);

        colors.highlightedColor = primary
            ? new Color(0.67f, 1f, 0.91f)
            : new Color(0.18f, 0.40f, 0.44f);

        colors.selectedColor =
            colors.highlightedColor;

        colors.pressedColor = primary
            ? new Color(0.30f, 0.77f, 0.66f)
            : new Color(0.12f, 0.30f, 0.34f);

        colors.fadeDuration = 0.08f;

        btn.colors = colors;

        // Gan su kien OnClick bang code
        btn.onClick.AddListener(action);

        // Tao chu ben trong Button
        Text txt = CreatePauseText(
            "Text",
            go.transform,
            caption,
            Vector2.zero,
            new Vector2(440, 54),
            21,
            primary
                ? new Color(0.035f, 0.12f, 0.15f)
                : Color.white
        );

        StretchPauseRect(txt.rectTransform);

        txt.rectTransform.offsetMin =
            new Vector2(10, 2);

        txt.rectTransform.offsetMax =
            new Vector2(-10, -2);

        return btn;
    }

    // Kiem tra trang thai Pause
    bool CanUsePauseMenu()
    {
        return started
            && paused
            && !won
            && !lost
            && menuPage == MenuPage.Pause
            && !IsTransitioning
            && !loadingPresentation
            && !restoringSavedRun
            && SceneManager.GetActiveScene().path
                == PageScenePath((int)MenuPage.Pause);
    }

    // Tam dung game
    void PauseGame()
    {
        if (!started
            || paused
            || won
            || lost
            || IsTransitioning
            || loadingPresentation
            || restoringSavedRun)
        {
            return;
        }

        paused = true;

        ResetTouchControls();

        if (body)
            body.simulated = false;

        menuPage = MenuPage.Pause;

        SaveProgress();
    }

    // Tiep tuc game
    void ResumeGame()
    {
        if (!started
            || !paused
            || won
            || lost
            || IsTransitioning
            || loadingPresentation
            || restoringSavedRun)
        {
            return;
        }

        paused = false;

        ResetTouchControls();

        if (body)
            body.simulated = false;

        if (pauseCanvas != null)
            pauseCanvas.gameObject.SetActive(false);
    }

    // Mo cai dat
    void OpenPauseSettings()
    {
        if (!CanUsePauseMenu()) return;

        settingsReturn = MenuPage.Pause;
        menuPage = MenuPage.Settings;

        pauseCanvas.gameObject.SetActive(false);
    }

    // Choi lai man hien tai
    void RestartPausedStage()
    {
        if (!CanUsePauseMenu()) return;

        StartMap(stage);

        if (IsTransitioning)
            pauseCanvas.gameObject.SetActive(false);
    }

    // Luu game va quay ve menu chinh
    void SaveAndReturnHome()
    {
        if (!CanUsePauseMenu()) return;

        ReturnHome();

        FlushPreferences();

        pauseCanvas.gameObject.SetActive(false);
    }

    // Cap nhat trang thai Canvas
    void UpdatePauseCanvas()
    {
        bool show = CanUsePauseMenu();

        if (pauseCanvas == null)
        {
            if (!show) return;

            CreatePauseCanvas();
        }

        bool wasVisible =
            pauseCanvas.gameObject.activeSelf;

        pauseCanvas.gameObject.SetActive(show);

        if (!show) return;

        // Can chinh theo do phan giai va Safe Area
        Rect frame = GuiFrame();

        float sw = Mathf.Max(1f, Screen.width);
        float sh = Mathf.Max(1f, Screen.height);

        Vector2 anchor = new Vector2(
            frame.center.x / sw,
            1f - frame.center.y / sh
        );

        pauseFrame.anchorMin =
            pauseFrame.anchorMax = anchor;

        pauseFrame.anchoredPosition =
            Vector2.zero;

        float canvasScale = Mathf.Min(
            sw / 1280f,
            sh / 720f
        );

        float safeScale =
            frame.width / 1280f / canvasScale;

        pauseFrame.localScale = new Vector3(
            safeScale,
            safeScale,
            1
        );

        // Cap nhat thong tin trong game
        pauseDetail.text =
            CurrentMap.Name + "  •  "
            + SelectedHero.Name;

        pauseStats.text =
            "Máu " + hp + "/" + SelectedHero.Health
            + "  •  Tinh thể "
            + CollectedGems() + "/" + mainGemCount
            + "  •  Điểm " + score;

        if (!wasVisible && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(
                pauseContinueButton.gameObject
            );
        }
    }

    void OnDestroy()
    {
        if (pauseCanvas != null)
            Destroy(pauseCanvas.gameObject);
    }
}
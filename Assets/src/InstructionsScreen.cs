using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls overlay: a small screen shown when the scene begins explaining
/// how to move, shoot and use the echo ability. Gameplay stays paused until
/// the player presses a key (Escape is left to the pause menu). Dismissal
/// resumes normal time.
/// </summary>
public class InstructionsScreen : MonoBehaviour
{
    public const float PANEL_ALPHA = 0.9f;

    private GameObject _panel;

    private void Awake()
    {
        // Freeze gameplay while the instructions are up (same mechanism as
        // the pause menu); the screen reads input directly, which is
        // unaffected by timeScale.
        if (Application.isPlaying) Time.timeScale = 0f;
    }

    private void Start()
    {
        Show();                                    // edit-mode tests call Show() themselves
    }

    private void Update()
    {
        // Any key dismisses; Escape is skipped because it toggles the pause menu.
        if (Input.anyKeyDown && !Input.GetKeyDown(KeyCode.Escape))
            dismiss();
    }

    /// <summary>Closes the screen and resumes gameplay (public for tests).</summary>
    public void dismiss()
    {
        if (Application.isPlaying && Time.timeScale == 0f)
        {
            PauseMenu pauseMenu = FindObjectOfType<PauseMenu>();
            if (pauseMenu == null || !pauseMenu.IsPaused)
                Time.timeScale = 1f;                    // leave the pause menu in charge of time otherwise
        }
        if (Application.isPlaying) Destroy(gameObject);
        else DestroyImmediate(gameObject);
    }

    /// <summary>Builds the centered panel: dark box + control explanations.
    /// Public because Awake/Start do not run in edit-mode tests.</summary>
    public void Show()
    {
        if (_panel != null) return;                // idempotent: never build twice
        buildUI();
    }

    /// <summary>Builds the centered panel: dark box + control explanations.</summary>
    private void buildUI()
    {
        GameObject canvasObj = new GameObject("InstructionsCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObj.transform.SetParent(transform, false);
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;                  // on top of HUD and pause menu

        _panel = new GameObject("InstructionsPanel",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        _panel.transform.SetParent(canvasObj.transform, false);

        Image background = _panel.GetComponent<Image>();
        background.color = new Color(0f, 0f, 0.1f, PANEL_ALPHA);

        RectTransform panelRect = _panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(640f, 420f);

        GameObject textObj = new GameObject("InstructionsText",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObj.transform.SetParent(_panel.transform, false);

        Text text = textObj.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 20;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text =
            "CONTROLS\n" +
            "Move: WASD / Arrow Keys\n" +
            "Shoot: Space or Left Mouse (Tab toggles auto-fire)\n" +
            "Pause: Escape\n" +
            "\n" +
            "ECHO ABILITY\n" +
            "Hold Shift or Right Mouse: record your movement (max 3 s)\n" +
            "Press E or quick right-click: deploy a cyan ghost echo\n" +
            "The echo replays your path, fires with you, collects drops\n" +
            "and absorbs one enemy bullet as a decoy. 15 s cooldown.\n" +
            "\n" +
            "Press any key to start";

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(16f, 16f);
        textRect.offsetMax = new Vector2(-16f, -16f);
    }
}

using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [Header("Health bar — US-011")]
    public Image healthBarFill;
    public Text healthText;

    [Header("Money display")]
    public Text moneyText;

    [Header("Score display (current run)")]
    public Text scoreText;

    [Header("Chain counter (consecutive kills)")]
    public Text chainText;

    [Header("Echo status — US-025 (cooldown), US-014 (recording countdown), US-016 (stored indicator)")]
    public Text echoStatusText;                // auto-created on the HUD canvas when not assigned

    private EchoRecorder _echoRecorder;        // found lazily: Game.Start wires it at runtime

    [Header("Red flash — US-009")]
    public Image flashOverlay;                 // full-screen Image, stretch to canvas
    public const float FLASH_DURATION = 1f;    // exactly 1 second, matches i-frames
    public float flashMaxAlpha = 0.45f;         // noticeable but non-blinding

    [Header("Wave display")]
    public Text waveText;                      // auto-found ("Wave Text" under this canvas) when not assigned

    [Header("Boss announcement (US-Boss)")]
    public Text announcementText;              // optional canvas Text for boss warnings
    public WaveManager waveManager;            // optional; supplies boss announcements
    public float announcementDuration = 3f;

    [Header("Boss announcement sound")]
    public AudioClip bossAnnouncementSound;    // played only for boss warnings, not other announcements
    [Range(0f, 1f)]
    public float bossAnnouncementVolume = 0.8f;
    private AudioSource announcementAudioSource;

    private float flashTimer;
    private float announcementTimer;

    private void Start()
    {
        if (flashOverlay != null)
        {
            StretchFlashOverlayToScreen();
            SetFlashAlpha(0f);
        }

        // US-025: create the echo status text when the scene does not wire one.
        if (echoStatusText == null) echoStatusText = createEchoStatusText();

        // The scene does not wire a WaveManager; it is added at runtime by
        // EnemySpawner.Awake, so it exists by the time Start runs.
        if (waveManager == null) waveManager = FindObjectOfType<WaveManager>();

        // Wave display: the scene wires "Wave Text"; fall back to finding it by name.
        if (waveText == null)
        {
            Transform found = transform.Find("Wave Text");
            if (found != null) waveText = found.GetComponent<Text>();
        }
        UpdateWave();

        // AudioSource for the boss announcement; same found-or-add pattern as Player.
        announcementAudioSource = GetComponent<AudioSource>();
        if (announcementAudioSource == null)
        {
            announcementAudioSource = gameObject.AddComponent<AudioSource>();
        }
        announcementAudioSource.playOnAwake = false;

        // US-Boss: subscribe to boss announcements if a WaveManager was assigned
        if (waveManager != null)
        {
            waveManager.BossAnnounced += onBossAnnounced;
            waveManager.PerfectWaveCompleted += showPerfectWaveBonus;
        }
    }

    /// <summary>Boss warnings play the announcement sound plus the on-screen text.</summary>
    private void onBossAnnounced(string message)
    {
        if (bossAnnouncementSound != null && announcementAudioSource != null)
        {
            announcementAudioSource.PlayOneShot(bossAnnouncementSound, bossAnnouncementVolume);
        }
        showAnnouncement(message);
    }

    private void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;                         // frame-rate independent
            float t = Mathf.Clamp01(flashTimer / FLASH_DURATION); // fade out over 1 s
            SetFlashAlpha(flashMaxAlpha * t);
            if (flashTimer <= 0f) SetFlashAlpha(0f);
        }

        // US-Boss: hide the boss announcement when its timer runs out
        if (announcementTimer > 0f)
        {
            announcementTimer -= Time.deltaTime;                  // frame-rate independent
            if (announcementTimer <= 0f && announcementText != null)
                announcementText.gameObject.SetActive(false);
        }
        
        // Keep money display updated in real-time
        UpdateMoney();

        // Keep score display updated in real-time
        UpdateScore();

        // Keep chain counter updated in real-time
        UpdateChain();

        // Keep wave display updated in real-time
        UpdateWave();

        // US-025: echo status every frame (well above the 10 Hz requirement).
        if (_echoRecorder == null) _echoRecorder = FindObjectOfType<EchoRecorder>();
        if (echoStatusText != null)
            echoStatusText.text = GetEchoStatusText(_echoRecorder);
    }

    /// <summary>
    /// US-025 status line: recording countdown ("REC x.xs"), cooldown
    /// ("Echo: X.Xs"), ready ("Echo: READY") or no recording stored.
    /// </summary>
    public static string GetEchoStatusText(EchoRecorder recorder)
    {
        if (recorder == null) return "";
        if (recorder.IsRecording)
            return "REC " + recorder.RecordingRemaining.ToString("0.0") + "s";   // US-014 countdown
        if (!recorder.CanDeploy)
            return "Echo: " + recorder.CooldownRemaining.ToString("0.0") + "s"; // US-025 cooldown
        if (recorder.HasStoredRecording)
            return "Echo: READY";                                               // US-016 stored + ready
        return "Echo: NO RECORDING";
    }

    private Text createEchoStatusText()
    {
        GameObject textObj = new GameObject("EchoStatusText",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObj.transform.SetParent(transform, false);

        Text text = textObj.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.color = Color.cyan;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(10f, -130f);
        rect.sizeDelta = new Vector2(300f, 30f);
        return text;
    }

    /// <summary>US-011: real-time health bar + current/max values + color gradient.</summary>
    public void updateHealth(int current, int max)
    {
        float ratio = Mathf.Clamp01((float)current / max);

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = ratio;
            healthBarFill.color = getHealthColor(ratio);
        }
        if (healthText != null)
            healthText.text = current + " / " + max;
        
        UpdateMoney();
    }

    /// <summary>Update money display from ProgressManager.</summary>
    public void UpdateMoney()
    {
        ProgressManager progressManager = ProgressManager.Instance;
        if (progressManager != null && moneyText != null)
        {
            moneyText.text = "Money: " + progressManager.Money;
        }
    }

    /// <summary>Update the current run's score display from ProgressManager.</summary>
    public void UpdateScore()
    {
        ProgressManager progressManager = ProgressManager.Instance;
        if (progressManager != null && scoreText != null)
        {
            scoreText.text = "Score: " + progressManager.Score;
        }
    }

    /// <summary>
    /// Show the chain counter while a kill chain is active (2+ consecutive
    /// kills within the chain window); hide it otherwise.
    /// </summary>
    public void UpdateChain()
    {
        if (chainText == null) return;
        ProgressManager progressManager = ProgressManager.Instance;
        int chain = progressManager != null ? progressManager.CurrentChain : 0;
        if (chain >= 2)
        {
            chainText.text = "Chain x" + chain;
            chainText.gameObject.SetActive(true);
        }
        else
        {
            chainText.gameObject.SetActive(false);
        }
    }

    /// <summary>Gradient: green (100%) -> yellow (50%) -> red (25% and below).</summary>
    public Color getHealthColor(float ratio)
    {
        if (ratio > 0.75f) return Color.Lerp(new Color(1f, 0.92f, 0.23f), Color.green,  // yellow -> green
                                            Mathf.InverseLerp(0.75f, 1f, ratio));
        if (ratio > 0.5f) return Color.Lerp(new Color(1f, 0.25f, 0.1f),               // red -> yellow
                                            new Color(1f, 0.92f, 0.23f),
                                            Mathf.InverseLerp(0.5f, 0.75f, ratio));
        return new Color(1f, 0.25f, 0.1f);                                             // red at <= 25%
    }

    /// <summary>US-009: screen flashes red for exactly 1 second.</summary>
    public void triggerRedFlash()
    {
        if (flashOverlay != null) StretchFlashOverlayToScreen();
        flashTimer = FLASH_DURATION;
        SetFlashAlpha(flashMaxAlpha);
    }

    /// <summary>
    /// Stretches the flash overlay to fill its whole canvas (anchors at the
    /// four corners, zero offsets), so the flash covers the entire screen at
    /// any resolution or aspect ratio regardless of how the scene wired it.
    /// </summary>
    private void StretchFlashOverlayToScreen()
    {
        RectTransform rect = flashOverlay.transform as RectTransform;
        if (rect == null) return;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    /// <summary>
    /// Show the wave currently in progress. The WaveManager starts at 0 and
    /// advances to 1 after the first wave period, so wave 0 is shown as 1.
    /// </summary>
    public void UpdateWave()
    {
        if (waveText == null || waveManager == null) return;
        int wave = Mathf.Max(1, waveManager.currentWave);
        waveText.text = "Wave " + wave;
    }

    /// <summary>US-Boss: show the special boss announcement text on screen.</summary>
    public void showAnnouncement(string message)
    {
        if (announcementText == null) return;
        announcementText.text = message;
        announcementText.gameObject.SetActive(true);
        announcementTimer = announcementDuration;
    }

    /// <summary>Announce the perfect-wave bonus when a damage-free wave completes.</summary>
    public void showPerfectWaveBonus(int bonusPoints)
    {
        showAnnouncement("PERFECT WAVE! +50% BONUS: +" + bonusPoints + " points");
        UpdateScore(); // bonus already added to the score; refresh immediately
    }

    private void SetFlashAlpha(float a)
    {
        if (flashOverlay == null) return;
        Color c = flashOverlay.color;
        c.r = 1f; c.g = 0f; c.b = 0f;
        c.a = a;
        flashOverlay.color = c;
        flashOverlay.raycastTarget = false;
    }
}
using UnityEngine;

/// <summary>
/// Temporal Echo System recorder (GDD 4.3).
/// Hold Shift or the right mouse button to record the player's movement
/// (max 3.0 s), press E (or quick-right-click) to deploy an Echo that
/// replays the stored path. One recording is stored; a new one overwrites
/// the old. Deployment starts the cooldown (15.0 s base).
/// </summary>
public class EchoRecorder : MonoBehaviour
{
    public const float MAX_RECORD_DURATION = 3f;   // GDD: 3.0 sec (upgradable to 6.0)
    public const float DEPLOY_COOLDOWN = 15f;      // GDD: 15.0 sec (upgradable to 5.0)
    /// <summary>US-018: a right-mouse hold shorter than this is a deploy click, not a recording.</summary>
    public const float RMB_CLICK_SECONDS = 0.25f;

    [Header("Wiring (set by Game)")]
    public Player player;
    public Game game;
    public GameObject bulletPrefab;
    public float damageMultiplier = 1f;            // GDD: 1.0x (upgradable to 2.0x)

    private EchoRecording _stored;                 // one storage slot
    private EchoRecording _current;                // recording in progress
    private float _recordTime;
    private float _cooldownRemaining;
    private bool _recordWasHeld;

    // US-015: time-distortion shimmer on the player ship during recording.
    private SpriteRenderer _playerRenderer;
    private bool _shimmering;
    private Color _originalColor;

    public bool IsRecording { get; private set; }
    public bool HasStoredRecording => _stored != null;
    public EchoRecording StoredRecording => _stored;
    public bool CanDeploy => _cooldownRemaining <= 0f;
    public float CooldownRemaining => _cooldownRemaining;
    /// <summary>US-014: countdown of the remaining recording time.</summary>
    public float RecordingRemaining => IsRecording ? Mathf.Max(0f, MAX_RECORD_DURATION - _recordTime) : 0f;

    /// <summary>
    /// Advances recording and cooldown by deltaTime (frame-rate independent;
    /// all timing is measured in seconds, not frames).
    /// </summary>
    public void Tick(float deltaTime, Vector2 playerPosition, bool recordHeld)
    {
        TickCooldown(deltaTime);

        if (!IsRecording && recordHeld && !_recordWasHeld)
            StartRecording();                      // rising edge of Shift

        if (IsRecording)
        {
            if (!recordHeld)
            {
                StopRecording();
            }
            else
            {
                _recordTime = Mathf.Min(MAX_RECORD_DURATION, _recordTime + deltaTime);
                _current.AddSample(_recordTime, playerPosition);
                if (_recordTime >= MAX_RECORD_DURATION)
                    StopRecording();               // auto-stop at the 3.0 s cap
            }
        }

        _recordWasHeld = recordHeld;
    }

    /// <summary>US-022: advances the deployment cooldown by unscaled seconds.</summary>
    public void TickCooldown(float deltaTime)
    {
        if (_cooldownRemaining > 0f)
            _cooldownRemaining = Mathf.Max(0f, _cooldownRemaining - deltaTime);
    }

    private void StartRecording()
    {
        _current = new EchoRecording();
        _recordTime = 0f;
        IsRecording = true;
    }

    private void StopRecording()
    {
        IsRecording = false;
        if (_current != null && _current.SampleCount > 0)
            _stored = _current;                    // one slot: overwrites the old recording
        _current = null;
    }

    /// <summary>Spawns an Echo that replays the stored recording (US-018: press E or quick-right-click).</summary>
    public Echo Deploy()
    {
        if (!HasStoredRecording)
        {
            Debug.Log("[Echo] Deploy blocked: no recording stored. Hold Shift or RMB to record first.");
            return null;
        }
        if (!CanDeploy)
        {
            Debug.Log("[Echo] Deploy blocked: on cooldown, " + _cooldownRemaining.ToString("0.0") + "s remaining.");
            return null;
        }

        Echo echo = new GameObject("Echo").AddComponent<Echo>();
        echo.recording = _stored;
        echo.player = player;
        echo.game = game;
        echo.bulletPrefab = bulletPrefab;
        echo.damageMultiplier = damageMultiplier;
        // US-018: the echo spawns at the player's exact position; the recorded
        // path is replayed relative to that deploy point (US-020 keeps the
        // recorded shape, timing, speed and direction).
        echo.position = player != null ? player.position : _stored.Evaluate(0f);
        echo.setupVisuals();                       // US-019: visuals exist immediately (Start is not called in edit mode)

        if (game != null) game.echoes.Add(echo);

        _cooldownRemaining = DEPLOY_COOLDOWN;
        Debug.Log("[Echo] Deployed. Cooldown started: " + DEPLOY_COOLDOWN + "s.");
        return echo;
    }

    private void Update()
    {
        if (player == null) return;                // tests drive Tick() directly

        bool paused = game != null && game.pauseMenu != null && game.pauseMenu.IsPaused;
        if (paused)
        {
            // US-022: the cooldown keeps running during the pause menu, so it
            // must advance with unscaled time (Time.timeScale is 0 while paused).
            TickCooldown(Time.unscaledDeltaTime);
            return;
        }

        // US-013: Shift (either) or the right mouse button (hold) records.
        bool recordHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)
                          || Input.GetMouseButton(1);

        // US-018: a quick right-mouse click deploys the stored echo; the
        // click-length micro-recording is discarded instead of stored.
        if (IsRecording && Input.GetMouseButtonUp(1) && _recordTime < RMB_CLICK_SECONDS)
        {
            IsRecording = false;
            _current = null;
            updateShimmer();
            if (CanDeploy) Deploy();
            return;
        }

        Tick(Time.deltaTime, player.position, recordHeld);

        if (Input.GetKeyDown(KeyCode.E) && CanDeploy)
            Deploy();

        updateShimmer();
    }

    /// <summary>US-015: pulse the player ship between its color and cyan while recording.</summary>
    private void updateShimmer()
    {
        if (_playerRenderer == null && player != null)
            _playerRenderer = player.GetComponent<SpriteRenderer>();

        if (IsRecording)
        {
            if (_playerRenderer == null) return;
            if (!_shimmering)
            {
                _shimmering = true;
                _originalColor = _playerRenderer.color;
            }
            float pulse = (Mathf.Sin(Time.time * 12f) + 1f) * 0.5f;
            _playerRenderer.color = Color.Lerp(_originalColor, new Color(0f, 1f, 1f),
                                               0.35f + 0.35f * pulse);
        }
        else if (_shimmering)
        {
            // US-015: the indicator disappears immediately when recording stops.
            _shimmering = false;
            if (_playerRenderer != null) _playerRenderer.color = _originalColor;
        }
    }
}

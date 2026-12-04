using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Deployed temporal echo (GDD 4.3): replays the recorded path with 100%
/// accuracy (relative to its deploy position), fires in sync with the
/// player's shots with a damage multiplier, auto-collects drops within 32
/// units, and acts as a decoy that absorbs enemy bullet hits. Visual:
/// semi-transparent cyan ghost ship (60% opacity) with a trailing light.
/// </summary>
public class Echo : GameObjectBase
{
    public const float COLLECTION_RANGE = 32f;     // GDD: auto-collect drops within 32 units
    public const float ECHO_VISUAL_OPACITY = 0.6f; // GDD: 60% opacity cyan ghost
    /// <summary>US-024: fallback hit radius when the echo/bullet has no colliders.
    /// Small on purpose: a big radius registers hits from bullets that visibly miss.</summary>
    public const float DECOY_HIT_RADIUS = 1f;

    [Header("Wiring (set by EchoRecorder.Deploy)")]
    public EchoRecording recording;
    public Player player;
    public Game game;
    public GameObject bulletPrefab;
    public float damageMultiplier = 1f;            // GDD: 1.0x (upgradable to 2.0x)

    [Header("Decoy")]
    public int decoyHits = 1;                      // GDD: absorbs 1 hit (more with Echo Shield)

    private float _playTime;
    private bool _offsetCaptured;
    private Vector2 _pathOffset;
    private bool _playerHooked;

    public bool playbackFinished { get; private set; }

    private void Start()
    {
        setupVisuals();
    }

    /// <summary>US-019: semi-transparent cyan ghost ship with a trailing light effect.
    /// Public because EchoRecorder.Deploy wires the echo after AddComponent and
    /// edit-mode tests never run Start().</summary>
    public void setupVisuals()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null && player != null)
        {
            SpriteRenderer playerRenderer = player.GetComponent<SpriteRenderer>();
            if (playerRenderer != null && playerRenderer.sprite != null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = playerRenderer.sprite;   // same ship shape...

                // Match the player's size and render context so the ghost is
                // actually visible (the player ship is scaled up in the scene
                // and the starfield background shares the default sorting).
                transform.localScale = player.transform.localScale;
                spriteRenderer.sortingLayerID = playerRenderer.sortingLayerID;
                spriteRenderer.sortingOrder = playerRenderer.sortingOrder;
            }
        }

        // US-024: without a collider every enemy bullet in the distance
        // fallback range would kill the echo, including visible misses —
        // so mirror the player ship's collider (the echo already copies
        // the player's scale, which keeps the world size identical).
        if (GetComponent<Collider2D>() == null && player != null)
            copyPlayerCollider();
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(0f, 1f, 1f, ECHO_VISUAL_OPACITY); // ...tinted player-cyan

        if (GetComponent<TrailRenderer>() == null)
        {
            TrailRenderer trail = gameObject.AddComponent<TrailRenderer>();
            trail.time = 0.3f;
            trail.startWidth = 0.4f;
            trail.endWidth = 0f;
            // Reuse the sprite material when possible; Shader.Find can return
            // null depending on the render pipeline.
            Shader spriteShader = Shader.Find("Sprites/Default");
            trail.material = spriteRenderer != null ? spriteRenderer.sharedMaterial
                            : (spriteShader != null ? new Material(spriteShader) : null);
            trail.startColor = new Color(0f, 1f, 1f, ECHO_VISUAL_OPACITY);
            trail.endColor = new Color(0f, 1f, 1f, 0f);
        }
    }

    /// <summary>Mirrors the player ship's 2D collider shape so decoy hits
    /// register only where the ghost actually is.</summary>
    private void copyPlayerCollider()
    {
        BoxCollider2D playerBox = player.GetComponent<BoxCollider2D>();
        if (playerBox != null)
        {
            BoxCollider2D box = gameObject.AddComponent<BoxCollider2D>();
            box.size = playerBox.size;
            box.offset = playerBox.offset;
            box.isTrigger = playerBox.isTrigger;
            return;
        }

        CircleCollider2D playerCircle = player.GetComponent<CircleCollider2D>();
        if (playerCircle != null)
        {
            CircleCollider2D circle = gameObject.AddComponent<CircleCollider2D>();
            circle.radius = playerCircle.radius;
            circle.offset = playerCircle.offset;
            circle.isTrigger = playerCircle.isTrigger;
            return;
        }

        Collider2D playerAny = player.GetComponent<Collider2D>();
        if (playerAny != null)
        {
            // Any other shape: match its world footprint with a box of the
            // same size, centered the same way.
            Bounds bounds = playerAny.bounds;
            BoxCollider2D box = gameObject.AddComponent<BoxCollider2D>();
            box.size = transform.InverseTransformVector(
                new Vector2(bounds.extents.x * 2f, bounds.extents.y * 2f));
            box.offset = transform.InverseTransformPoint(bounds.center);
        }
    }

    /// <summary>True while a decoy charge is available; consumes it otherwise.</summary>
    public bool TryAbsorbHit()
    {
        if (decoyHits <= 0) return false;
        decoyHits--;
        return true;
    }

    public override void CustomUpdate(float deltaTime)
    {
        if (recording == null) return;
        hookPlayerFired();

        if (!playbackFinished)
        {
            // Movement: replay the recorded path with 100% accuracy (US-020),
            // offset by the deploy position (US-018: spawns at the player).
            _playTime += deltaTime;
            if (!_offsetCaptured)
            {
                _pathOffset = position - recording.Evaluate(0f);
                _offsetCaptured = true;
            }
            position = recording.Evaluate(_playTime) + _pathOffset;
            if (_playTime >= recording.Duration)
            {
                playbackFinished = true;           // rest at the final recorded position
                Debug.Log("[Echo] Playback finished; echo expires.");
                // The ghost's job is done — remove it so copies do not pile up
                // (edit mode keeps it alive so tests can inspect the state).
                if (Application.isPlaying) Destroy(gameObject);
            }
        }

        // Decoy and collection stay active after playback ends.
        CollectDrops();
    }

    private void hookPlayerFired()
    {
        if (_playerHooked || player == null) return;
        player.Fired += onPlayerFired;
        _playerHooked = true;
    }

    private void OnDestroy()
    {
        if (_playerHooked && player != null)
            player.Fired -= onPlayerFired;
    }

    /// <summary>US-021: frame-perfect sync — every player shot is answered on the same frame.</summary>
    private void onPlayerFired()
    {
        if (game == null || bulletPrefab == null || player == null || !player.isAlive()) return;
        Fire();
    }

    private void Fire()
    {
        Bullet newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity)
            .GetComponent<Bullet>();
        if (newBullet == null) return;

        int baseDamage = 1;
        ProgressManager progressManager = ProgressManager.Instance;
        if (progressManager != null)
            baseDamage = progressManager.GetActualBaseDamage();

        newBullet.damage = Mathf.RoundToInt(baseDamage * damageMultiplier);
        newBullet.owner = Bullet.Owner.Player;
        game.bullets.Add(newBullet);
    }

    private void CollectDrops()
    {
        if (game == null || player == null) return;

        // US-023: collect drops tracked in the game list and any live in the
        // scene (dropped powerups are never registered on the game list).
        HashSet<Powerup> processed = new HashSet<Powerup>();
        collectPowerups(game.powerups, processed);
        collectPowerups(FindObjectsOfType<Powerup>(), processed);
        collectMoney();
    }

    private void collectPowerups(List<Powerup> drops, HashSet<Powerup> processed)
    {
        for (int i = drops.Count - 1; i >= 0; i--)
        {
            Powerup powerup = drops[i];
            if (powerup == null || !processed.Add(powerup)) continue;
            if (tryCollect(powerup)) drops.RemoveAt(i);
        }
    }

    private void collectPowerups(Powerup[] drops, HashSet<Powerup> processed)
    {
        foreach (Powerup powerup in drops)
        {
            if (powerup == null || !processed.Add(powerup)) continue;
            tryCollect(powerup);
        }
    }

    private bool tryCollect(Powerup powerup)
    {
        if (Vector2.Distance(powerup.position, position) > COLLECTION_RANGE) return false;

        powerup.ApplyPowerup(player);                          // added to the player's effects
        if (Application.isPlaying) Destroy(powerup.gameObject); // drop disappears
        return true;
    }

    private void collectMoney()
    {
        foreach (Money money in FindObjectsOfType<Money>())
        {
            if (money == null) continue;
            if (Vector2.Distance(money.position, position) > COLLECTION_RANGE) continue;
            player.PlayCoinSound();                            // collected through the echo, credited to the player
            money.Collect();                                   // adds to the player's money + visual feedback
        }
    }
}

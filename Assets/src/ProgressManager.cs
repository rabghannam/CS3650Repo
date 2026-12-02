using UnityEngine;

/// <summary>
/// Manages persistent player progression data (money, upgrade levels) between runs.
/// Singleton that persists across scenes using DontDestroyOnLoad.
/// Uses PlayerPrefs for persistence.
/// </summary>
public class ProgressManager : MonoBehaviour
{
    // Player currency
    private const string MONEY_KEY = "Progress_Money";
    private int _money = 0;

    // Run score (current run only): deliberately NOT persisted to PlayerPrefs.
    // Per GDD/MDD, score exists only while playing and resets on death.
    private int _score = 0;

    // Perfect-wave bonus tracking (per wave, runtime only): points earned from
    // asteroid destruction during the current wave, and whether any damage was
    // taken. A wave with zero damage pays a +50% bonus on its asteroid points.
    private const int PERFECT_WAVE_BONUS_PERCENT = 50;
    private int _waveAsteroidScore = 0;
    private bool _waveDamageTaken = false;

    // Chain-kill bonus (runtime only): killing asteroids in rapid succession
    // (within CHAIN_WINDOW_SECONDS of the previous kill) builds a chain and
    // awards a bonus that scales with the chain length.
    public const float CHAIN_WINDOW_SECONDS = 2f;
    public const int CHAIN_BONUS_BASE = 10;
    private int _chain = 0;
    private float _lastKillTime = 0f;
    private bool _hasLastKill = false;

    // Upgrade levels - keys match GDD upgrade names
    private const string MAX_HEALTH_LEVEL_KEY = "Progress_MaxHealthLevel";
    private int _maxHealthLevel = 0;

    private const string FIRE_RATE_LEVEL_KEY = "Progress_FireRateLevel";
    private int _fireRateLevel = 0;

    private const string BASE_DAMAGE_LEVEL_KEY = "Progress_BaseDamageLevel";
    private int _baseDamageLevel = 0;

    // Singleton instance
    private static ProgressManager _instance;

    public static ProgressManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<ProgressManager>();
            }

            if (_instance == null)
            {
                GameObject obj = new GameObject("ProgressManager");
                _instance = obj.AddComponent<ProgressManager>();
            }

            return _instance;
        }
    }

    private void Awake()
    {
        // Singleton pattern
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        LoadProgress();
    }

    private void OnApplicationQuit()
    {
        // Reset progress when game is closed
        ResetProgress();
    }

    /// <summary>Load progression data from PlayerPrefs.</summary>
    public void LoadProgress()
    {
        _money = PlayerPrefs.GetInt(MONEY_KEY, 0);
        _maxHealthLevel = PlayerPrefs.GetInt(MAX_HEALTH_LEVEL_KEY, 0);
        _fireRateLevel = PlayerPrefs.GetInt(FIRE_RATE_LEVEL_KEY, 0);
        _baseDamageLevel = PlayerPrefs.GetInt(BASE_DAMAGE_LEVEL_KEY, 0);
        _score = 0; // score is per-run only; a fresh load starts at zero
        _waveAsteroidScore = 0;
        _waveDamageTaken = false;
        ResetChain();
    }

    /// <summary>Save progression data to PlayerPrefs.</summary>
    public void SaveProgress()
    {
        PlayerPrefs.SetInt(MONEY_KEY, _money);
        PlayerPrefs.SetInt(MAX_HEALTH_LEVEL_KEY, _maxHealthLevel);
        PlayerPrefs.SetInt(FIRE_RATE_LEVEL_KEY, _fireRateLevel);
        PlayerPrefs.SetInt(BASE_DAMAGE_LEVEL_KEY, _baseDamageLevel);
        PlayerPrefs.Save();
    }

    // Public properties
    public int Money
    {
        get => _money;
        set
        {
            _money = Mathf.Max(0, value);
            SaveProgress();
        }
    }

    public int MaxHealthLevel
    {
        get => _maxHealthLevel;
        set
        {
            _maxHealthLevel = Mathf.Clamp(value, 0, 5); // Max level 5 from GDD
            SaveProgress();
        }
    }

    public int FireRateLevel
    {
        get => _fireRateLevel;
        set
        {
            _fireRateLevel = Mathf.Clamp(value, 0, 5); // Max level 5 from GDD
            SaveProgress();
        }
    }

    public int BaseDamageLevel
    {
        get => _baseDamageLevel;
        set
        {
            _baseDamageLevel = Mathf.Clamp(value, 0, 20); // Max level 20 from GDD
            SaveProgress();
        }
    }

    /// <summary>Add money to player's balance.</summary>
    public void AddMoney(int amount)
    {
        Money += amount;
    }

    // Run score: runtime only, never saved to PlayerPrefs.
    public int Score
    {
        get => _score;
        private set { _score = Mathf.Max(0, value); }
    }

    /// <summary>Add points to the current run's score.</summary>
    public void AddScore(int amount)
    {
        Score += amount;
    }

    /// <summary>
    /// Add points earned from destroying an asteroid. Counts toward both the
    /// run score and the current wave's asteroid total (perfect-wave bonus base).
    /// </summary>
    public void AddAsteroidScore(int points)
    {
        Score += points;
        _waveAsteroidScore += points;
    }

    /// <summary>Record that the player took damage during the current wave (disqualifies the perfect-wave bonus).</summary>
    public void RegisterWaveDamage()
    {
        _waveDamageTaken = true;
    }

    /// <summary>
    /// Register an asteroid destroyed at the given game time. If it happened
    /// within the chain window of the previous kill, the chain increments and a
    /// bonus of 10 x (1 + chain/10) = 10 + chain points is awarded. The first
    /// kill of a chain starts the chain at 1 and awards no bonus.
    /// Returns the chain bonus awarded (0 if the chain was broken/started).
    /// </summary>
    public int RegisterAsteroidKill(float time)
    {
        if (_hasLastKill && time - _lastKillTime <= CHAIN_WINDOW_SECONDS)
        {
            _chain++;
            int bonus = CHAIN_BONUS_BASE + _chain; // 10 x (1 + chain/10)
            Score += bonus;
            _lastKillTime = time;
            return bonus;
        }
        _chain = 1;
        _hasLastKill = true;
        _lastKillTime = time;
        return 0;
    }

    /// <summary>Break the chain (wave ended or player died).</summary>
    public void ResetChain()
    {
        _chain = 0;
        _hasLastKill = false;
    }

    /// <summary>
    /// Current chain length for display: the chain counts only while kills keep
    /// arriving within the window, so an expired window reads as no chain.
    /// </summary>
    public int CurrentChain
    {
        get { return (_hasLastKill && Time.time - _lastKillTime <= CHAIN_WINDOW_SECONDS) ? _chain : 0; }
    }

    /// <summary>
    /// Close out the current wave at a wave boundary. If the player took zero
    /// damage and destroyed asteroids, award a +50% bonus on the wave's asteroid
    /// points. Returns the bonus awarded (0 if the wave was not perfect).
    /// Also resets the per-wave trackers for the next wave.
    /// </summary>
    public int CompleteWave()
    {
        int bonus = 0;
        if (!_waveDamageTaken && _waveAsteroidScore > 0)
        {
            bonus = _waveAsteroidScore * PERFECT_WAVE_BONUS_PERCENT / 100;
            Score += bonus;
        }
        _waveAsteroidScore = 0;
        _waveDamageTaken = false;
        ResetChain(); // chain counter resets on wave end
        return bonus;
    }

    /// <summary>Reset the run score (called at run start and on death).</summary>
    public void ResetScore()
    {
        Score = 0;
        _waveAsteroidScore = 0;
        _waveDamageTaken = false;
        ResetChain();
    }

    /// <summary>Check if player can afford an upgrade.</summary>
    public bool CanAfford(int cost)
    {
        return _money >= cost;
    }

    /// <summary>Get cost for next level of Max Health upgrade.</summary>
    public int GetMaxHealthCost()
    {
        // From GDD: Cost is 100 per level (100 * (level + 1)?)
        // Actually GDD says cost is 100 for the upgrade, max level 5
        // So it's a flat cost of 100 per level
        return 100;
    }

    /// <summary>Get cost for next level of Fire Rate upgrade.</summary>
    public int GetFireRateCost()
    {
        // From GDD: Cost is 150 per level
        return 150;
    }

    /// <summary>Get cost for next level of Base Damage upgrade.</summary>
    public int GetBaseDamageCost()
    {
        // From GDD: Cost is 200 per level
        return 200;
    }

    /// <summary>Get the actual max health value based on upgrade level.</summary>
    public int GetActualMaxHealth()
    {
        // Base health is 50, +10 per level
        return Player.BASE_HEALTH + (_maxHealthLevel * 10);
    }

    /// <summary>Get the actual fire rate value based on upgrade level.</summary>
    public float GetActualFireRate()
    {
        // Base fire rate is 5, +1 per level
        return Player.FIRE_RATE + _fireRateLevel;
    }

    /// <summary>Get the actual base damage value based on upgrade level.</summary>
    public int GetActualBaseDamage()
    {
        // Base damage is 1, +1 per level
        return 1 + _baseDamageLevel;
    }

    /// <summary>Reset all progression (for testing/development).</summary>
    public void ResetProgress()
    {
        _money = 0;
        _maxHealthLevel = 0;
        _fireRateLevel = 0;
        _baseDamageLevel = 0;
        _score = 0;
        _waveAsteroidScore = 0;
        _waveDamageTaken = false;
        ResetChain();
        SaveProgress();
    }
}

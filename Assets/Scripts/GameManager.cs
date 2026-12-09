using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// The class that holds how long a wave should be spawning and the number data
// @param duration: How long until all enemies are spawned
// @param regularEnemy, fastEnemy, heavyEnemy: enemy counts
[System.Serializable]
public class WaveData
{
  public float duration = 10f;
  public int regularEnemy = 5;
  public int fastEnemy = 2;
  public int heavyEnemy = 2;
}

// This class handles: Player health, Player currency, HUD updates, Wave management and spawning
// @note: A wave is tracked via enemiesLeft. It gets set in start wave and whenever an enemy dies it should call
//        EnemyDied() from here to decrease that number
public class GameManager : MonoBehaviour
{
  [SerializeField] private WinScreen winScreen;
  [SerializeField] private LoseScreen loseScreen;


  [Header("Base Game Attributes")]
  public float maxHealth = 50.0f;
  public int startingCurrency = 20;

  [Header("HUD References")]
  public HUD hud;

  [Header("Currency Increment")]
  public float interval = 1f;
  public int currencyIncrementAmount = 1;

  [Header("Enemy Prefabs")]
  public GameObject regularEnemyPrefab;
  public GameObject fastEnemyPrefab;
  public GameObject heavyEnemyPrefab;

  [Header("Wave Data")]
  public WaveData[] waves;

  [Header("Waypoints")]
  public Transform[] wayPoints;

  // For timescale stuff
  private readonly float[] SpeedOptions = { 1f, 2f, 3f };
  private int speedIndex = 0;

  private float currentHealth;
  private int currentCurrency;
  private int currentWave = 0;
  private int enemiesLeft = 0;
  private Coroutine currencyRoutine;

  void Start()
  {
    currentHealth = maxHealth;
    currentCurrency = startingCurrency;
    hud.SetCurrency(currentCurrency);
    hud.SetHealth(currentHealth, maxHealth);
    hud.SetWave(1, waves.Length);
    hud.startWaveButton.onClick.AddListener(StartWave);
    hud.speedButton.onClick.AddListener(UpdateSpeed);
  }

  void OnDestroy() {
    Time.timeScale = 1f; // This needs to be here because Time.timeScale persist through scenes
  }

  // ===== HEALTH =====

  // Subtracts value from current health, clamps it to zero then checks for game over state
  // @param value: the amount to subtract from currentHealth
  public void TakeDamage(float value)
  {
    currentHealth = currentHealth - value < 0 ? 0 : currentHealth - value;
    hud.SetHealth(currentHealth, maxHealth);

    if (currentHealth <= 0)
    {
      GameOver();
    }
  }

  // ===== CURRENCY =====

  // The coroutine that will add currency every second
  IEnumerator IncrementCurrency()
  {
    var wait = new WaitForSeconds(interval);
    while (true)
    {
      UpdateCurrency(currencyIncrementAmount);
      yield return wait;
    }
  }

  // Updates currency and then the HUD
  // @param value: The amount to change currentCurrency by, Can be + for adding or - for subtracting
  void UpdateCurrency(int value)
  {
    currentCurrency += value;
    hud.SetCurrency(currentCurrency);
  }

  // Checks if cost can be subtracted from currentCurrency
  // Returns bool determining if operation went through or not
  // @param cost: you know what this is
  public bool TrySpend(int cost)
  {
    if ((currentCurrency - cost) < 0)
    {
      return false;
    }

    UpdateCurrency(-cost);
    return true;
  }

  // ===== WAVE MANAGEMENT =====

  // This function does 3 things: Disable the start wave button, Get wave data, Start the spawning coroutines
  void StartWave()
  {
    if (currentWave >= waves.Length) return;

    hud.startWaveButton.interactable = false;

    WaveData wave = waves[currentWave];
    enemiesLeft = wave.fastEnemy + wave.regularEnemy + wave.heavyEnemy;

    currencyRoutine = StartCoroutine(IncrementCurrency());

    // Start all spawners at the same time
    StartCoroutine(SpawnGroup(regularEnemyPrefab, wave.regularEnemy, wave.duration));
    StartCoroutine(SpawnGroup(fastEnemyPrefab, wave.fastEnemy, wave.duration));
    StartCoroutine(SpawnGroup(heavyEnemyPrefab, wave.heavyEnemy, wave.duration));
  }

  // Increments currentWave, stops the currency generation and sets the start wave button to interactable again
  void StopWave()
  {
    currentWave++;
    StopCoroutine(currencyRoutine);

    if (currentWave >= waves.Length) {
      GameWin();
    } else {
      hud.SetWave(currentWave + 1, waves.Length);
      hud.startWaveButton.interactable = true;
    }
  }

  // ===== ENEMY SPAWNING / DYING

  IEnumerator SpawnGroup(GameObject prefab, int count, float duration)
  {
    if (count <= 0) yield break;

    float interval = duration / count;
    for (int i = 0; i < count; i++)
    {
      SpawnEnemy(prefab);
      yield return new WaitForSeconds(interval);
    }

  }

  void SpawnEnemy(GameObject prefab)
  {
    GameObject e = Instantiate(prefab, wayPoints[0].transform.position, Quaternion.identity);
    Enemy enemy = e.GetComponent<Enemy>();
    enemy.wayPoints = wayPoints;
  }

  public void EnemyDied(int currencyValue)
  {
    enemiesLeft--;
    UpdateCurrency(currencyValue);

    if (enemiesLeft == 0)
    {
      StopWave();
    }
  }

  // ===== TIME SCALE =====

  void UpdateSpeed() {
    speedIndex = (speedIndex + 1) % SpeedOptions.Length;
    Time.timeScale = SpeedOptions[speedIndex];
    hud.SetSpeedLabel(SpeedOptions[speedIndex]);
  }

  // ===== GAME STATES =====

  void GameOver()
  {
    loseScreen.Show();
  }

  void GameWin()
  {
    winScreen.Show();
  }

  void Pause()
  {
    // Pause logic here
  }

}

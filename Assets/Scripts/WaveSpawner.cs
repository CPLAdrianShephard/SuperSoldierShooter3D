using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Enemies & Spawn Points")]
    [SerializeField] private Health EnemyPrefab;
    [SerializeField] private Transform[] SpawnPoints;
    [Header("Waves")]
    [SerializeField] private int TotalWaves = 3;
    [SerializeField] private int BaseEnemiesPerWave = 3;
    [SerializeField] private int ExtraEnemiesPerWave = 2;
    [SerializeField] private float TimeBetweenWaves = 3.0f;
    [Header("Difficulty Scaling")]
    [SerializeField] private float HealthGrowthPerWave = 0.20f;
    [SerializeField] private float SpeedGrowthPerWave = 0.08f;
    [SerializeField] private float CooldownReductionPerWave = 0.06f;
    [Header("UI")]
    [SerializeField] private TMP_Text WaveText;
    [SerializeField] private GameObject VictoryPanel;
    [SerializeField] private GameEndUI EndUI;
    private int CurrentWave;
    private int AliveEnemies;
    private bool IsWaveActive;

    private void Start()
    {
        if (VictoryPanel != null)
        {
            VictoryPanel.SetActive(false);
        }

        StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves()
    {
        for (int wave = 1; wave <= TotalWaves; wave++)
        {
            CurrentWave = wave;
            UpdateWaveText($"WAVE {CurrentWave} / {TotalWaves}");

            int enemiesToSpawn = BaseEnemiesPerWave + (wave - 1) * ExtraEnemiesPerWave;
            float healthMult = 1f + (wave - 1) * HealthGrowthPerWave;
            float speedMult = 1f + (wave - 1) * SpeedGrowthPerWave;
            float cooldownMult = Mathf.Max(0.55f, 1f - (wave - 1) * CooldownReductionPerWave);

            AliveEnemies = enemiesToSpawn;
            IsWaveActive = true;

            for (int i = 0; i < enemiesToSpawn; i++)
            {
                SpawnSingleEnemy(healthMult, speedMult, cooldownMult);
                yield return new WaitForSeconds(0.35f);
            }

            while (AliveEnemies > 0)
            {
                yield return null;
            }

            IsWaveActive = false;

            if (wave < TotalWaves)
            {
                UpdateWaveText("CLEAR! NEXT WAVE...");
                yield return new WaitForSeconds(TimeBetweenWaves);
            }
        }

        UpdateWaveText("ARENA CLEARED");
        ShowVictoryScreen();
    }

    private void SpawnSingleEnemy(float healthMult, float speedMult, float cooldownMult)
    {
        if (EnemyPrefab == null || SpawnPoints == null || SpawnPoints.Length == 0)
        {
            AliveEnemies = Mathf.Max(0, AliveEnemies - 1);
            return;
        }

        Transform point = SpawnPoints[Random.Range(0, SpawnPoints.Length)];
        Health enemy = Instantiate(EnemyPrefab, point.position, point.rotation);
        enemy.ApplyWaveScaling(healthMult);

        SimpleEnemyAI ai = enemy.GetComponent<SimpleEnemyAI>();
        if (ai != null)
        {
            ai.ApplyWaveScaling(speedMult, cooldownMult);
        }

        enemy.OnDied += HandleEnemyDied;
    }

    private void HandleEnemyDied(Health enemy)
    {
        enemy.OnDied -= HandleEnemyDied;
        AliveEnemies = Mathf.Max(0, AliveEnemies - 1);
    }

    private void UpdateWaveText(string message)
    {
        if (WaveText != null)
        {
            WaveText.text = message;
        }
    }

    private void ShowVictoryScreen()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (EndUI != null)
        {
            EndUI.ShowVictory();
        }
        else if (VictoryPanel != null)
        {
            VictoryPanel.SetActive(true);
        }
    }
}
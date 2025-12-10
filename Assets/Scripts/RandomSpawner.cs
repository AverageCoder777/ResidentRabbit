using System.Collections;
using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Tooltip("Prefab of the object to spawn (e.g., player or enemy)")]
    public GameObject spawnPrefab; // Префаб объекта для спавна (игрок или другой объект)

    [Tooltip("Array of spawn points where objects can appear")]
    public Transform[] spawnPoints; // Массив точек спавна

    [Tooltip("Spawn rate: number of spawns per second")]
    public float spawnRatePerSecond = 1f; // Скорость спавна: количество спавнов в секунду

    [Tooltip("If true, use per minute instead of per second")]
    public bool usePerMinute = false; // Использовать спавн в минуту вместо секунды

    [Header("Advanced Settings")]
    [Tooltip("Maximum number of spawns (0 for unlimited)")]
    public int maxSpawns = 0; // Максимальное количество спавнов (0 - без ограничений)

    private int currentSpawnCount = 0; // Текущее количество заспавленных объектов
    private float spawnInterval; // Интервал между спавнами

    void Start()
    {
        if (spawnPrefab == null)
        {
            Debug.LogError("Spawn Prefab is not assigned!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points assigned!");
            return;
        }

        // Рассчитываем интервал спавна
        if (usePerMinute)
        {
            spawnInterval = 60f / spawnRatePerSecond; // Переводим в секунды (если per minute)
        }
        else
        {
            spawnInterval = 1f / spawnRatePerSecond; // Интервал в секундах для per second
        }

        // Запускаем корутину спавна
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            // Проверяем лимит спавнов
            if (maxSpawns > 0 && currentSpawnCount >= maxSpawns)
            {
                yield break; // Останавливаем, если достигнут лимит
            }

            // Выбираем случайную точку спавна
            int randomIndex = Random.Range(0, spawnPoints.Length);
            Transform spawnPoint = spawnPoints[randomIndex];

            // Спавним объект
            Instantiate(spawnPrefab, spawnPoint.position, spawnPoint.rotation);

            currentSpawnCount++;

            // Ждем интервал
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
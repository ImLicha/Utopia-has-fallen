using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    [Header("Room Elements")]
    [SerializeField] private List<GameObject> enemySpawns = new();
    [SerializeField] private List<GameObject> lootSpots = new();
    [SerializeField] private List<Transform> doorLocations = new();

    [Header("Enemy Settings")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private int minEnemies = 2;
    [SerializeField] private int maxEnemies = 5;
    [SerializeField] private float spawnRadius = 1f;
    [SerializeField] private float minDistanceBetweenEnemies = 1.5f;

    [Header("Loot Settings")]
    [SerializeField] private float lootSpawnChance = 0.5f;
    [SerializeField] private Material lootableMaterial;  // Material for Lootable

    [Header("Room Info")]
    [SerializeField] private bool isCleared = false;

    private List<GameObject> spawnedEnemies = new();
    private List<Lootable> activeLootables = new();

    public IReadOnlyList<Transform> doors => doorLocations;
    public int DoorCount => doorLocations.Count;

    private void Start()
    {
        Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Room"), LayerMask.NameToLayer("Default"));
        Debug.Log($"Room initialized with {DoorCount} doors.");
        SpawnEnemies();
        GenerateLoot();

        
    }

    private void Update()
    {

    }

    public void ClearRoom()
    {
        isCleared = true;
        foreach (var enemy in spawnedEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        spawnedEnemies.Clear();
    }

    public bool IsCleared() => isCleared;

    public void GenerateLoot()
    {
        // Dezaktywuj wszystkie poprzednie lootable components
        foreach (var lootable in activeLootables)
        {
            if (lootable != null)
            {
                lootable.enabled = false;
            }
        }
        activeLootables.Clear();

        // Dla ka¿dego punktu lootu
        foreach (var lootSpot in lootSpots)
        {
            if (lootSpot == null) continue;

            // 50% szansa na aktywacjê lootu
            if (Random.value <= lootSpawnChance)
            {
                // Pobierz lub dodaj komponent Lootable
                Lootable lootable = lootSpot.GetComponent<Lootable>();
                if (lootable == null)
                {
                    lootable = lootSpot.AddComponent<Lootable>();
                }

                // Aktywuj komponent
                lootable.enabled = true;
                activeLootables.Add(lootable);

                // Dodaj materia³ Lootable do obiektu
                Renderer renderer = lootSpot.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material = lootableMaterial; // Zastosowanie materia³u Lootable
                }

                Debug.Log($"Activated lootable at {lootSpot.transform.position}");
            }
        }

        Debug.Log($"Activated {activeLootables.Count} lootable objects out of {lootSpots.Count} possible spots");
    }

    // Metoda do sprawdzania ile ¿ywych przeciwników zosta³o w pokoju
    public int GetRemainingEnemiesCount()
    {
        spawnedEnemies.RemoveAll(enemy => enemy == null);
        return spawnedEnemies.Count;
    }

    public void SpawnEnemies()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("No enemy prefabs assigned!");
            return;
        }

        if (enemySpawns.Count == 0)
        {
            Debug.LogError("No spawn points defined!");
            return;
        }

        // Losowa liczba przeciwników do zespawnowania
        int enemyCount = Random.Range(minEnemies, maxEnemies + 1);

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnSingleEnemy();
        }

        Debug.Log($"Spawned {spawnedEnemies.Count} enemies in room {gameObject.name}");
        isCleared = false;

        GameLogic.instance.AddToEnemyList(spawnedEnemies);
    }

    private void SpawnSingleEnemy()
    {
        // Wybierz losowy punkt spawnu z listy enemySpawns
        GameObject spawnPoint = enemySpawns[Random.Range(0, enemySpawns.Count)];

        // Wybierz losowego przeciwnika z prefabów
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        // Spawnuj przeciwnika w wybranym punkcie
        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoint.transform.position,
            Quaternion.Euler(0, Random.Range(0f, 360f), 0), // Losowa rotacja
            transform // Ustaw jako dziecko pokoju
        );

        spawnedEnemies.Add(enemy);
    }

    private Vector3 FindValidSpawnPosition(Vector3 centerPoint)
    {
        const int MAX_ATTEMPTS = 30;

        for (int i = 0; i < MAX_ATTEMPTS; i++)
        {
            // Generuj losow¹ pozycjê w okrêgu
            Vector2 randomPoint = Random.insideUnitCircle * spawnRadius;
            Vector3 potentialPosition = centerPoint + new Vector3(randomPoint.x, 0, randomPoint.y);

            // SprawdŸ czy pozycja jest odpowiednia
            if (IsValidSpawnPosition(potentialPosition))
            {
                return potentialPosition;
            }
        }

        // Jeœli nie znaleziono lepszej pozycji, zwróæ oryginaln¹
        return centerPoint;
    }

    private bool IsValidSpawnPosition(Vector3 position)
    {
        // SprawdŸ kolizje z innymi przeciwnikami
        foreach (var enemy in spawnedEnemies)
        {
            if (enemy != null && Vector3.Distance(enemy.transform.position, position) < minDistanceBetweenEnemies)
            {
                return false;
            }
        }

        // SprawdŸ czy pozycja jest wewn¹trz pokoju u¿ywaj¹c raycast
        Ray ray = new Ray(position + Vector3.up * 10, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 20f))
        {
            // SprawdŸ czy trafiliœmy w pod³ogê pokoju
            return hit.collider.gameObject.layer == LayerMask.NameToLayer("Room");
        }

        return false;
    }

}

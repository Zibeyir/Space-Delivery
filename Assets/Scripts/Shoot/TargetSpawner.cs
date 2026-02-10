using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public static TargetSpawner Instance { get; private set; }
    [Header("Dependencies")]
    public ShipSettings settings; // Settings faylını bura atacağıq

    [Header("Prefabs")]
    public GameObject enemyPrefab;
    public GameObject enemyMovePrefab;

    public GameObject deliveryPrefab;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (settings == null)
        {
            Debug.LogError("ShipSettings is missing on TargetSpawner!");
            return;
        }

        SpawnObjects(enemyPrefab, settings.enemyCount, "Enemies");
        SpawnObjects(enemyMovePrefab, settings.enemyCount, "Enemies Move");

        SpawnObjects(deliveryPrefab, settings.deliveryCount, "Deliveries");
    }

    void SpawnObjects(GameObject prefab, int count, string parentName)
    {
        if (prefab == null) return;

        GameObject parentObj = new GameObject(parentName);
        parentObj.transform.SetParent(this.transform);

        for (int i = 0; i < count; i++)
        {
            Vector3 randomPos = GetRandomPosition();
            GameObject obj = Instantiate(prefab, randomPos, Quaternion.identity);

            // Random rotasiya (Daha təbii görünüş üçün)
            obj.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);

            obj.transform.SetParent(parentObj.transform);
        }
    }

    public Vector3 GetRandomPosition()
    {
        // Settings-dən oxuyur
        Vector3 center = transform.position + settings.spawnCenterOffset;
        Vector3 size = settings.spawnAreaSize;

        float x = Random.Range(-size.x / 2, size.x / 2);
        float y = Random.Range(settings.spawnCenterOffset.y, size.y );
        float z = Random.Range(settings.spawnCenterOffset.z, size.z );

        return  new Vector3(x, y, z);
    }

    private void OnDrawGizmosSelected()
    {
        if (settings == null) return;

        // Editor-da tənzimləyəndə rahat görmək üçün
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Vector3 center = transform.position + settings.spawnCenterOffset;
        Gizmos.DrawCube(center, settings.spawnAreaSize);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, settings.spawnAreaSize);
    }
}
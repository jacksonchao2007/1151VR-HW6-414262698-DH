using UnityEngine;

public class ItemFactory : MonoBehaviour
{
    [Header("預製體設定")]
    [SerializeField] private GameObject applePrefab;
    [SerializeField] private GameObject bombPrefab;

    [Header("關卡難度參數")]
    public float spawnInterval = 1.0f;
    public float fallSpeed = 3.0f;
    [Range(0f, 1f)] public float bombRate = 0.25f;

    [SerializeField] private float spawnHeight = 6.0f;
    private float timer = 0f;
    private GameDirector director;

    private void Start()
    {
        director = FindFirstObjectByType<GameDirector>();
    }

    private void Update()
    {
        if (director != null && director.IsGameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    private void SpawnItem()
    {
        // 隨機選擇 3x3 九宮格的整數座標 (-1, 0, 1)
        int randX = Random.Range(-1, 2);
        int randZ = Random.Range(-1, 2);
        Vector3 spawnPos = new Vector3(randX, spawnHeight, randZ);

        // 依據 BombRate 決定生成炸彈或蘋果
        GameObject prefabToSpawn = (Random.value < bombRate) ? bombPrefab : applePrefab;
        GameObject instance = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        // 同步設定掉落速度
        if (instance.TryGetComponent(out ItemController item))
        {
            item.fallSpeed = fallSpeed;
        }
    }
}
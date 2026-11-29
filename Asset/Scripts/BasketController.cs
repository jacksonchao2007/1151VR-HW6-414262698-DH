using UnityEngine;

public class BasketController : MonoBehaviour
{
    [Header("舞台設定")]
    [SerializeField] private LayerMask stageLayer;
    [SerializeField] private float basketHeight = 0.5f;

    private GameDirector director;

    private void Start()
    {
        director = FindFirstObjectByType<GameDirector>();
    }

    private void Update()
    {
        // 若遊戲已結束則停止移動
        if (director != null && director.IsGameOver) return;

        // 支援滑鼠左鍵按住拖曳或點擊（相容基礎觸控模擬）
        if (Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, stageLayer))
            {
                // 四捨五入吸附至九宮格中心 (-1, 0, 1)，並限制邊界
                float targetX = Mathf.Clamp(Mathf.RoundToInt(hit.point.x), -1, 1);
                float targetZ = Mathf.Clamp(Mathf.RoundToInt(hit.point.z), -1, 1);

                transform.position = new Vector3(targetX, basketHeight, targetZ);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (director == null || director.IsGameOver) return;

        if (other.CompareTag("Apple"))
        {
            director.AddScore(100);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            director.AddScore(-50); // 或依需求設定扣分與時間懲罰
            Destroy(other.gameObject);
        }
    }
}
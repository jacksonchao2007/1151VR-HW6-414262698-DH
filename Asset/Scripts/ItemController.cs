using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float fallSpeed = 3.0f;
    [SerializeField] private float destroyY = -1.0f;

    private void Update()
    {
        // 等速往下掉落
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        // 掉出舞台下方自動銷毀
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}
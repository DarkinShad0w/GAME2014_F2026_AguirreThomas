using UnityEngine;

public class EnemyLoot : MonoBehaviour
{
    [SerializeField] private GameObject healthPickupPrefab;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField, Range(0f, 1f)] private float coinChance = 0.5f;
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 0.5f);

    public void DropLoot()
    {
        Vector3 position = transform.position + (Vector3)spawnOffset;
        PlayerHealth player = FindFirstObjectByType<PlayerHealth>();

        if (player != null && !player.IsFull)
        {
            Spawn(healthPickupPrefab, position);
        }
        else if (Random.value < coinChance)
        {
            Spawn(coinPrefab, position);
        }
    }

    private void Spawn(GameObject prefab, Vector3 position)
    {
        if (prefab != null)
            Instantiate(prefab, position, Quaternion.identity);
    }
}

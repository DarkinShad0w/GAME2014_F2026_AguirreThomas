using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public static event Action<int> Collected;

    [SerializeField] private int points = 20;

    private bool collected;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (other.GetComponentInParent<PlayerController>() == null)
            return;

        collected = true;
        Collected?.Invoke(points);
        Destroy(gameObject);
    }
}

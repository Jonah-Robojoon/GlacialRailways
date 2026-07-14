using UnityEngine;
using System;

public class TickSystem : MonoBehaviour
{
    public static TickSystem Instance;

    public float tickRate = 10f;

    public event Action OnTick;

    private float timer;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        timer += Time.deltaTime;

        float tickTime = 1f / tickRate;

        while (timer >= tickTime)
        {
            timer -= tickTime;

            OnTick?.Invoke();
        }
    }
}
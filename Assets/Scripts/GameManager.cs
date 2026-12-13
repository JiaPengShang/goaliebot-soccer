using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Transform spawnPointBall;
    [SerializeField] private Rigidbody ballRb;

    [Header("Safety")]
    [SerializeField] private float ignoreAfterReset = 0.5f;
    private float lastResetTime = -999f;

    public int Goals { get; private set; }
    public int Fails { get; private set; }


    public event Action OnScoreChanged;

    private void Reset()
    {

        if (!ballRb) ballRb = FindObjectOfType<Rigidbody>();
    }

    public void ScoreLeft()
    {
        if (Time.time - lastResetTime < ignoreAfterReset) return;
        Fails++;
        OnScoreChanged?.Invoke();
        ResetBall();
    }

    public void ScoreRight()
    {
        if (Time.time - lastResetTime < ignoreAfterReset) return;
        Goals++;
        OnScoreChanged?.Invoke();
        ResetBall();
    }

    public void ResetBall()
    {
        if (!ballRb || !spawnPointBall) return;

        ballRb.linearVelocity = Vector3.zero;
        ballRb.angularVelocity = Vector3.zero;


        ballRb.position = spawnPointBall.position + Vector3.up * 0.15f;
        lastResetTime = Time.time;
    }
}

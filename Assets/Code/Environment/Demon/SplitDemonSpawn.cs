using UnityEngine;
using System.Collections;

public class SplitDemonSpawn : MonoBehaviour
{
    [Header("Spalter")]
    [SerializeField] private int minSplits = 3;
    [SerializeField] private int maxSplits = 5;
    [SerializeField] private float splitRadius = 0.8f;
    [Tooltip("Pause zwischen zwei Spawns (Sekunden)")]
    [SerializeField] private float spawnInterval = 0.08f;

    public void SpawnSplitDemons(Vector3 center)
    {
        // WICHTIG: Coroutine auf dem RisingEnvironment starten, nicht hier,
        // weil dieser Gegner gleich inaktiv wird (Pool).
        RisingEnvironment.Instance.StartCoroutine(
            SpawnRoutine(center, Random.Range(minSplits, maxSplits + 1)));
    }

    private IEnumerator SpawnRoutine(Vector3 center, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (360f / count) * i + Random.Range(-15f, 15f);
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Vector3 targetPos = center + dir * splitRadius * Random.Range(0.6f, 1f);

            // im Zentrum spawnen, Zielposition mitgeben
            RisingEnvironment.Instance.SpawnMiniDemon(center, targetPos);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
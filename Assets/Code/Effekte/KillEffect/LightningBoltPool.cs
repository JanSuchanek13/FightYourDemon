using UnityEngine;
using System.Collections.Generic;

public class LightningBoltPool : MonoBehaviour
{
    [SerializeField] private LightningBolt prefab;
    private readonly Queue<LightningBolt> pool = new Queue<LightningBolt>();

    public void Spawn(Vector3 from, Vector3 to)
    {
        LightningBolt bolt = pool.Count > 0 ? pool.Dequeue() : Instantiate(prefab, transform);
        bolt.Show(from, to, Return);
    }
    private void Return(LightningBolt bolt)
    {
        bolt.gameObject.SetActive(false);
        pool.Enqueue(bolt);
    }
}
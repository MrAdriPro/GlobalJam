using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpRespawn : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject[] powerUpPrefabs;
    public float spawnInterval = 20f;
    public int maxActive = 3;

    //Mascara que hay ahora mismo en cada punto (null = punto libre)
    private GameObject[] _spawnedAtPoint;
    private List<int> _freePoints = new List<int>();

    private void Start()
    {
        _spawnedAtPoint = new GameObject[spawnPoints.Length];
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);

        while (true)
        {
            yield return wait;
            if (powerUpPrefabs.Length == 0 || spawnPoints.Length == 0) continue;
            if (CountActive() >= maxActive) continue;

            int spawnIndex = GetRandomFreePoint();
            if (spawnIndex == -1) continue;

            int prefabIndex = Random.Range(0, powerUpPrefabs.Length);
            GameObject go = Instantiate(powerUpPrefabs[prefabIndex], spawnPoints[spawnIndex].position, Quaternion.identity);
            _spawnedAtPoint[spawnIndex] = go;
        }
    }

    private int CountActive()
    {
        int count = 0;
        for (int i = 0; i < _spawnedAtPoint.Length; i++)
        {
            if (_spawnedAtPoint[i] != null) count++;
        }
        return count;
    }

    //Devuelve un punto sin mascara al azar, o -1 si estan todos ocupados
    private int GetRandomFreePoint()
    {
        _freePoints.Clear();
        for (int i = 0; i < _spawnedAtPoint.Length; i++)
        {
            if (_spawnedAtPoint[i] == null) _freePoints.Add(i);
        }

        if (_freePoints.Count == 0) return -1;
        return _freePoints[Random.Range(0, _freePoints.Count)];
    }
}

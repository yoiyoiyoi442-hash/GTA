// Unity 2022+, C#, Wanted/bintang system SA-style

using UnityEngine;
using UnityEngine.UI;

public class WantedSystem : MonoBehaviour
{
    [Header("Wanted")]
    public int wantedLevel = 0;
    public int maxWantedLevel = 5;

    [Header("UI")]
    public Image[] stars;
    public Color activeColor = Color.yellow;
    public Color inactiveColor = Color.gray;

    [Header("Police Spawn")]
    public GameObject policePrefab;
    public Transform[] policeSpawnPoints;
    public float spawnInterval = 10f;

    private float spawnTimer = 0f;
    private float decreaseTimer = 0f;
    public float decreaseTime = 10f;

    void Update()
    {
        if (wantedLevel <= 0) return;

        // spawn polisi
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnPolice();
        }

        // turunin wanted kalau diem
        decreaseTimer += Time.deltaTime;
        if (decreaseTimer >= decreaseTime)
        {
            decreaseTimer = 0f;
            RemoveWanted(1);
        }
    }

    public void AddWanted(int amount)
    {
        wantedLevel = Mathf.Clamp(wantedLevel + amount, 0, maxWantedLevel);
        decreaseTimer = 0f;
        UpdateStarsUI();
    }

    public void RemoveWanted(int amount)
    {
        wantedLevel = Mathf.Clamp(wantedLevel - amount, 0, maxWantedLevel);
        UpdateStarsUI();
    }

    void UpdateStarsUI()
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].color = i < wantedLevel ? activeColor : inactiveColor;
        }
    }

    void SpawnPolice()
    {
        if (policePrefab == null || policeSpawnPoints.Length == 0) return;
        int idx = Random.Range(0, policeSpawnPoints.Length);
        Instantiate(policePrefab, policeSpawnPoints[idx].position,
            policeSpawnPoints[idx].rotation);
    }
}

// Unity 2022+, C#, Game Manager singleton

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player")]
    public GameObject playerPrefab;
    public Transform spawnPoint;
    private GameObject currentPlayer;

    [Header("Systems")]
    public WantedSystem wantedSystem;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        if (currentPlayer != null)
            Destroy(currentPlayer);

        currentPlayer = Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);
        wantedSystem?.RemoveWanted(5);
    }

    public void RespawnPlayer()
    {
        Invoke(nameof(SpawnPlayer), 2f);
    }
}

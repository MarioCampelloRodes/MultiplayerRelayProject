using Unity.Netcode;
using UnityEngine;

public class ColorManagerSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject colorManagerPrefab;
    [SerializeField] private NetworkObject gameManagerPrefab;

    private void Start()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        NetworkObject colorManager = Instantiate(colorManagerPrefab);

        colorManager.Spawn();

        NetworkObject gameManager = Instantiate(gameManagerPrefab, gameManagerPrefab.transform.position, Quaternion.identity);

        gameManager.Spawn();
    }
}
using Unity.Netcode;
using UnityEngine;

public class ColorManagerSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject colorManagerPrefab;

    private void Start()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        NetworkObject colorManager = Instantiate(colorManagerPrefab);

        colorManager.Spawn();
    }
}
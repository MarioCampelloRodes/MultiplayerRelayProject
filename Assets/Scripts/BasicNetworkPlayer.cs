using Unity.Netcode;
using UnityEngine;
//Para usar la string que puede usarse como NetworkVariable
using Unity.Collections;
using System.Collections;

public class BasicNetworkPlayer : NetworkBehaviour
{
    //Nombre de jugador de cada uno. Hay que usar un tipo de string especial que siempre tiene el mismo tamaño
    public NetworkVariable<FixedString32Bytes> NickName = new NetworkVariable<FixedString32Bytes>(string.Empty,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private void Start()
    {
        string msg = $"Player ID: {NetworkObject.OwnerClientId}";
        if (IsLocalPlayer)
        {
            msg += " and is your Local Player";
        }
        Debug.Log(msg);

        transform.position = PlayerPositioner.Instance.GetPosition(NetworkObject.OwnerClientId);
    }

    private void OnLevelWasLoaded(int level)
    {
        transform.position = PlayerPositioner.Instance.GetPosition(NetworkObject.OwnerClientId);

        StartCoroutine(AddPlayerCrt());

        //Actualizar en base al nombre de usuario elegido
        gameObject.name = NickName.Value.ToString();
    }

    IEnumerator AddPlayerCrt()
    {
        yield return new WaitForSecondsRealtime(2);

        //Añadirlo a la lista de jugadores disponibles
        FindFirstObjectByType<GameManager>().AddPlayer(this);
    }
}

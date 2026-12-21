using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;
using TMPro;

public class GameManager : NetworkBehaviour
{
    //Lista con todos los jugadores que estén activos en la partida
    [SerializeField] private List<BasicNetworkPlayer> remainingPlayers = new();
    [SerializeField] private Canvas endScreenCanvas;
    [SerializeField] private TMP_Text endGameTxt;

    void Start()
    {
        //desactivarlo al inicio por si acaso
        endScreenCanvas.enabled = false;
    }

    public void AddPlayer(BasicNetworkPlayer newPlayer)
    {
        if(remainingPlayers.Contains(newPlayer) == false)
        {
            remainingPlayers.Add(newPlayer);
        }
    }

    void EliminatePlayer(BasicNetworkPlayer player)
    {
        if(remainingPlayers.Contains(player) == true)
        {
            remainingPlayers.Remove(player);
            //cada vez que elimina un jugador, comprueba cuántos quedan
            CheckRemainingPlayers();
            //avisa de que se ha elimimado a un jugador
            PlayerEliminatedRpc(player.OwnerClientId);
        }
    }

    [Rpc(SendTo.Everyone)]
    void PlayerEliminatedRpc(ulong playerID)
    {
        //acceder al objeto del cliente con la ID del jugador eliminado
        NetworkObject playerObject = NetworkManager.ConnectedClients[playerID].PlayerObject;
        //guardar el nombre del jugador que ha sido eliminado
        string playerName = playerObject.GetComponent<BasicNetworkPlayer>().NickName.Value.ToString();
        //desactivar el objeto para que esté quietecito
        playerObject.gameObject.SetActive(false);
        Debug.Log($"SA MATAO {playerName} !!!!!");

        //Si el el jugador eliminado es el local, muestra la pantalla de derrota
        if (playerObject.OwnerClientId == NetworkManager.LocalClientId)
        {
            Lose(playerObject.GetComponent<BasicNetworkPlayer>());
        }
    }

    void CheckRemainingPlayers()
    {
        //Si queda exactamente un jugador, ese ha ganado
        if(remainingPlayers.Count == 1)
        {
            EndGameRpc(remainingPlayers[0].OwnerClientId);
        }
        //Si no queda ninguno, no ha ganado nadie :(
        else if(remainingPlayers.Count <= 0)
        {

        }
    }

    [Rpc(SendTo.Everyone)]
    void EndGameRpc(ulong winnerID)
    {
        //Si la ID del ganador coincide con la de nuestro jugador, hemos ganado :D
        if(winnerID == NetworkManager.Singleton.LocalClientId)
        {
            endScreenCanvas.enabled = true;
            endGameTxt.text = "WINNER WINNER CHICKEN DINNER";
            endGameTxt.color = Color.greenYellow;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //Intenta acceder a un componente de tipo BasicNetworkPlayer en el objeto que entra
        //Si lo encuentra, el if se cumple y se accede a ese componente con la variable player
        if (other.TryGetComponent(out BasicNetworkPlayer player))
        {
            //Si es el servidor, gestiona la lista de jugadores que quedan
            if (NetworkManager.Singleton.IsServer == true)
            {
                EliminatePlayer(player);
            }
        }
    }


    void Lose(BasicNetworkPlayer player)
    {
        endScreenCanvas.enabled = true;
    }
}

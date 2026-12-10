using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;
using TMPro;

public class GameManager : MonoBehaviour
{
    //Lista con todos los jugadores que estén activos en la partida
    [SerializeField] private List<BasicNetworkPlayer> remainingPlayers = new();
    [SerializeField] private Canvas endScreenCanvas;
    [SerializeField] private TMP_Text endGameTxt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Desactivarlo al inicio por si acaso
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
        }
    }

    void CheckRemainingPlayers()
    {
        //Si queda exactamente un jugador, ese ha ganado
        if(remainingPlayers.Count == 1)
        {

        }
        //Si no queda ninguno, no ha ganado nadie :(
        else if(remainingPlayers.Count <= 0)
        {

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //Intenta acceder a un componente de tipo BasicNetworkPlayer en el objeto que entra
        //Si lo encuentra, el if se cumple y se accede a ese componente con la variable player
        if (other.TryGetComponent(out BasicNetworkPlayer player))
        {
            //Si es el servidor, gestiona la lista de jugadores que quedan
            if(NetworkManager.Singleton.IsServer == true)
            {
                EliminatePlayer(player);
            }

            //Si el objeto que se ha caído lo controlamos, es que hemos perdido PRINGAOOO
            if (player.IsOwner == true)
            {
                Lose(player);
            }
            //Sistema infalible anti-cheat ;)
            player.gameObject.SetActive(false);
        }
    }

    void Lose(BasicNetworkPlayer player)
    {
        endScreenCanvas.enabled = true;
    }
}

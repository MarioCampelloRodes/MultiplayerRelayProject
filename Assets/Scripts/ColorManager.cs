using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public enum TileColor
{
    RebeccaPurple, HotPink, NavajoWhite, Peru, Grey4
}

public class ColorManager : NetworkBehaviour
{
    //Variable sincronizada con el color seguro de cada ronda
    public NetworkVariable<TileColor> safeColor = new NetworkVariable<TileColor>();

    //Todos los tiles del escenario
    [SerializeField] private List<ColorTile> tiles;

    //Materiales para los colores de los tiles
    [SerializeField] private Material[] colorMaterials;

    //Diccionario para guardar cuántos colores de cada tile quedan disponibles
    //Así nos aseguramos de que salga la misma cantidad de tiles de cada color
    private Dictionary<TileColor, int> availableColors = new();

    //El último color seguro que haya salido, para que nunca se repitan dos colores seguidos
    private TileColor lastSafeColor;

    [Header("UI")]
    [SerializeField] private TMP_Text safeColorTxt;

    private void Start()
    {
        //Buscar el grid con todos los tiles y guardarlos
        TileGrid grid = FindFirstObjectByType<TileGrid>();
        //Guardar todos los tiles que tenga el grid
        tiles = new List<ColorTile>(grid.Tiles);

        //Añadir al diccionario todos los colores y la cantidad de tiles que habrá de cada color (7)
        for (int i = 0; i < 5; i++)
        {
            availableColors.Add((TileColor)i, 7);
        }

        safeColor.OnValueChanged += UpdateSafeColor;
    }

    private void Update()
    {
        //Esto solo funciona si el jugador es el Host / Server
        if (IsServer == false) return;

        if (Input.GetKeyDown(KeyCode.C))
        {
            safeColor.Value = RandomColor();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            RandomizeColors();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            FallTilesRpc();
        }
    }

    //Devuelve un color aleatorio de los 5 posibles
    public TileColor RandomColor()
    {
        //Guardar el color actual como último color elegido
        lastSafeColor = safeColor.Value;

        TileColor randomColor = (TileColor)Random.Range(0, 5);

        //Si repite el mismo color que antes, lo vuelve a randomizar
        while(randomColor == lastSafeColor)
        {
            randomColor = (TileColor)Random.Range(0, 5);
        }

        return randomColor;
    }

    void RandomizeColors()
    {
        //Crear un array con todos los colores aleatorios que se irán generando
        TileColor[] randomColors = new TileColor[tiles.Count];

        //Rellenar el array con colores aleatorios
        for (int i = 0; i < randomColors.Length; i++)
        {
            randomColors[i] = GetRandomColor();
        }

        SyncColorsRpc(randomColors);
    }

    //Sincronizar los colores aleatorios para que todos los jugadores tengan los mismos
    //Los colores calculados se pasan como parámetro para que todos vean los mismos colores
    [Rpc(SendTo.Everyone)]
    void SyncColorsRpc(TileColor[] randomColors)
    {
        TileColor randomColor;
        int materialIndex = 0;

        //Asignar a cada tile su color correspondiente calculado por el server
        for (int i = 0; i < tiles.Count; i++)
        {
            randomColor = randomColors[i];
            //Calcular el índice del array de materiales para este color
            materialIndex = (int)randomColor;
            tiles[i].SetupColor(randomColor, colorMaterials[materialIndex]);
        }
    }

    //Devuelve un color aleatorio de todos los posibles
    public TileColor GetRandomColor()
    {
        TileColor chosenColor = availableColors.ElementAt(Random.Range(0, availableColors.Count)).Key;
        availableColors[chosenColor] -= 1;
        if (availableColors[chosenColor] <= 0)
        {
            availableColors.Remove(chosenColor);
        }
        return chosenColor;
    }

    void UpdateSafeColor(TileColor oldColor, TileColor newColor)
    {
        //Actualizar el nombre y el color del texto
        safeColorTxt.text = newColor.ToString();
        safeColorTxt.color = colorMaterials[(int)newColor].color;
    }

    [Rpc(SendTo.Everyone)]
    void FallTilesRpc()
    {
        //Mirar todas las tiles y tirar las que sean de un color NO seguro
        foreach (ColorTile tile in tiles)
        {
            //Cada Tile que no tenga un color seguro se cae
            if(tile.assignedColor != safeColor.Value)
            {
                tile.Fall();
            }
        }
    }
}

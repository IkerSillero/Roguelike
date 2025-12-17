using UnityEngine;
using UnityEngine.Tilemaps;

public class ExitCellObject : CellObject
{
    public Tile EndTile;

    public override void Init(Vector2Int coord)
    {
        base.Init(coord);
        // Cuando aparece, pinta el tile de salida en el mapa
        GameManager.Instance.BoardManager.SetCellTile(coord, EndTile);
    }

    public override void PlayerEntered()
    {
        Debug.Log("¡Nivel Completado!");
        // Ordenamos al GameManager que regenere el mundo
        GameManager.Instance.NewLevel();
    }
}
using UnityEngine;
using UnityEngine.Tilemaps;

public class WallObject : CellObject
{
    public Tile ObstacleTile;
    public Tile DamagedTile; // RETO MEDIO: Tile para mostrar cuando esté dañado
    public int MaxHealth = 3;
    
    private int m_HealthPoint;
    private Tile m_OriginalTile;

    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
        m_HealthPoint = MaxHealth;
        m_OriginalTile = GameManager.Instance.BoardManager.GetCellTile(cell);
        GameManager.Instance.BoardManager.SetCellTile(cell, ObstacleTile);
    }

    public override bool PlayerWantsToEnter()
    {
        m_HealthPoint -= 1;

        // RETO MEDIO: Si solo queda 1 HP, cambiamos el tile visualmente
        if (m_HealthPoint == 1 && DamagedTile != null)
        {
            GameManager.Instance.BoardManager.SetCellTile(m_Cell, DamagedTile);
        }

        if (m_HealthPoint > 0)
        {
            return false;
        }

        GameManager.Instance.BoardManager.SetCellTile(m_Cell, m_OriginalTile);
        Destroy(gameObject);
        return true;
    }
}
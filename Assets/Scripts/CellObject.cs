using UnityEngine;

public class CellObject : MonoBehaviour
{
    protected Vector2Int m_Cell; // Protegido para que los hijos lo usen

    public virtual void Init(Vector2Int cell)
    {
        m_Cell = cell;
    }

    public virtual void PlayerEntered()
    {
        // Se activa cuando el jugador ENTRA en la celda
    }

    public virtual bool PlayerWantsToEnter()
    {
        // Por defecto todos dejan pasar (comida, etc.)
        return true;
    }
}

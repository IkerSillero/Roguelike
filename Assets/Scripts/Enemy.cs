using UnityEngine;

public class Enemy : CellObject
{
    public int Health = 3;
    private int m_CurrentHealth;

    public float MoveSpeed = 5.0f; 
    private bool m_IsMoving;
    private Vector3 m_MoveTarget;
    private Animator m_Animator;

    private void Start()
{
    m_Animator = GetComponent<Animator>();

    // Esta es la "red de seguridad": solo se suscribe si GameManager ya existe
    if (GameManager.Instance != null && GameManager.Instance.TurnManager != null)
    {
        GameManager.Instance.TurnManager.OnTick += TurnHappened;
    }
    else
    {
        Debug.LogWarning("TurnManager no encontrado en Start, reintentando...");
        // Opcional: Podrías usar Invoke("Start", 0.1f) si persiste, 
        // pero con el paso 2 no debería hacer falta.
    }
}
    private void OnDestroy()
    {
        if (GameManager.Instance != null && GameManager.Instance.TurnManager != null)
            GameManager.Instance.TurnManager.OnTick -= TurnHappened;
    }

    public override void Init(Vector2Int coord)
    {
        base.Init(coord);
        m_CurrentHealth = Health;
        m_IsMoving = false;
        transform.position = GameManager.Instance.BoardManager.CellToWorld(coord);
    }

    private void Update()
    {
        if (m_IsMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, m_MoveTarget, MoveSpeed * Time.deltaTime);
            if (transform.position == m_MoveTarget) m_IsMoving = false;
        }
    }

    public override bool PlayerWantsToEnter()
    {
        m_CurrentHealth -= 1;
        if (m_CurrentHealth <= 0) Destroy(gameObject);
        return false; 
    }

    void TurnHappened()
    {
        var playerController = GameManager.Instance.PlayerController;
        Vector2Int playerCell = playerController.GetCellPosition(); 
        
        int xDist = playerCell.x - m_Cell.x;
        int yDist = playerCell.y - m_Cell.y;

        if (Mathf.Abs(xDist) + Mathf.Abs(yDist) == 1)
        {
            if (m_Animator != null) m_Animator.SetTrigger("Attack");
            GameManager.Instance.ChangeFood(-3); 
        }
        else
        {
            if (Mathf.Abs(xDist) > Mathf.Abs(yDist))
            {
                if (!TryMoveInX(xDist)) TryMoveInY(yDist);
            }
            else
            {
                if (!TryMoveInY(yDist)) TryMoveInX(xDist);
            }
        }
    }

    bool TryMoveInX(int xDist) => MoveTo(m_Cell + new Vector2Int(xDist > 0 ? 1 : -1, 0));
    bool TryMoveInY(int yDist) => MoveTo(m_Cell + new Vector2Int(0, yDist > 0 ? 1 : -1));

    bool MoveTo(Vector2Int coord)
    {
        var board = GameManager.Instance.BoardManager;
        var targetCell = board.GetCellData(coord);

        if (targetCell == null || !targetCell.Passable || targetCell.ContainedObject != null)
            return false;

        board.GetCellData(m_Cell).ContainedObject = null;
        targetCell.ContainedObject = this;
        m_Cell = coord;
        m_MoveTarget = board.CellToWorld(coord);
        m_IsMoving = true;
        return true;
    }
}
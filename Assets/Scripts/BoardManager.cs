using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class BoardManager : MonoBehaviour
{
    public class CellData
    {
        public bool Passable;
        public CellObject ContainedObject; 
    }

    private CellData[,] m_BoardData;
    private Tilemap m_Tilemap;
    private Grid m_Grid;
    private List<Vector2Int> m_EmptyCellsList;

    [Header("Ajustes del Mapa")]
    public int Width;
    public int Height;
    public Tile[] WallTiles; 
    public Tile GroundTile; 

    [Header("Configuración de Objetos")]
    public ExitCellObject ExitCellPrefab;
    public WallObject[] WallPrefabs;
    public FoodObject[] FoodPrefabs;
    
    // --- NUEVO: Lista para los enemigos ---
    public Enemy[] EnemyPrefabs;

    public void Init()
    {
        m_Tilemap = GetComponentInChildren<Tilemap>();
        m_Grid = GetComponentInChildren<Grid>();
        m_EmptyCellsList = new List<Vector2Int>();
        
        m_BoardData = new CellData[Width, Height];

        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                m_BoardData[x, y] = new CellData();
                TileBase currentTile = m_Tilemap.GetTile(new Vector3Int(x, y, 0));

                if (IsWall(currentTile))
                {
                    m_BoardData[x, y].Passable = false;
                }
                else
                {
                    m_BoardData[x, y].Passable = true;
                    m_EmptyCellsList.Add(new Vector2Int(x, y));
                    
                    if (currentTile == null) 
                    {
                        SetCellTile(new Vector2Int(x, y), GroundTile);
                    }
                }
            }
        }

        m_EmptyCellsList.Remove(new Vector2Int(1, 1));

        Vector2Int endCoord = new Vector2Int(Width - 2, Height - 2);
        AddObject(Instantiate(ExitCellPrefab), endCoord);
        m_EmptyCellsList.Remove(endCoord);

        GenerateWall();
        GenerateFood();
        
        // --- NUEVO: Llamamos a la generación de enemigos ---
        GenerateEnemies();
    }

    public void Clean()
    {
        if (m_BoardData == null) return;
        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                var cellData = m_BoardData[x, y];
                if (cellData.ContainedObject != null)
                {
                    Destroy(cellData.ContainedObject.gameObject);
                }
                SetCellTile(new Vector2Int(x, y), null);
            }
        }
    }

    void AddObject(CellObject obj, Vector2Int coord)
    {
        CellData data = m_BoardData[coord.x, coord.y];
        obj.transform.position = CellToWorld(coord);
        data.ContainedObject = obj;
        obj.Init(coord);
    }

    void GenerateWall()
    {
        if (WallPrefabs == null || WallPrefabs.Length == 0) return;
        int wallCount = Random.Range(6, 10);
        for (int i = 0; i < wallCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) break;
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);
            WallObject selectedPrefab = WallPrefabs[Random.Range(0, WallPrefabs.Length)];
            AddObject(Instantiate(selectedPrefab), coord);
        }
    }

    void GenerateFood()
    {
        if (FoodPrefabs == null || FoodPrefabs.Length == 0) return;
        int foodCount = Random.Range(3, 6);
        for (int i = 0; i < foodCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) break;
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);
            FoodObject selectedPrefab = FoodPrefabs[Random.Range(0, FoodPrefabs.Length)];
            AddObject(Instantiate(selectedPrefab), coord);
        }
    }

    // --- NUEVO: Función para generar los enemigos ---
    void GenerateEnemies()
    {
        if (EnemyPrefabs == null || EnemyPrefabs.Length == 0) return;
        
        // Generamos entre 2 y 3 enemigos aleatoriamente
        int enemyCount = Random.Range(2, 4); 
        
        for (int i = 0; i < enemyCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) break;
            
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];
            m_EmptyCellsList.RemoveAt(randomIndex);
            
            Enemy selectedPrefab = EnemyPrefabs[Random.Range(0, EnemyPrefabs.Length)];
            AddObject(Instantiate(selectedPrefab), coord);
        }
    }

    bool IsWall(TileBase tileToCheck)
    {
        if (tileToCheck == null) return false; 
        foreach (var wallTile in WallTiles) { if (wallTile == tileToCheck) return true; }
        return false;
    }

    public void SetCellTile(Vector2Int cellIndex, Tile tile) { m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile); }
    public Tile GetCellTile(Vector2Int cellIndex) { return m_Tilemap.GetTile<Tile>(new Vector3Int(cellIndex.x, cellIndex.y, 0)); }
    public Vector3 CellToWorld(Vector2Int cellIndex) { return m_Grid.GetCellCenterWorld((Vector3Int)cellIndex); }
    
    public CellData GetCellData(Vector2Int cellIndex)
    {
        if (cellIndex.x < 0 || cellIndex.x >= Width || cellIndex.y < 0 || cellIndex.y >= Height) return null;
        return m_BoardData[cellIndex.x, cellIndex.y];
    }
}
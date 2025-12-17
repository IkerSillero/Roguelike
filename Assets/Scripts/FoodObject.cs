using UnityEngine;

public class FoodObject : CellObject
{
    [Tooltip("Cantidad de comida que recupera el jugador")]
    public int AmountGranted = 10; 

    public override void PlayerEntered()
    {
        // 1. Avisamos al GameManager que sume puntos
        GameManager.Instance.ChangeFood(AmountGranted);
        
        // 2. Nos destruimos
        Destroy(gameObject);
    }
}
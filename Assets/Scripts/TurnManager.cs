using UnityEngine;

public class TurnManager
{
    // El evento al que otros scripts se suscribirán
    public event System.Action OnTick;
    
    private int m_TurnCount;

    public TurnManager()
    {
        m_TurnCount = 1;
    }

    public void Tick()
    {
        m_TurnCount += 1;
        Debug.Log("Current turn count : " + m_TurnCount);

        // Si alguien está escuchando, avisamos de que ha habido un tick
        OnTick?.Invoke();
    }
}

using UnityEngine;

public class DetectorCube : MonoBehaviour
{
    // Arrastra al hada desde la Jerarquía a esta variable en el Inspector
    public FairyBehavior referenciaHada;
    
    // Cuántos segundos durará el efecto de evitar enemigos
    public float duracionEvasion = 10f;

    // Llama a este método desde el script del Jugador al interactuar (o en OnTriggerEnter)
    public void InteractuarItem()
    {
        if (referenciaHada != null)
        {
            // Le enviamos la señal al hada para que cambie su comportamiento
            referenciaHada.ActivarEvasionTemporal(duracionEvasion);
        }
        else
        {
            Debug.LogWarning("Falta asignar el hada en el Detector Cube");
        }

        // Destruye el cubo inmediatamente tras interactuar
        Destroy(gameObject);
    }
}
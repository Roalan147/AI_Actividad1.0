using UnityEngine;

public class MemoriaSensorial : MonoBehaviour
{
    [Min(0f)] public float tiempoMemoria = 3f;

    [SerializeField] private Vector3 ultimaPosicionConocida;
    [SerializeField] private bool tieneRecuerdo;

    private float tiempoOlvido;

    // Guarda la posición detectada.
    public void Recordar(Vector3 posicion)
    {
        ultimaPosicionConocida = posicion;
        tiempoOlvido = Time.time + tiempoMemoria;
        tieneRecuerdo = true;
    }

    // Comprueba si el recuerdo sigue activo.
    public bool TieneRecuerdo()
    {
        if (Time.time >= tiempoOlvido)
        {
            tieneRecuerdo = false;
        }

        return tieneRecuerdo;
    }

    // Devuelve la última posición conocida.
    public Vector3 ObtenerPosicion()
    {
        return ultimaPosicionConocida;
    }

    // Permite eliminar el recuerdo anticipadamente.
    public void Olvidar()
    {
        tieneRecuerdo = false;
    }

    private void Update()
    {
        TieneRecuerdo();
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || !tieneRecuerdo)
            return;

        Gizmos.color = new Color(1f, 0.5f, 0f);

        Gizmos.DrawWireSphere(
            ultimaPosicionConocida,
            0.4f
        );

        Gizmos.DrawLine(
            transform.position,
            ultimaPosicionConocida
        );
    }
}

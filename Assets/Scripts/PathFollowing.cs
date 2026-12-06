using UnityEngine;

public class PathFollowing : BaseBehaviour
{
    [Header("Configuracion de la ruta")]
    public Transform ruta;

    [Min(0.1f)] public float velocidad = 2f;
    [Min(0.1f)] public float distanciaLlegada = 1f;

    [Header("Visualizacion")]
    public Color colorRuta = Color.blue;
    public float tamañoPunto = 0.4f;

    [Header("Informacion actual")]
    [SerializeField] private int puntoActual = 0;

    public override Vector3 CalcularVelocidadDeseada()
    {
        if (ruta == null || ruta.childCount == 0)
            return Vector3.zero;

        if (puntoActual >= ruta.childCount)
            puntoActual = 0;

        Transform destino = ruta.GetChild(puntoActual);

        Vector3 direccion = destino.position - transform.position;
        direccion.y = 0f;

        if (direccion.magnitude <= distanciaLlegada)
        {
            puntoActual = (puntoActual + 1) % ruta.childCount;

            destino = ruta.GetChild(puntoActual);

            direccion = destino.position - transform.position;
            direccion.y = 0f;
        }

        return direccion.normalized * velocidad;
    }

    public void BuscarPuntoMasCercano()
    {
        if (ruta == null || ruta.childCount == 0)
            return;

        float distanciaMenor = float.PositiveInfinity;

        for (int i = 0; i < ruta.childCount; i++)
        {
            Vector3 diferencia =
                ruta.GetChild(i).position - transform.position;

            diferencia.y = 0f;

            if (diferencia.sqrMagnitude < distanciaMenor)
            {
                distanciaMenor = diferencia.sqrMagnitude;
                puntoActual = i;
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (ruta == null || ruta.childCount == 0)
            return;

        Gizmos.color = colorRuta;

        for (int i = 0; i < ruta.childCount; i++)
        {
            Transform punto = ruta.GetChild(i);

            Transform siguiente =
                ruta.GetChild((i + 1) % ruta.childCount);

            Gizmos.DrawWireSphere(punto.position, tamañoPunto);

            Gizmos.DrawLine(punto.position, siguiente.position);
        }

        if (Application.isPlaying && puntoActual < ruta.childCount)
        {
            Gizmos.color = Color.white;

            Gizmos.DrawLine(
                transform.position,
                ruta.GetChild(puntoActual).position
            );
        }
    }
}

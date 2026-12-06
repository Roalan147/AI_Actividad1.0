using UnityEngine;

public class ConductaPolicia : BaseBehaviour
{
    [Header("Comportamientos")]
    public Wander paseo;
    public MovimientoCombinado patrulla;
    [Header("Sensores")]
    public PercepcionVisual vision;
    public PercepcionAuditiva audicion;
    public MemoriaSensorial memoria;

    [Header("Movimiento")]
    [Min(0.1f)] public float velocidadPersecucion = 4f;
    [Min(0.1f)] public float velocidadInvestigacion = 3f;
    [Min(0.1f)] public float distanciaParada = 1.5f;

    private enum Estado
    {
        Paseo,
        Persiguiendo,
        Investigando,
        Patrullando
    }

    [SerializeField] private Estado estadoActual;

    public override Vector3 CalcularVelocidadDeseada()
    {
        if (paseo == null || vision == null ||
            audicion == null || memoria == null)
        {
            return Vector3.zero;
        }

        // PERCEPCIÓN VISUAL

        Transform asesinoVisible =
            vision.BuscarVisibleMasCercano(RolNPC.Asesino);

        vision.objetivo = asesinoVisible;

        // PERCEPCIÓN AUDITIVA

        Transform asesinoEscuchado =
            audicion.BuscarSonidoMasCercano(RolNPC.Asesino);

        // PRIORIDAD 1: PERSEGUIR AL ASESINO VISIBLE

        if (asesinoVisible != null)
        {
            estadoActual = Estado.Persiguiendo;

            memoria.Recordar(asesinoVisible.position);

            Vector3 direccion =
                asesinoVisible.position - transform.position;

            direccion.y = 0f;

            float distancia = direccion.magnitude;

            float velocidad = Mathf.Min(
                velocidadPersecucion,
                Mathf.Max(0f, distancia - distanciaParada) * 2f
            );

            return direccion.normalized * velocidad;
        }

        // PRIORIDAD 2: ESCUCHAR AL ASESINO

        if (asesinoEscuchado != null)
        {
            memoria.Recordar(asesinoEscuchado.position);
        }

        // PRIORIDAD 3: INVESTIGAR

        if (memoria.TieneRecuerdo())
        {
            estadoActual = Estado.Investigando;

            Vector3 direccion =
                memoria.ObtenerPosicion() - transform.position;

            direccion.y = 0f;

            if (direccion.magnitude < 0.5f)
            {
                return Vector3.zero;
            }

            return direccion.normalized * velocidadInvestigacion;
        }

        // PRIORIDAD 4: PATRULLAR

        if (patrulla != null &&
            patrulla.seguimientoRuta != null &&
            patrulla.seguimientoRuta.ruta != null &&
            patrulla.seguimientoRuta.ruta.childCount > 0)
        {
            estadoActual = Estado.Patrullando;

            return patrulla.CalcularVelocidadDeseada();
        }

        // PRIORIDAD 5: PASEAR

        estadoActual = Estado.Paseo;

        return paseo.CalcularVelocidadDeseada();
    }
}

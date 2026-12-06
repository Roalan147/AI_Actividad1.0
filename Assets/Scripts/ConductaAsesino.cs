using UnityEngine;

public class ConductaAsesino : BaseBehaviour
{
    [Header("Comportamientos")]
    public BaseBehaviour paseo;

    [Header("Sensores")]
    public PercepcionVisual visionVictima;
    public PercepcionVisual visionPolicia;
    public PercepcionAuditiva audicion;
    public MemoriaSensorial memoria;

    [Header("Velocidades")]
    [Min(0.1f)] public float velocidadPersecucion = 4.5f;
    [Min(0.1f)] public float velocidadHuida = 6f;
    [Min(0.1f)] public float velocidadInvestigacion = 3f;

    [Header("Memoria de peligro")]
    [Min(0f)] public float segundosDeAlerta = 2f;

    private enum Estado
    {
        Paseo,
        Persiguiendo,
        Huyendo,
        Investigando
    }

    [SerializeField] private Estado estadoActual;

    private Vector3 ultimaPosicionPolicia;
    private float finAlerta = -1f;

    public override Vector3 CalcularVelocidadDeseada()
    {
        if (paseo == null || visionVictima == null ||
            visionPolicia == null || audicion == null ||
            memoria == null)
        {
            return Vector3.zero;
        }

        // PERCEPCIÓN VISUAL

        Transform policiaVisible =
            visionPolicia.BuscarVisibleMasCercano(RolNPC.Policia);

        Transform victimaVisible =
            visionVictima.BuscarVisibleMasCercano(RolNPC.Victima);

        visionPolicia.objetivo = policiaVisible;
        visionVictima.objetivo = victimaVisible;

        // PERCEPCIÓN AUDITIVA

        Transform policiaEscuchado =
            audicion.BuscarSonidoMasCercano(RolNPC.Policia);

        // PRIORIDAD 1: HUIR DEL POLICÍA

        if (policiaVisible != null || policiaEscuchado != null)
        {
            Transform peligro = policiaVisible != null
                ? policiaVisible
                : policiaEscuchado;

            ultimaPosicionPolicia = peligro.position;

            finAlerta = Time.time + segundosDeAlerta;

            memoria.Olvidar();
        }

        if (Time.time <= finAlerta)
        {
            estadoActual = Estado.Huyendo;

            Vector3 direccionHuida =
                transform.position - ultimaPosicionPolicia;

            direccionHuida.y = 0f;

            return direccionHuida.normalized * velocidadHuida;
        }

        // PRIORIDAD 2: PERSEGUIR A LA VÍCTIMA

        if (victimaVisible != null)
        {
            estadoActual = Estado.Persiguiendo;

            memoria.Recordar(victimaVisible.position);

            Vector3 direccion =
                victimaVisible.position - transform.position;

            direccion.y = 0f;

            return direccion.normalized * velocidadPersecucion;
        }

        // PRIORIDAD 3: ESCUCHAR A LA VÍCTIMA

        Transform victimaEscuchada =
            audicion.BuscarSonidoMasCercano(RolNPC.Victima);

        if (victimaEscuchada != null)
        {
            memoria.Recordar(victimaEscuchada.position);
        }

        // PRIORIDAD 4: INVESTIGAR LA ÚLTIMA POSICIÓN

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

        // PRIORIDAD 5: PASEAR

        estadoActual = Estado.Paseo;

        return paseo.CalcularVelocidadDeseada();
    }
}

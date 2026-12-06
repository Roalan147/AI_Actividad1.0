using UnityEngine;

public class SensorObstaculos : MonoBehaviour
{
    [Header("Configuracion del sensor")]
    [Min(0.1f)] public float radioDeteccion = 3f;
    public LayerMask capaObstaculos;

    // Variables para obstáculos móviles.
    private bool rodeandoMovil;
    private bool pasandoAlOtroLado;
    private Vector3 entradaDesvio;
    private Vector3 salidaDesvio;

    // Variables para obstáculos fijos.
    private Collider muroActual;
    private float sentidoEsquiva = 1f;

    // Detecta los obstáculos dentro del área de 360 grados.
    public Collider[] DetectarObstaculos()
    {
        return Physics.OverlapSphere(
            transform.position,
            radioDeteccion,
            capaObstaculos,
            QueryTriggerInteraction.Ignore
        );
    }

    private bool CaminoLibreDeMuros(Vector3 origen, Vector3 destino)
    {
        Vector3 direccion = destino - origen;
        direccion.y = 0f;

        float distancia = direccion.magnitude;

        if (distancia < 0.01f)
            return true;

        RaycastHit[] impactos = Physics.SphereCastAll(
            origen,
            0.5f,
            direccion.normalized,
            distancia,
            capaObstaculos,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit impacto in impactos)
        {
            if (impacto.collider.GetComponent<ObstaculoMovil>() == null)
            {
                return false;
            }
        }

        return true;
    }

    // Calcula un recorrido para rodear obstáculos móviles.
    private Vector3 RodearMovil(
        ObstaculoMovil movil,
        Collider caja,
        Vector3 rumbo,
        float rapidez)
    {
        Vector3 posicion = transform.position;
        Vector3 centro = movil.CentroRecorrido;

        Vector3 ejeMovimiento = movil.DireccionMovimiento;

        Vector3 ejeCruce = Vector3.Cross(
            Vector3.up,
            ejeMovimiento
        );

        float sentidoCruce =
            Mathf.Sign(Vector3.Dot(rumbo, ejeCruce));

        float ladoPreferido =
            Mathf.Sign(Vector3.Dot(
                posicion - centro,
                ejeMovimiento
            ));

        const float margen = 1.2f;

        float bordeCruce =
            Mathf.Abs(Vector3.Dot(
                caja.bounds.extents,
                ejeCruce
            )) + margen;

        float bordeMovimiento =
            movil.amplitud +
            Mathf.Abs(Vector3.Dot(
                caja.bounds.extents,
                ejeMovimiento
            )) + margen;

        // Probamos los dos lados del obstáculo.
        for (int i = 0; i < 2; i++)
        {
            float lado = i == 0
                ? ladoPreferido
                : -ladoPreferido;

            Vector3 entrada =
                centro
                - ejeCruce * sentidoCruce * bordeCruce
                + ejeMovimiento * lado * bordeMovimiento;

            entrada.y = posicion.y;

            Vector3 salida =
                entrada
                + ejeCruce * sentidoCruce * bordeCruce * 2f;

            // Comprobamos si ambos tramos están libres.
            bool entradaLibre =
                CaminoLibreDeMuros(posicion, entrada);

            bool salidaLibre =
                CaminoLibreDeMuros(entrada, salida);

            if (entradaLibre && salidaLibre)
            {
                entradaDesvio = entrada;
                salidaDesvio = salida;

                rodeandoMovil = true;
                pasandoAlOtroLado = false;

                return SeguirDesvio(rapidez);
            }
        }

        // Si no podemos rodearlo, esperamos si bloquea el paso.
        RaycastHit[] impactos = Physics.SphereCastAll(
            posicion,
            0.5f,
            rumbo,
            radioDeteccion,
            capaObstaculos,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit impacto in impactos)
        {
            if (impacto.collider == caja)
            {
                return Vector3.zero;
            }
        }

        // El obstáculo móvil ha despejado el camino.
        return rumbo * rapidez;
    }

    // Mantiene la dirección de escape hasta completar el desvío.
    private Vector3 SeguirDesvio(float rapidez)
    {
        Vector3 posicion = transform.position;

        if (!pasandoAlOtroLado &&
            Vector3.Distance(posicion, entradaDesvio) < 0.4f)
        {
            pasandoAlOtroLado = true;
        }

        Vector3 destino =
            pasandoAlOtroLado ? salidaDesvio : entradaDesvio;

        Vector3 diferencia = destino - posicion;
        diferencia.y = 0f;

        // Finalizamos el desvío.
        if (pasandoAlOtroLado && diferencia.magnitude < 0.4f)
        {
            rodeandoMovil = false;
            pasandoAlOtroLado = false;

            return Vector3.zero;
        }

        // Reduce la velocidad cerca de los puntos de desvío.
        return diferencia.normalized *
            Mathf.Min(rapidez, diferencia.magnitude * 3f);
    }

    // Calcula la velocidad necesaria para evitar obstáculos.
    public Vector3 Esquivar(Vector3 velocidadDeseada)
    {
        float rapidez = velocidadDeseada.magnitude;

        if (rapidez < 0.01f)
            return Vector3.zero;

        Vector3 rumbo = velocidadDeseada.normalized;

        Collider[] obstaculos = DetectarObstaculos();

        // =============================================
        // OBSTÁCULOS MÓVILES
        // =============================================

        if (rodeandoMovil)
        {
            velocidadDeseada = SeguirDesvio(rapidez);
        }
        else
        {
            foreach (Collider obstaculo in obstaculos)
            {
                ObstaculoMovil movil =
                    obstaculo.GetComponent<ObstaculoMovil>();

                if (movil == null)
                    continue;

                // Calculamos el eje perpendicular al movimiento.
                Vector3 ejeCruce = Vector3.Cross(
                    Vector3.up,
                    movil.DireccionMovimiento
                );

                float distanciaHastaCruce = Vector3.Dot(
                    movil.CentroRecorrido - transform.position,
                    ejeCruce
                );

                float direccionCruce =
                    Vector3.Dot(rumbo, ejeCruce);

                float ancho = Mathf.Abs(
                    Vector3.Dot(
                        obstaculo.bounds.extents,
                        ejeCruce
                    )
                );

                // Comprobamos si el NPC se dirige hacia el cruce.
                bool haciaCruce =
                    distanciaHastaCruce * direccionCruce > 0f;

                bool dentroDelCruce =
                    Mathf.Abs(distanciaHastaCruce)
                    <= ancho + 0.5f;

                if (Mathf.Abs(direccionCruce) > 0.1f &&
                    (haciaCruce || dentroDelCruce))
                {
                    velocidadDeseada = RodearMovil(
                        movil,
                        obstaculo,
                        rumbo,
                        rapidez
                    );

                    break;
                }
            }
        }

        rapidez = velocidadDeseada.magnitude;

        if (rapidez < 0.01f)
            return Vector3.zero;

        rumbo = velocidadDeseada.normalized;

        // =============================================
        // OBSTÁCULOS FIJOS
        // =============================================

        Vector3 repulsion = Vector3.zero;
        Vector3 normalPrincipal = Vector3.zero;

        float distanciaMenor = float.PositiveInfinity;

        Collider muroCercano = null;

        foreach (Collider obstaculo in obstaculos)
        {
            // Los obstáculos móviles se gestionan anteriormente.
            if (obstaculo.GetComponent<ObstaculoMovil>() != null)
                continue;

            Vector3 puntoCercano =
                obstaculo.ClosestPoint(transform.position);

            Vector3 diferencia =
                transform.position - puntoCercano;

            diferencia.y = 0f;

            float distancia = diferencia.magnitude;

            if (distancia < 0.001f)
                continue;

            Vector3 normal = diferencia.normalized;

            // Calculamos la intensidad de la repulsión.
            float peligro = 1f - Mathf.InverseLerp(
                0.5f,
                radioDeteccion,
                distancia
            );

            // Acumulamos la repulsión de los muros cercanos.
            repulsion += normal * peligro * peligro;

            // Ignoramos los muros de los que ya nos alejamos.
            if (Vector3.Dot(rumbo, normal) >= 0f)
                continue;

            // Buscamos el muro más cercano.
            if (distancia < distanciaMenor)
            {
                distanciaMenor = distancia;
                normalPrincipal = normal;
                muroCercano = obstaculo;
            }
        }

        // Si el camino está despejado.
        if (muroCercano == null)
        {
            muroActual = null;

            return velocidadDeseada;
        }

        // =============================================
        // CALCULAR DIRECCIÓN DE ESQUIVA
        // =============================================

        Vector3 lateral = Vector3.Cross(
            Vector3.up,
            normalPrincipal
        ).normalized;

        // Elegimos el sentido al encontrar un nuevo muro.
        if (muroActual != muroCercano)
        {
            muroActual = muroCercano;

            sentidoEsquiva =
                Vector3.Dot(rumbo, lateral) >= 0f ? 1f : -1f;
        }

        // Conservamos el sentido de esquiva.
        lateral *= sentidoEsquiva;

        // Calculamos el peligro según la distancia.
        float intensidad = 1f - Mathf.InverseLerp(
            0.5f,
            radioDeteccion,
            distanciaMenor
        );

        // Deslizamiento sobre la superficie del muro.
        Vector3 deslizamiento =
            Vector3.ProjectOnPlane(rumbo, normalPrincipal);

        // Combinación ponderada de comportamientos.
        Vector3 direccion =
            rumbo * (1f - intensidad)
            + deslizamiento * intensidad
            + lateral * intensidad * 1.2f
            + repulsion * 0.6f;

        return direccion.normalized * rapidez;
    }

    // =============================================
    // REPRESENTACIÓN VISUAL MEDIANTE GIZMOS
    // =============================================

    private void OnDrawGizmosSelected()
    {
        Vector3 centro = transform.position;

        Collider[] obstaculos = DetectarObstaculos();

        // Magenta cuando detecta obstáculos.
        // Cian cuando el área está despejada.
        Gizmos.color = obstaculos.Length > 0
            ? Color.magenta
            : Color.cyan;

        Gizmos.DrawWireSphere(centro, radioDeteccion);

        foreach (Collider obstaculo in obstaculos)
        {
            Vector3 puntoCercano =
                obstaculo.ClosestPoint(centro);

            Gizmos.DrawLine(centro, puntoCercano);
            Gizmos.DrawSphere(puntoCercano, 0.1f);
        }

        if (Application.isPlaying && rodeandoMovil)
        {
            Gizmos.color = Color.white;

            Gizmos.DrawWireSphere(entradaDesvio, 0.3f);
            Gizmos.DrawWireSphere(salidaDesvio, 0.3f);

            Vector3 destino = pasandoAlOtroLado
                ? salidaDesvio
                : entradaDesvio;

            Gizmos.DrawLine(transform.position, destino);

            if (!pasandoAlOtroLado)
            {
                Gizmos.DrawLine(entradaDesvio, salidaDesvio);
            }
        }
    }
}

using UnityEngine;

public class SensorObstaculos : MonoBehaviour
{
    [Min(0.1f)] public float radioDeteccion = 3f;
    public LayerMask capaObstaculos;
    private bool rodeandoMovil;
    private bool pasandoAlOtroLado;
    private Vector3 entradaDesvio;
    private Vector3 salidaDesvio;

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
    private Vector3 RodearMovil(ObstaculoMovil movil, Collider caja, Vector3 rumbo,
                            float rapidez)
    {
        Vector3 posicion = transform.position;
        Vector3 centro = movil.CentroRecorrido;

        if (!rodeandoMovil)
        {
            float sentidoX = Mathf.Sign(rumbo.x);
            float ladoZ = posicion.z >= centro.z ? 1f : -1f;

            // Espacio para la cápsula más un margen para girar.
            const float margen = 1.2f;
            float bordeX = caja.bounds.extents.x + margen;
            float bordeZ = movil.amplitud + caja.bounds.extents.z + margen;

            entradaDesvio = new Vector3(
                centro.x - sentidoX * bordeX,
                posicion.y,
                centro.z + ladoZ * bordeZ
            );

            salidaDesvio = entradaDesvio + Vector3.right * (2f * sentidoX * bordeX);
            rodeandoMovil = true;
            pasandoAlOtroLado = false;
        }

        return SeguirDesvio(rapidez);
    }
    private Vector3 SeguirDesvio(float rapidez)
    {
        Vector3 posicion = transform.position;

        if (!pasandoAlOtroLado &&
            Vector3.Distance(posicion, entradaDesvio) < 0.4f)
        {
            pasandoAlOtroLado = true;
        }

        Vector3 destino = pasandoAlOtroLado ? salidaDesvio : entradaDesvio;
        Vector3 diferencia = destino - posicion;
        diferencia.y = 0f;

        if (pasandoAlOtroLado && diferencia.magnitude < 0.4f)
        {
            rodeandoMovil = false;
            return Vector3.zero;
        }

        // Reduce la velocidad cerca de cada punto para no pasarlo de largo.
        return diferencia.normalized * Mathf.Min(rapidez, diferencia.magnitude * 3f);
    }
    public Vector3 Esquivar(Vector3 velocidadDeseada)
    {
        float rapidez = velocidadDeseada.magnitude;
        if (rapidez < 0.01f)
            return Vector3.zero;

        Vector3 rumbo = velocidadDeseada.normalized;
        if (rodeandoMovil)
            return SeguirDesvio(rapidez);
        Vector3 alejamiento = Vector3.zero;
        float distanciaMenor = float.PositiveInfinity;

        foreach (Collider obstaculo in DetectarObstaculos())
        {
            ObstaculoMovil movil = obstaculo.GetComponent<ObstaculoMovil>();

            if (movil != null)
            {
                float distanciaHastaCruce = movil.CentroRecorrido.x - transform.position.x;

                // Activa el desvío si avanzamos hacia el cruce o ya estamos dentro.
                bool haciaCruce = distanciaHastaCruce * rumbo.x > 0f;
                bool dentroDelCruce =
                    Mathf.Abs(distanciaHastaCruce) <= obstaculo.bounds.extents.x + 0.5f;

                if (Mathf.Abs(rumbo.x) > 0.1f && (haciaCruce || dentroDelCruce))
                    return RodearMovil(movil, obstaculo, rumbo, rapidez);
            }
            Vector3 puntoCercano = obstaculo.ClosestPoint(transform.position);
            Vector3 desdeMuro = transform.position - puntoCercano;
            desdeMuro.y = 0f;

            float distancia = desdeMuro.magnitude;
            if (distancia < 0.001f || distancia >= distanciaMenor)
                continue;

            Vector3 normal = desdeMuro / distancia;

            // Si el rumbo ya nos separa del muro, seguimos hacia el objetivo.
            if (Vector3.Dot(rumbo, normal) >= 0f)
                continue;

            distanciaMenor = distancia;
            alejamiento = normal;
        }

        if (distanciaMenor == float.PositiveInfinity)
            return velocidadDeseada;

        // Al acercarnos al muro aumenta la fuerza de huida.
        const float radioCuerpo = 0.5f;
        float peligro = 1f - Mathf.InverseLerp(
            radioCuerpo, radioDeteccion, distanciaMenor
        );

        // Seguimos la superficie en un sentido consistente para rodear la esquina.
        Vector3 lateral = Vector3.Cross(Vector3.up, alejamiento);
        Vector3 direccion = rumbo
                          + alejamiento * peligro * 2f
                          + lateral * peligro * 1.5f;

        return direccion.normalized * rapidez;
    }


    // Dibuja el área del sensor al seleccionar el NPC en la vista Scene.
    private void OnDrawGizmosSelected()
    {
        Vector3 centro = transform.position;
        Collider[] obstaculos = DetectarObstaculos();

        Gizmos.color = obstaculos.Length > 0 ? Color.magenta : Color.cyan;
        Gizmos.DrawWireSphere(centro, radioDeteccion);

        foreach (Collider obstaculo in obstaculos)
        {
            Vector3 puntoCercano = obstaculo.ClosestPoint(centro);
            Gizmos.DrawLine(centro, puntoCercano);
            Gizmos.DrawSphere(puntoCercano, 0.1f);
        }
    }
}
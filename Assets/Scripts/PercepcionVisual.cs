using UnityEngine;

public class PercepcionVisual : MonoBehaviour
{
    [Min(0.1f)] public float alcance = 10f;
    [Range(0f, 360f)] public float angulo = 90f;
    public Color colorVision = Color.green;
    public Transform objetivo;
    public LayerMask capaObstaculos;
    public Transform BuscarVisibleMasCercano(RolNPC rolBuscado)
    {
        Transform elegido = null;
        float menorDistancia = float.PositiveInfinity;

        foreach (IdentidadNPC npc in IdentidadNPC.Activos)
        {
            if (npc.rol != rolBuscado || npc.transform == transform)
                continue;

            float distancia = (npc.transform.position - transform.position).sqrMagnitude;

            if (distancia < menorDistancia && PuedeVer(npc.transform, out _))
            {
                elegido = npc.transform;
                menorDistancia = distancia;
            }
        }

        return elegido;
    }
    private void OnDrawGizmos()
    {

        Gizmos.color = colorVision;

        Vector3 origen = transform.position;
        float mitad = angulo / 2f;
        const int segmentos = 30;

        // Empezamos en el borde izquierdo del cono.
        Vector3 anterior = PuntoDelArco(-mitad);
        Gizmos.DrawLine(origen, anterior);

        // Recorremos el arco desde el borde izquierdo hasta el derecho.
        for (int i = 1; i <= segmentos; i++)
        {
            float grados = Mathf.Lerp(-mitad, mitad, (float)i / segmentos);
            Vector3 siguiente = PuntoDelArco(grados);
            Gizmos.DrawLine(anterior, siguiente);
            anterior = siguiente;
        }

        Gizmos.DrawLine(anterior, origen);
        if (PuedeVer(objetivo, out RaycastHit bloqueo))
        {
            Gizmos.color = colorVision;
            Gizmos.DrawLine(origen, objetivo.position);
            Gizmos.DrawWireSphere(objetivo.position, 0.25f);
        }
        else if (bloqueo.collider != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(origen, bloqueo.point);

            // Cruz visible desde arriba, en el plano XZ.
            Vector3 diagonalA = new Vector3(0.2f, 0f, 0.2f);
            Vector3 diagonalB = new Vector3(0.2f, 0f, -0.2f);

            Gizmos.DrawLine(bloqueo.point - diagonalA, bloqueo.point + diagonalA);
            Gizmos.DrawLine(bloqueo.point - diagonalB, bloqueo.point + diagonalB);
        }
    }

    private Vector3 PuntoDelArco(float grados)
    {
        Vector3 direccion = Quaternion.AngleAxis(grados, Vector3.up)
                            * transform.forward;

        return transform.position + direccion * alcance;
    }
    public bool PuedeVer(Transform candidato, out RaycastHit bloqueo)
    {
        bloqueo = default;

        if (candidato == null)
            return false;

        Vector3 haciaObjetivo = candidato.position - transform.position;
        float distancia = haciaObjetivo.magnitude;

        if (distancia > alcance || distancia < 0.001f)
            return false;

        float anguloAlObjetivo = Vector3.Angle(transform.forward, haciaObjetivo);

        if (anguloAlObjetivo > angulo / 2f)
            return false;

        bool hayObstaculo = Physics.Raycast(
            transform.position,
            haciaObjetivo.normalized,
            out bloqueo,
            distancia,
            capaObstaculos,
            QueryTriggerInteraction.Ignore
        );

        return !hayObstaculo;
    }
}

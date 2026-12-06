using UnityEngine;

public class PercepcionAuditiva : MonoBehaviour
{
    [Min(0f)] public float radioAudicion = 6f;
    public Color colorAudicion = Color.yellow;

    [SerializeField] private Transform objetivoEscuchado;

    public Transform BuscarSonidoMasCercano(RolNPC rolBuscado)
    {
        Transform elegido = null;
        float menorDistancia = float.PositiveInfinity;

        foreach (IdentidadNPC npc in IdentidadNPC.Activos)
        {
            if (npc.transform == transform)
                continue;

            if (npc.rol != rolBuscado)
                continue;

            float distancia = Vector3.Distance(
                transform.position,
                npc.transform.position
            );

            if (distancia <= radioAudicion &&
                distancia < menorDistancia)
            {
                menorDistancia = distancia;
                elegido = npc.transform;
            }
        }

        objetivoEscuchado = elegido;
        return elegido;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = colorAudicion;

        Gizmos.DrawWireSphere(
            transform.position,
            radioAudicion
        );

        if (Application.isPlaying && objetivoEscuchado != null)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);

            Gizmos.DrawLine(
                transform.position,
                objetivoEscuchado.position
            );

            Gizmos.DrawWireSphere(
                objetivoEscuchado.position,
                0.3f
            );
        }
    }
}

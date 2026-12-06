using UnityEngine;

public class ConductaVictima : BaseBehaviour
{
    public BaseBehaviour paseo;
    public PercepcionVisual vision;
    public PercepcionAuditiva audicion;

    [Min(0.1f)] public float velocidadHuida = 4f;
    [Min(0.1f)] public float distanciaSegura = 2f;

    [SerializeField] private bool huyendo;
    [SerializeField] private Transform policia;

    private Vector3 ultimaPosicionAsesino;

    public override Vector3 CalcularVelocidadDeseada()
    {
        if (paseo == null || vision == null || audicion == null)
            return Vector3.zero;

        // Percepción visual
        Transform asesinoVisible =
            vision.BuscarVisibleMasCercano(RolNPC.Asesino);

        vision.objetivo = asesinoVisible;

        // Percepción auditiva
        Transform asesinoEscuchado =
            audicion.BuscarSonidoMasCercano(RolNPC.Asesino);

        // Prioridad a la visión sobre la audición
        Transform asesino = asesinoVisible != null
            ? asesinoVisible
            : asesinoEscuchado;

        if (asesino != null)
        {
            huyendo = true;
            ultimaPosicionAsesino = asesino.position;
        }

        if (!huyendo)
            return paseo.CalcularVelocidadDeseada();

        policia = BuscarPoliciaMasCercano();

        if (policia == null)
        {
            if (asesino == null)
            {
                huyendo = false;
                return paseo.CalcularVelocidadDeseada();
            }

            Vector3 lejosDelAsesino = transform.position - ultimaPosicionAsesino;
            lejosDelAsesino.y = 0f;
            return lejosDelAsesino.normalized * velocidadHuida;
        }

        Vector3 haciaPolicia = policia.position - transform.position;
        haciaPolicia.y = 0f;
        float distancia = haciaPolicia.magnitude;

        if (distancia <= distanciaSegura + 0.2f && asesino == null)
        {
            huyendo = false;
            return paseo.CalcularVelocidadDeseada();
        }

        float factorLlegada = Mathf.Clamp01((distancia - distanciaSegura) / 2f);
        return haciaPolicia.normalized * velocidadHuida * factorLlegada;
    }

    private Transform BuscarPoliciaMasCercano()
    {
        Transform elegido = null;
        float menorDistancia = float.PositiveInfinity;

        foreach (IdentidadNPC npc in IdentidadNPC.Activos)
        {
            if (npc.rol != RolNPC.Policia)
                continue;

            float distancia = (npc.transform.position - transform.position).sqrMagnitude;

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                elegido = npc.transform;
            }
        }

        return elegido;
    }
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || !huyendo || policia == null)
            return;

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, policia.position);
        Gizmos.DrawWireSphere(policia.position, 0.35f);
    }
}

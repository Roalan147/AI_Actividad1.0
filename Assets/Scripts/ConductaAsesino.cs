using UnityEngine;

public class ConductaAsesino : BaseBehaviour
{
    public Wander paseo;
    public PercepcionVisual visionVictima;
    public PercepcionVisual visionPolicia;

    [Min(0.1f)] public float velocidadPersecucion = 3.5f;
    [Min(0.1f)] public float velocidadHuida = 5f;
    [Min(0f)] public float segundosDeAlerta = 2f;

    private enum Estado { Paseo, Persiguiendo, Huyendo }
    [SerializeField] private Estado estadoActual;

    private Vector3 ultimaPosicionPolicia;
    private float finAlerta = -1f;

    public override Vector3 CalcularVelocidadDeseada()
    {
        if (paseo == null || visionVictima == null || visionPolicia == null)
            return Vector3.zero;

        // Ver al policía renueva el recuerdo de dónde estaba.
        Transform policiaVisible = visionPolicia.BuscarVisibleMasCercano(RolNPC.Policia);
        Transform victimaVisible = visionVictima.BuscarVisibleMasCercano(RolNPC.Victima);

        // Cada gizmo señala al personaje detectado por su sensor.
        visionPolicia.objetivo = policiaVisible;
        visionVictima.objetivo = victimaVisible;

        if (policiaVisible != null)
        {
            ultimaPosicionPolicia = policiaVisible.position;
            finAlerta = Time.time + segundosDeAlerta;
        }

        if (Time.time <= finAlerta)
        {
            estadoActual = Estado.Huyendo;
            Vector3 lejosDelPolicia = transform.position - ultimaPosicionPolicia;
            lejosDelPolicia.y = 0f;
            return lejosDelPolicia.normalized * velocidadHuida;
        }

        if (victimaVisible != null)
        {
            estadoActual = Estado.Persiguiendo;

            Vector3 haciaVictima = victimaVisible.position - transform.position;
            haciaVictima.y = 0f;

            return haciaVictima.normalized * velocidadPersecucion;
        }

        estadoActual = Estado.Paseo;
        return paseo.CalcularVelocidadDeseada();
    }
}

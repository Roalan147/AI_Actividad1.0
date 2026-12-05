using UnityEngine;

public class ConductaPolicia : BaseBehaviour
{
    public Wander paseo;
    public PercepcionVisual vision;

    [Min(0.1f)] public float velocidadPersecucion = 4f;
    [Min(0.1f)] public float distanciaParada = 1.5f;

    [SerializeField] private bool persiguiendo;

    public override Vector3 CalcularVelocidadDeseada()
    {
        if (paseo == null || vision == null)
            return Vector3.zero;

        Transform asesino = vision.BuscarVisibleMasCercano(RolNPC.Asesino);
        vision.objetivo = asesino;
        persiguiendo = asesino != null;

        if (!persiguiendo)
            return paseo.CalcularVelocidadDeseada();

        Vector3 haciaAsesino = asesino.position - transform.position;
        haciaAsesino.y = 0f;

        float distancia = haciaAsesino.magnitude;
        float velocidad = Mathf.Min(
            velocidadPersecucion,
            Mathf.Max(0f, distancia - distanciaParada) * 2f
        );

        return haciaAsesino.normalized * velocidad;
    }
}

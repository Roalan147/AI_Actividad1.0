using UnityEngine;

public class Wander : BaseBehaviour
{
    [Min(0f)] public float velocidad = 2f;
    [Range(0f, 90f)] public float giroMaximo = 55f;
    [Min(0f)] public float frecuencia = 0.8f;

    private float semilla;

    private void Awake()
    {
        semilla = Random.Range(0f, 1000f);
    }

    public override Vector3 CalcularVelocidadDeseada()
    {
        float ruido = Mathf.PerlinNoise(semilla, Time.time * frecuencia);
        float giro = Mathf.Lerp(-giroMaximo, giroMaximo, ruido);

        Vector3 direccion = Quaternion.AngleAxis(giro, Vector3.up)
                            * transform.forward;

        return direccion * velocidad;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, CalcularVelocidadDeseada());
    }
}

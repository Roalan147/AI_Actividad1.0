using UnityEngine;

public class MovimientoCombinado : BaseBehaviour
{
    [Header("Comportamientos")]
    public Wander paseo;
    public PathFollowing seguimientoRuta;

    [Header("Peso de los comportamientos")]
    [Range(0f, 1f)]
    public float pesoRuta = 0.7f;

    private int ultimoFrame = -1;

    public override Vector3 CalcularVelocidadDeseada()
    {
        if (paseo == null)
            return Vector3.zero;

        // Si no hay ruta, utiliza Wander.
        if (seguimientoRuta == null ||
            seguimientoRuta.ruta == null ||
            seguimientoRuta.ruta.childCount == 0)
        {
            ultimoFrame = -1;
            return paseo.CalcularVelocidadDeseada();
        }

        // Retoma la ruta después de una interrupción.
        if (ultimoFrame == -1 ||
            Time.frameCount > ultimoFrame + 1)
        {
            seguimientoRuta.BuscarPuntoMasCercano();
        }

        ultimoFrame = Time.frameCount;

        // Calcula las velocidades de ambos comportamientos.
        Vector3 velocidadRuta =
            seguimientoRuta.CalcularVelocidadDeseada();

        Vector3 velocidadPaseo =
            paseo.CalcularVelocidadDeseada();

        // Calcula el peso restante.
        float pesoPaseo = 1f - pesoRuta;

        // Suma ponderada.
        Vector3 velocidadFinal =
            velocidadRuta * pesoRuta +
            velocidadPaseo * pesoPaseo;

        return velocidadFinal;
    }
}

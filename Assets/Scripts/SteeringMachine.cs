using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SteeringMachine : MonoBehaviour
{
    public BaseBehaviour comportamiento;
    [Min(0f)] public float aceleracion = 5f;
    [Min(0f)] public float giroPorSegundo = 100f;
    public SensorObstaculos sensor;

    private CharacterController controlador;
    private Vector3 velocidadActual;

    [Header("Sistema antiatascos")]
    public float tiempoDeteccion = 1.5f;
    public float distanciaMinima = 0.4f;
    public float duracionEscape = 1.2f;

    [SerializeField] private bool atascado;

    private Vector3 posicionAnterior;
    private Vector3 direccionEscape;
    private float temporizadorAtasco;
    private float temporizadorEscape;

    private void Awake()
    {
        posicionAnterior = transform.position;
        controlador = GetComponent<CharacterController>();

        if (controlador == null)
        {
            Debug.LogError($"{name} necesita un Character Controller en el mismo objeto.", this);
            enabled = false;
        }
    }
    private Vector3 ComprobarAtasco(Vector3 deseada)
    {
        float rapidez = deseada.magnitude;

        // Si el NPC quiere permanecer quieto.
        if (rapidez < 0.1f)
        {
            temporizadorAtasco = 0f;
            posicionAnterior = transform.position;
            atascado = false;
            return deseada;
        }

        // Mantener la dirección de escape temporalmente.
        if (atascado)
        {
            temporizadorEscape -= Time.deltaTime;

            if (temporizadorEscape <= 0f)
            {
                atascado = false;
                posicionAnterior = transform.position;
                temporizadorAtasco = 0f;

                return deseada;
            }

            return direccionEscape * Mathf.Min(rapidez, 3f);
        }

        temporizadorAtasco += Time.deltaTime;

        if (temporizadorAtasco >= tiempoDeteccion)
        {
            float distanciaRecorrida = Vector3.Distance(
                transform.position,
                posicionAnterior
            );

            if (distanciaRecorrida < distanciaMinima)
            {
                BuscarSalida();

                if (direccionEscape != Vector3.zero)
                {
                    atascado = true;
                    temporizadorEscape = duracionEscape;
                }
            }

            posicionAnterior = transform.position;
            temporizadorAtasco = 0f;
        }

        return deseada;
    }
    private void BuscarSalida()
    {
        direccionEscape = Vector3.zero;

        if (sensor == null)
            return;

        float mejorDistancia = 0f;
        float distanciaBusqueda = 4f;

        // Comprobamos 16 direcciones alrededor del NPC.
        for (int i = 0; i < 16; i++)
        {
            float angulo = i * 22.5f;

            Vector3 direccion = Quaternion.Euler(
                0f, angulo, 0f
            ) * transform.forward;

            float distanciaLibre = distanciaBusqueda;

            if (Physics.SphereCast(
                transform.position,
                controlador.radius,
                direccion,
                out RaycastHit impacto,
                distanciaBusqueda,
                sensor.capaObstaculos,
                QueryTriggerInteraction.Ignore))
            {
                distanciaLibre = impacto.distance;
            }

            if (distanciaLibre > mejorDistancia)
            {
                mejorDistancia = distanciaLibre;
                direccionEscape = direccion;
            }
        }

        if (mejorDistancia < 0.5f)
            direccionEscape = Vector3.zero;
    }

    private void Update()
    {
        if (comportamiento == null) return;

        float dt = Time.deltaTime;
        Vector3 deseada = comportamiento.CalcularVelocidadDeseada();

        if (sensor != null)
            deseada = sensor.Esquivar(deseada);

        deseada = ComprobarAtasco(deseada);

        velocidadActual = Vector3.MoveTowards(
            velocidadActual, deseada, aceleracion * dt
        );

        controlador.Move(velocidadActual * dt);

        if (velocidadActual.sqrMagnitude > 0.001f)
        {
            Quaternion rumbo = Quaternion.LookRotation(velocidadActual);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, rumbo, giroPorSegundo * dt
            );
        }
    }
    private void OnDrawGizmos()
    {
        if (!atascado)
            return;

        Gizmos.color = Color.black;

        Gizmos.DrawWireSphere(
            transform.position,
            0.8f
        );

        Gizmos.DrawRay(
            transform.position,
            direccionEscape * 4f
        );
    }
}

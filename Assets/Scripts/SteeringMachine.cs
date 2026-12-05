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

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();

        if (controlador == null)
        {
            Debug.LogError($"{name} necesita un Character Controller en el mismo objeto.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (comportamiento == null) return;

        float dt = Time.deltaTime;
        Vector3 deseada = comportamiento.CalcularVelocidadDeseada();

        if (sensor != null)
            deseada = sensor.Esquivar(deseada);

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
}

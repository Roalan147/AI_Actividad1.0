using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ObstaculoMovil : MonoBehaviour
{
    public enum EjeMovimiento
    {
        X,
        Z
    }

    [Header("Configuracion del movimiento")]
    public EjeMovimiento eje = EjeMovimiento.Z;

    [Min(0f)] public float amplitud = 2.5f;
    [Min(0f)] public float frecuencia = 0.25f;

    private Rigidbody cuerpo;
    private Vector3 centro;

    public Vector3 CentroRecorrido => centro;

    public Vector3 DireccionMovimiento =>
        eje == EjeMovimiento.X
        ? Vector3.right
        : Vector3.forward;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody>();

        cuerpo.isKinematic = true;
        cuerpo.useGravity = false;

        centro = cuerpo.position;
    }

    private void FixedUpdate()
    {
        float fase = 2f * Mathf.PI * frecuencia * Time.fixedTime;

        float desplazamiento =
            Mathf.Sin(fase) * amplitud;

        cuerpo.MovePosition(
            centro + DireccionMovimiento * desplazamiento
        );
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origen = Application.isPlaying
            ? centro
            : transform.position;

        Vector3 inicio =
            origen - DireccionMovimiento * amplitud;

        Vector3 final =
            origen + DireccionMovimiento * amplitud;

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(inicio, final);

        Gizmos.DrawWireSphere(inicio, 0.25f);
        Gizmos.DrawWireSphere(final, 0.25f);
    }
}

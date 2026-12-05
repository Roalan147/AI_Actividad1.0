using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ObstaculoMovil : MonoBehaviour
{
    [Min(0f)] public float amplitud = 2.5f;
    [Min(0f)] public float frecuencia = 0.25f;

    private Rigidbody cuerpo;
    private Vector3 centro;
    public Vector3 CentroRecorrido => centro;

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
        float desplazamiento = Mathf.Sin(fase) * amplitud;

        cuerpo.MovePosition(centro + Vector3.forward * desplazamiento);
    }
}

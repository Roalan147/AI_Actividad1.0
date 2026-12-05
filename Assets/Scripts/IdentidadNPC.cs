using System.Collections.Generic;
using UnityEngine;

public enum RolNPC
{
    Victima,
    Policia,
    Asesino
}

[DisallowMultipleComponent]
public class IdentidadNPC : MonoBehaviour
{
    public RolNPC rol;

    private static readonly List<IdentidadNPC> activos = new List<IdentidadNPC>();
    public static IReadOnlyList<IdentidadNPC> Activos => activos;

    private void OnEnable()
    {
        activos.Add(this);
    }

    private void OnDisable()
    {
        activos.Remove(this);
    }
}

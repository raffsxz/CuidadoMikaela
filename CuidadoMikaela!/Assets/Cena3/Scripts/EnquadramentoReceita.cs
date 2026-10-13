using UnityEngine;

[RequireComponent(typeof(Camera))]
public class EnquadramentoReceita : MonoBehaviour
{
    private Camera cameraCena;
    private void Awake() { cameraCena = GetComponent<Camera>(); }
    private void LateUpdate() { cameraCena.orthographicSize = Mathf.Max(6, 10.67f / cameraCena.aspect); }
}

using UnityEngine;

[RequireComponent(typeof(Camera))]
public class EnquadramentoDialogo : MonoBehaviour
{
    private Camera cam;
    private void Awake() { cam = GetComponent<Camera>(); }
    private void LateUpdate()
    {
        cam.orthographicSize = Mathf.Max(5.4f, 9.6f / Mathf.Max(.1f, cam.aspect));
    }
}

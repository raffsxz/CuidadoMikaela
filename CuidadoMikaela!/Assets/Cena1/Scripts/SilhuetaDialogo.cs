using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class SilhuetaDialogo : MonoBehaviour
{
    private Image imagem;
    private Image[] partes;
    private void Awake() { imagem = GetComponent<Image>(); partes = GetComponentsInChildren<Image>(); }
    private void LateUpdate()
    {
        foreach (var parte in partes)
        {
            if (parte == imagem) continue;
            parte.enabled = imagem.enabled; parte.color = imagem.color;
        }
    }
}

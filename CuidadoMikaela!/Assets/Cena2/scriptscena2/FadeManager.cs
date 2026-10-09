using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public Image imagemFade;
    public float duracaoFade = 1f; 

    void Start()
    {
   
        StartCoroutine(FazerFadeIn());
    }

    public IEnumerator FazerFadeIn()
    {
        float tempo = 0;
        Color cor = imagemFade.color;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;
            
            cor.a = Mathf.Lerp(1f, 0f, tempo / duracaoFade);
            imagemFade.color = cor;
            yield return null;
        }

        cor.a = 0f;
        imagemFade.color = cor;
    }

    public IEnumerator FazerFadeOut()
    {
        float tempo = 0;
        Color cor = imagemFade.color;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;
      
            cor.a = Mathf.Lerp(0f, 1f, tempo / duracaoFade);
            imagemFade.color = cor;
            yield return null;
        }

        cor.a = 1f;
        imagemFade.color = cor;
    }
}

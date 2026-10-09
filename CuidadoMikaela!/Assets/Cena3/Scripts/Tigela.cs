using UnityEngine;

public class Tigela : MonoBehaviour
{
    [Header("Sprites da Tigela")]
    public Sprite spriteTigelaVazia;
    public Sprite spriteComFarinha;
    public Sprite spriteComAcucar;
    public Sprite spriteComOvo;

    [Header("Efeitos Visuais")]
    public ParticleSystem efeitoPoeiraFarinha;

    private SpriteRenderer spriteRenderer;
    private Vector2 tamanhoOriginalEmPixels;
    private int passoAtualDaReceita = 1;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer.sprite != null)
        {
            tamanhoOriginalEmPixels = spriteRenderer.sprite.rect.size;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Comida"))
        {
            string nomeObjeto = collision.gameObject.name;
            Sprite novoSprite = null;
            bool ingredienteCorreto = false;
            bool ehFarinha = false;

            // --- PASSO 1: SÓ ACEITA FARINHA ---
            if (passoAtualDaReceita == 1)
            {
                if (nomeObjeto.Contains("Farinha"))
                {
                    novoSprite = spriteComFarinha;
                    ingredienteCorreto = true;
                    ehFarinha = true;
                    passoAtualDaReceita = 2;
                }
            }
            // --- PASSO 2: SÓ ACEITA AÇÚCAR ---
            else if (passoAtualDaReceita == 2)
            {
                if (nomeObjeto.Contains("Acucar"))
                {
                    novoSprite = spriteComAcucar;
                    ingredienteCorreto = true;
                    passoAtualDaReceita = 3;
                }
            }
            // --- PASSO 3: SÓ ACEITA OVO ---
            else if (passoAtualDaReceita == 3)
            {
                if (nomeObjeto.Contains("Ovo"))
                {
                    novoSprite = spriteComOvo;
                    ingredienteCorreto = true;
                    passoAtualDaReceita = 4;
                }
            }

            // Se o ingrediente for o correto na ordem:
            if (ingredienteCorreto && novoSprite != null)
            {
                AplicarSpriteComTamanhoCorreto(novoSprite);

                if (ehFarinha && efeitoPoeiraFarinha != null)
                {
                    efeitoPoeiraFarinha.Play();
                }

                Destroy(collision.gameObject);
            }
            else
            {
                // CORREÇÃO DEFINITIVA DO ERRO: Pega o script 'ArrastarComida' correto para voltar ao lar!
                ArrastarComida scriptArrastar = collision.GetComponent<ArrastarComida>();
                if (scriptArrastar != null)
                {
                    scriptArrastar.VoltarParaOLugar();
                }
            }
        }
    }

    void AplicarSpriteComTamanhoCorreto(Sprite novoSprite)
    {
        spriteRenderer.sprite = novoSprite;

        float diferencaX = tamanhoOriginalEmPixels.x / novoSprite.rect.size.x;
        float diferencaY = tamanhoOriginalEmPixels.y / novoSprite.rect.size.y;

        transform.localScale = new Vector3(
            transform.localScale.x * diferencaX,
            transform.localScale.y * diferencaY,
            transform.localScale.z
        );

        tamanhoOriginalEmPixels = novoSprite.rect.size;
    }
}
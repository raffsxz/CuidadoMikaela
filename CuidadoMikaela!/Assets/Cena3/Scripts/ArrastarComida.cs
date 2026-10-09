using UnityEngine;

public class ArrastarComida : MonoBehaviour
{
    private bool estaArrastando = false;
    private Vector3 offset;
    private Collider2D meuCollider;

    private Vector3 posicaoInicial;
    private Rigidbody2D rb;

    void Start()
    {
        meuCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        // Salva onde o ingrediente deve morar no cenário
        posicaoInicial = transform.position;

        // Garante que o jogo comece com ele parado e flutuando
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }
    }

    void Update()
    {
        // Detecta quando clica com o botão esquerdo do mouse
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 posicaoMouse = ObterPosicaoMouseEm2D();
            RaycastHit2D hit = Physics2D.Raycast(posicaoMouse, Vector2.zero);

            if (hit.collider != null && hit.collider == meuCollider)
            {
                estaArrastando = true;

                if (rb != null)
                {
                    rb.bodyType = RigidbodyType2D.Kinematic;
                    rb.linearVelocity = Vector2.zero;
                }

                offset = transform.position - posicaoMouse;
            }
        }

        // Enquanto estiver segurando o clique, move o objeto acompanhando o mouse
        if (estaArrastando)
        {
            Vector3 posicaoMouse = ObterPosicaoMouseEm2D();
            transform.position = posicaoMouse + offset;

            if (rb != null) rb.linearVelocity = Vector2.zero;
        }

        // NOVO: Soltou o botão do mouse em QUALQUER LUGAR do ar
        if (Input.GetMouseButtonUp(0))
        {
            if (estaArrastando)
            {
                estaArrastando = false;

                // CORREÇÃO: Em vez de cair, ele volta para a base dele e continua flutuando!
                VoltarParaOLugar();
            }
        }
    }

    private Vector3 ObterPosicaoMouseEm2D()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 pontoNoMundo = Camera.main.ScreenToWorldPoint(mousePos);
        pontoNoMundo.z = transform.position.z;
        return pontoNoMundo;
    }

    // Função única e segura de retorno ao lar (chamada por este script ou pela tigela)
    public void VoltarParaOLugar()
    {
        estaArrastando = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            // Trava o corpo em Kinematic para remover o peso de vez!
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        // Teleporta o ingrediente de volta de onde ele veio instantaneamente
        transform.position = posicaoInicial;
        Debug.Log(gameObject.name + " retornou à base e está flutuando em segurança.");
    }
}
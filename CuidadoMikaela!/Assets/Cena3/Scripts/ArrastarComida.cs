using UnityEngine;

public class ArrastarComida : MonoBehaviour
{
    private bool estaArrastando = false;
    private Vector3 offset;
    private Collider2D meuCollider;

    void Start()
    {
        meuCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        // Detecta quando clica com o botão esquerdo do mouse
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 posicaoMouse = ObterPosicaoMouseEm2D();

            // Dispara um raio exatamente onde o mouse clicou para ver se atingiu ESTE objeto
            RaycastHit2D hit = Physics2D.Raycast(posicaoMouse, Vector2.zero);

            if (hit.collider != null && hit.collider == meuCollider)
            {
                estaArrastando = true;
                offset = transform.position - posicaoMouse;
            }
        }

        // Enquanto estiver segurando o clique, move o objeto
        if (estaArrastando)
        {
            Vector3 posicaoMouse = ObterPosicaoMouseEm2D();
            transform.position = posicaoMouse + offset;
        }

        // Soltou o botão do mouse
        if (Input.GetMouseButtonUp(0))
        {
            estaArrastando = false;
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
}

using UnityEngine;
using UnityEngine.UI;

public class AreaEntregaCaminhao : MonoBehaviour
{
    public CaixaTipo tipoAceito;

    public float tempoMaximo = 45f;
    private float tempoAtual;

    public Text textoTempo;
    public Text textoMensagem;

    public GameManager gameManager;

    [Header("Visual da Area")]
    public Renderer renderArea;
    public Color corVerde = Color.green;
    public Color corAmarela = Color.yellow;
    public Color corVermelha = Color.red;

    public float limiteAmarelo = 20f;
    public float limiteVermelho = 10f;

    void Start()
    {
        tempoAtual = tempoMaximo;
        AtualizarTexto();
        AtualizarCorArea();
    }

    void Update()
    {
        if (gameManager != null && gameManager.JogoTerminou())
            return;

        tempoAtual -= Time.deltaTime;

        if (tempoAtual < 0)
            tempoAtual = 0;

        AtualizarTexto();
        AtualizarCorArea();

        if (tempoAtual <= 0)
        {
            if (gameManager != null)
            {
                gameManager.PerderJogo("Você perdeu! O tempo acabou para o caminhão: " + tipoAceito);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        TentarReceberCaixa(other);
    }

    void OnTriggerStay(Collider other)
    {
        TentarReceberCaixa(other);
    }

    void TentarReceberCaixa(Collider other)
    {
        if (gameManager != null && gameManager.JogoTerminou())
            return;

        CaixaItem caixa = other.GetComponentInParent<CaixaItem>();

        if (caixa == null)
            return;

        if (caixa.EstaSendoCarregada)
            return;

        if (caixa.FoiEntregue)
            return;

        if (caixa.tipo == tipoAceito)
        {
            caixa.MarcarComoEntregue();

            tempoAtual = tempoMaximo;
            AtualizarTexto();
            AtualizarCorArea();

            if (textoMensagem != null)
            {
                textoMensagem.text = "Entrega correta: " + tipoAceito;
            }

            if (gameManager != null)
            {
                gameManager.RegistrarEntregaCorreta(caixa.tipo);
            }

            Destroy(caixa.gameObject);
        }
        else
        {
            if (gameManager != null)
            {
                gameManager.PerderJogo(
                    "Você perdeu! Colocou uma caixa " + caixa.tipo +
                    " no caminhão de " + tipoAceito + "."
                );
            }
        }
    }

    void AtualizarTexto()
    {
        if (textoTempo != null)
        {
            textoTempo.text = tipoAceito + ": " + Mathf.CeilToInt(tempoAtual) + "s";
        }
    }

    void AtualizarCorArea()
    {
        if (renderArea == null)
            return;

        Color corAtual = corVerde;

        if (tempoAtual <= limiteVermelho)
        {
            corAtual = corVermelha;
        }
        else if (tempoAtual <= limiteAmarelo)
        {
            corAtual = corAmarela;
        }
        else
        {
            corAtual = corVerde;
        }

        renderArea.material.color = corAtual;

        // brilho opcional
        renderArea.material.EnableKeyword("_EMISSION");
        renderArea.material.SetColor("_EmissionColor", corAtual * 1.5f);
    }
}
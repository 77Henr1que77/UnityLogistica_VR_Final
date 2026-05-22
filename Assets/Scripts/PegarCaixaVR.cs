using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class PegarCaixaVR : MonoBehaviour, IPointerDownHandler
{
    public Transform cameraVR;

    public float distanciaPegar = 8f;
    public float anguloVisao = 45f;

    public float distanciaNaMao = 1.5f;
    public float alturaNaMao = -0.4f;

    public LayerMask layerCaixas;

    [Header("Botao")]
    public Text textoBotao;

    private CaixaItem caixaAtual;
    private CaixaItem caixaMirada;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        if (textoBotao == null)
        {
            textoBotao = GetComponentInChildren<Text>();
        }
    }

    void Start()
    {
        AtualizarVisualBotao();
    }

    void Update()
    {
        if (caixaAtual != null)
        {
            Vector3 posicaoNaFrente = cameraVR.position
                                      + cameraVR.forward * distanciaNaMao
                                      + cameraVR.up * alturaNaMao;

            caixaAtual.transform.position = posicaoNaFrente;
            caixaAtual.transform.rotation = Quaternion.LookRotation(cameraVR.forward);

            caixaMirada = null;
        }
        else
        {
            caixaMirada = EncontrarCaixaNaFrente();
        }

        AtualizarVisualBotao();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (caixaAtual == null)
        {
            if (caixaMirada != null)
            {
                caixaAtual = caixaMirada;
                caixaAtual.Pegar();
                caixaMirada = null;
            }
        }
        else
        {
            SoltarCaixa();
        }

        AtualizarVisualBotao();
    }

    CaixaItem EncontrarCaixaNaFrente()
    {
        Collider[] objetos = Physics.OverlapSphere(
            cameraVR.position,
            distanciaPegar,
            layerCaixas,
            QueryTriggerInteraction.Ignore
        );

        CaixaItem melhorCaixa = null;
        float melhorPontuacao = -999f;

        foreach (Collider col in objetos)
        {
            CaixaItem caixa = col.GetComponentInParent<CaixaItem>();

            if (caixa == null)
                continue;

            if (caixa.EstaSendoCarregada)
                continue;

            Vector3 direcaoParaCaixa = caixa.transform.position - cameraVR.position;
            float distancia = direcaoParaCaixa.magnitude;

            direcaoParaCaixa.Normalize();

            float angulo = Vector3.Angle(cameraVR.forward, direcaoParaCaixa);

            if (angulo > anguloVisao)
                continue;

            float pontuacao = 100f - distancia - angulo;

            if (pontuacao > melhorPontuacao)
            {
                melhorPontuacao = pontuacao;
                melhorCaixa = caixa;
            }
        }

        return melhorCaixa;
    }

    void SoltarCaixa()
    {
        caixaAtual.Soltar();
        caixaAtual = null;
    }

    void AtualizarVisualBotao()
    {
        bool deveAparecer = caixaAtual != null || caixaMirada != null;

        canvasGroup.alpha = deveAparecer ? 1f : 0f;
        canvasGroup.interactable = deveAparecer;
        canvasGroup.blocksRaycasts = deveAparecer;

        if (textoBotao != null)
        {
            if (caixaAtual != null)
            {
                textoBotao.text = "Soltar";
            }
            else
            {
                textoBotao.text = "Pegar";
            }
        }
    }
}
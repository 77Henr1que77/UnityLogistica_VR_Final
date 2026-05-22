using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Telas")]
    public GameObject telaInicio;
    public GameObject telaTutorial;
    public GameObject telaGameOver;
    public GameObject telaVitoria;

    public Text textoGameOver;
    public Text textoVitoria;

    [Header("Vitória")]
    public int entregasNecessarias = 3;

    private int entregasCorretas = 0;
    private bool venceu = false;

    [Header("Tutorial")]
    public Text textoTituloTutorial;
    public Text textoConteudoTutorial;
    public Text textoBotaoTutorial;

    private int etapaTutorial = 0;

    [Header("Player")]
    public Transform cameraRig;
    public Transform pontoInicio;
    public Transform pontoDeposito;

    [Header("Objetos do jogo")]
    public GameObject botaoAndar;
    public GameObject botaoPegar;
    public GameObject[] objetosGameplay;

    private bool jogoTerminou = false;
    private bool jogoIniciado = false;

    void Start()
    {
        Time.timeScale = 1f;

        jogoTerminou = false;
        jogoIniciado = false;
        etapaTutorial = 0;

        if (cameraRig != null && pontoInicio != null)
        {
            cameraRig.position = pontoInicio.position;
            cameraRig.rotation = pontoInicio.rotation;
        }

        if (telaInicio != null)
            telaInicio.SetActive(true);

        if (telaTutorial != null)
            telaTutorial.SetActive(false);

        if (telaGameOver != null)
            telaGameOver.SetActive(false);

        if (telaVitoria != null)
            telaVitoria.SetActive(false);

        if (botaoAndar != null)
            botaoAndar.SetActive(false);

        if (botaoPegar != null)
            botaoPegar.SetActive(false);

        foreach (GameObject obj in objetosGameplay)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    public void Jogar()
    {
        if (telaInicio != null)
            telaInicio.SetActive(false);

        if (telaTutorial != null)
            telaTutorial.SetActive(true);

        etapaTutorial = 0;
        AtualizarTutorial();
    }

    public void ProximoTutorial()
    {
        etapaTutorial++;

        if (etapaTutorial > 6)
        {
            ComecarJogoDepoisDoTutorial();
        }
        else
        {
            AtualizarTutorial();
        }
    }

    void AtualizarTutorial()
    {
        if (textoTituloTutorial == null || textoConteudoTutorial == null)
            return;

        if (etapaTutorial == 0)
        {
            textoTituloTutorial.text = "Bem-vindo!";
            textoConteudoTutorial.text =
                "Neste jogo, você trabalha em um depósito usando realidade virtual.\n" +
                "Seu objetivo é pegar as caixas da esteira e entregar no caminhão correto.";
        }
        else if (etapaTutorial == 1)
        {
            textoTituloTutorial.text = "Tipos de caixas";
            textoConteudoTutorial.text =
                "Existem 3 tipos de caixas:\n" +
                "• Inflamável\n" +
                "• Tóxica\n" +
                "• Frágil\n";
        }
        else if (etapaTutorial == 2)
        {
            textoTituloTutorial.text = "Tipos de caixas";
            textoConteudoTutorial.text =
                "Cada caminhão aceita apenas um tipo de caixa.";
        }
        else if (etapaTutorial == 3)
        {
            textoTituloTutorial.text = "Como jogar";
            textoConteudoTutorial.text =
                "Olhe para uma caixa e aperte o botão PEGAR.\n";
        }
        else if (etapaTutorial == 4)
        {
            textoTituloTutorial.text = "Como jogar";
            textoConteudoTutorial.text =
                "Depois leve a caixa até a área correta do caminhão e aperte SOLTAR.";
        }
        else if (etapaTutorial == 5)
        {
            textoTituloTutorial.text = "Cuidado com o tempo!";
            textoConteudoTutorial.text =
                "Cada área tem um tempo limite.\n" +
                "Se o tempo acabar, você perde.";
        }
        else if (etapaTutorial == 6)
        {
            textoTituloTutorial.text = "Cuidado com o tempo!";
            textoConteudoTutorial.text =
                "Se entregar a caixa no caminhão errado, você também perde.\n" +
                "Boa sorte!";
        }

        if (textoBotaoTutorial != null)
        {
            if (etapaTutorial == 6)
                textoBotaoTutorial.text = "Começar";
            else
                textoBotaoTutorial.text = "Próximo";
        }
    }

    void ComecarJogoDepoisDoTutorial()
    {
        Time.timeScale = 1f;

        jogoIniciado = true;
        jogoTerminou = false;

        if (telaTutorial != null)
            telaTutorial.SetActive(false);

        if (telaInicio != null)
            telaInicio.SetActive(false);

        if (telaGameOver != null)
            telaGameOver.SetActive(false);

        if (telaVitoria != null)
            telaVitoria.SetActive(false);

        CharacterController controller = null;

        if (cameraRig != null)
            controller = cameraRig.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        if (cameraRig != null && pontoDeposito != null)
        {
            cameraRig.position = pontoDeposito.position;
            cameraRig.rotation = pontoDeposito.rotation;
        }

        if (controller != null)
            controller.enabled = true;

        foreach (GameObject obj in objetosGameplay)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        if (botaoAndar != null)
            botaoAndar.SetActive(true);

        if (botaoPegar != null)
            botaoPegar.SetActive(true);

        Debug.Log("Jogo começou depois do tutorial.");
    }

    public void PerderJogo(string motivo)
    {
        if (jogoTerminou)
            return;

        jogoTerminou = true;

        if (textoGameOver != null)
            textoGameOver.text = motivo;

        if (telaGameOver != null)
            telaGameOver.SetActive(true);

        Time.timeScale = 0f;
    }

    public bool JogoTerminou()
    {
        return jogoTerminou;
    }

    public bool JogoIniciado()
    {
        return jogoIniciado;
    }

    public void RegistrarEntregaCorreta(CaixaTipo tipo)
    {
        if (jogoTerminou || venceu)
            return;

        entregasCorretas++;

        Debug.Log("Entregas corretas: " + entregasCorretas);

        VerificarVitoria();
    }

    void VerificarVitoria()
    {
        if (entregasCorretas >= entregasNecessarias)
        {
            VencerJogo();
        }
    }

    void VencerJogo()
    {
        venceu = true;
        jogoTerminou = true;

        if (textoVitoria != null)
        {
            textoVitoria.text =
                "Parabéns!\n\n" +
                "Você entregou a caixa corretamente!\n\n" +
                "Você venceu o jogo!";
        }

        if (telaVitoria != null)
        {
            telaVitoria.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void Recomecar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Sair()
    {
        Time.timeScale = 1f;
        Application.Quit();

        Debug.Log("Saiu do jogo");
    }
}
using System.Collections;
using UnityEngine;

public class SpawnerCaixa : MonoBehaviour
{
    public GameObject prefabCaixa;
    public Transform pontoSpawn;
    public float tempoRespawn = 10f;

    private bool aguardandoRespawn = false;

    void Start()
    {
        SpawnarCaixa();
    }

    public void AvisarCaixaFoiPega()
    {
        if (!aguardandoRespawn)
        {
            StartCoroutine(RespawnDepoisDeTempo());
        }
    }

    IEnumerator RespawnDepoisDeTempo()
    {
        aguardandoRespawn = true;

        yield return new WaitForSeconds(tempoRespawn);

        SpawnarCaixa();

        aguardandoRespawn = false;
    }

    void SpawnarCaixa()
    {
        if (prefabCaixa == null)
        {
            Debug.LogWarning("Prefab da caixa não foi configurado no Spawner.");
            return;
        }

        Transform ponto = pontoSpawn != null ? pontoSpawn : transform;

        GameObject novaCaixa = Instantiate(prefabCaixa, ponto.position, ponto.rotation);

        CaixaItem item = novaCaixa.GetComponent<CaixaItem>();

        if (item != null)
        {
            item.spawnerDono = this;
        }
    }
}
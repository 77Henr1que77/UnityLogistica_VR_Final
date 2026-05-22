using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class CaixaItem : MonoBehaviour
{
    public CaixaTipo tipo;

    public bool EstaSendoCarregada { get; private set; }
    public bool FoiEntregue { get; private set; }

    public SpawnerCaixa spawnerDono;

    private Rigidbody rb;
    private Collider[] colliders;
    private bool jaAvisouSpawner = false;

    public void MarcarComoEntregue()
    {
        FoiEntregue = true;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
    }

    public void Pegar()
    {
        EstaSendoCarregada = true;

        rb.isKinematic = true;
        rb.useGravity = false;

        foreach (Collider col in colliders)
        {
            col.isTrigger = true;
        }

        if (!jaAvisouSpawner && spawnerDono != null)
        {
            jaAvisouSpawner = true;
            spawnerDono.AvisarCaixaFoiPega();
        }
    }

    public void Soltar()
    {
        EstaSendoCarregada = false;

        foreach (Collider col in colliders)
        {
            col.isTrigger = false;
        }

        rb.isKinematic = false;
        rb.useGravity = true;
    }
}
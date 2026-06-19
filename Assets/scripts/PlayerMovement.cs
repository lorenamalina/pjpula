using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    [Header("UI Referinte")]
    public TMP_InputField inputComenzi;

    [Header("Limitele Extreme ale Hartii")]
    public float limitaStanga = -6f;
    public float limitaDreapta = 6f;
    public float limitaJos = -4f;
    public float limitaSus = 15f;

    [Header("Setari Detectare Obstacole Interne")]
    public float razaDeVerificare = 0.2f;
    public LayerMask layerObstacole;

    [Header("Setari Moarte")]
    public LayerMask layerMortale;
    private bool esteMort = false;

    [Header("Sword")]
    public GameObject swordPrefab;

    [Header("Shield")]
    public float durataShield = 3f;
    private bool shieldActiv = false;

    private string[] prefixeValide = new string[]
    {
        "r", "ri", "rig", "righ", "right",
        "l", "le", "lef", "left",
        "u", "up",
        "d", "do", "dow", "down",
        "s", "sw", "swo", "swor", "sword",
        "sh", "shi", "shie", "shiel", "shield"
    };

    void Start()
    {
        if (inputComenzi != null)
        {
            inputComenzi.Select();
            inputComenzi.ActivateInputField();
        }
    }

    void Update()
    {
        if (!esteMort)
            VerificaDacaAMurit(transform.position);

        if (inputComenzi == null) return;

        string textBrut = inputComenzi.text;
        if (string.IsNullOrEmpty(textBrut)) return;

        string comanda = textBrut.Replace("\u200B", "").ToLower().Trim();
        if (string.IsNullOrEmpty(comanda)) return;

        Debug.Log("[UPDATE] comanda: '" + comanda + "'");

        bool comandaGasita = false;
        switch (comanda)
        {
            case "right": IncearcaSaMute(1, 0); comandaGasita = true; break;
            case "left": IncearcaSaMute(-1, 0); comandaGasita = true; break;
            case "up": IncearcaSaMute(0, 1); comandaGasita = true; break;
            case "down": IncearcaSaMute(0, -1); comandaGasita = true; break;
            case "sword": AruncaSabia(); comandaGasita = true; break;
            case "shield": ActiveazaShield(); comandaGasita = true; break;
        }

        if (comandaGasita)
        {
            Debug.Log("[SUCCES] Comanda executata: " + comanda);
            inputComenzi.text = "";
            inputComenzi.Select();
            inputComenzi.ActivateInputField();
            return;
        }

        bool esteValid = false;
        foreach (string prefix in prefixeValide)
        {
            if (comanda == prefix) { esteValid = true; break; }
        }

        if (!esteValid)
        {
            inputComenzi.text = "";
            inputComenzi.Select();
            inputComenzi.ActivateInputField();
        }
    }

    void AruncaSabia()
    {
        if (swordPrefab == null) { Debug.LogError("[SWORD] swordPrefab nu e setat!"); return; }
        // Spawn-am sabia 1 unitate mai sus ca sa nu loveasca playerul
        Vector3 spawnPos = new Vector3(transform.position.x, transform.position.y + 1f, 0);
        Instantiate(swordPrefab, spawnPos, Quaternion.identity);
        Debug.Log("[SWORD] Sabie aruncata!");
    }

    void ActiveazaShield()
    {
        if (!shieldActiv)
        {
            shieldActiv = true;
            gameObject.layer = LayerMask.NameToLayer("Default");
            GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.3f);
            Debug.Log("[SHIELD] Shield activ!");
            Invoke("DeactiveazaShield", durataShield);
        }
    }

    void DeactiveazaShield()
    {
        shieldActiv = false;
        gameObject.layer = LayerMask.NameToLayer("Player");
        GetComponent<SpriteRenderer>().color = Color.white;
        Debug.Log("[SHIELD] Shield oprit!");
    }

    public void PrimesteDmg()
    {
        if (!shieldActiv) Moarte();
    }

    public void IncearcaSaMute(float mutareX, float mutareY)
    {
        if (esteMort) return;

        Vector2 pozitieTinta = new Vector2(transform.position.x + mutareX, transform.position.y + mutareY);
        Collider2D obstacol = Physics2D.OverlapCircle(pozitieTinta, 0.1f, layerObstacole);

        if (obstacol == null)
        {
            transform.position = pozitieTinta;
            VerificaDacaAMurit(pozitieTinta);
        }
    }

    void VerificaDacaAMurit(Vector2 pozitie)
    {
        if (shieldActiv) return;
        Collider2D capcana = Physics2D.OverlapCircle(pozitie, 0.1f, layerMortale);
        if (capcana != null) Moarte();
    }

    void Moarte()
    {
        esteMort = true;
        Debug.Log("GAME OVER!");
        Time.timeScale = 0f;
        GetComponent<SpriteRenderer>().color = Color.red;
    }
}
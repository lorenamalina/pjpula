using UnityEngine;
using System.Collections;

public class Spikes : MonoBehaviour
{
    public float timpSchimbare = 2f;
    public bool suntRidicate = false;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D colider;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        colider = GetComponent<BoxCollider2D>();
        StartCoroutine(CiclulCapcanei());
    }

    IEnumerator CiclulCapcanei()
    {
        while (true)
        {
            yield return new WaitForSeconds(timpSchimbare);
            suntRidicate = !suntRidicate;

            if (suntRidicate)
            {
                spriteRenderer.color = Color.white; // Vizibile
                colider.enabled = true;             // Pot lovi jucătorul
            }
            else
            {
                spriteRenderer.color = new Color(1, 1, 1, 0.3f); // Transparente (ascunse)
                colider.enabled = false;                         // Sigure
            }
        }
    }

    // Asta se apelează când jucătorul calcă pe ele
    private void OnTriggerEnter2D(Collider2D altObiect)
    {
        // Asigură-te că playerul tău are tag-ul "Player" în Inspector sus de tot!
        if (altObiect.CompareTag("Player"))
        {
            Debug.Log("Ai murit în țepușe!");
            // Aici vom pune mai târziu codul de resetare a nivelului
        }
    }
}
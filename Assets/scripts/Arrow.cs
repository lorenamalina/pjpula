using UnityEngine;

public class Arrow : MonoBehaviour
{
    [Header("Setări Viteză")]
    [Tooltip("Folosește + pentru a merge în Dreapta și - pentru Stânga")]
    public float vitezaOrizontala = 5f;

    [Tooltip("Folosește + pentru a merge în Sus și - pentru Jos")]
    public float vitezaVerticala = 0f;

    void Update()
    {
        // 1. Mutăm săgeata folosind ambele viteze
        // Folosim Space.World ca săgeata să meargă fix pe direcția aleasă, 
        // indiferent de cum este rotită imaginea ei.
        transform.Translate(new Vector3(vitezaOrizontala, vitezaVerticala, 0) * Time.deltaTime, Space.World);

        // 2. Verificăm dacă a ieșit de pe hartă pe ORICE direcție (stânga, dreapta, jos, sus)
        // Am pus limite mai mari (-15 și 15) ca să acopere toată harta ta
        if (transform.position.x <= -15f || transform.position.x >= 15f ||
            transform.position.y <= -10f || transform.position.y >= 20f)
        {
            Destroy(gameObject); // O distrugem ca să optimizăm jocul
        }
    }

    private void OnTriggerEnter2D(Collider2D altObiect)
    {
        // Distrugem săgeata dacă a atins fix Jucătorul
        if (altObiect.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
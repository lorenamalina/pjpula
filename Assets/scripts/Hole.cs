using UnityEngine;
using System.Collections;

public class Hole : MonoBehaviour
{
    public GameObject sageataPrefab; // Căsuța pentru săgeată
    public float timpIncarcare = 2f; // Trage o dată la 2 secunde

    void Start()
    {
        StartCoroutine(TrageSagetile());
    }

    IEnumerator TrageSagetile()
    {
        while (true)
        {
            yield return new WaitForSeconds(timpIncarcare);

            // Creează o clonă a săgeții exact la poziția și rotația găurii
            Instantiate(sageataPrefab, transform.position, transform.rotation);
        }
    }
}
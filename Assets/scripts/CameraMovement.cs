using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("Referințe")]
    public Transform jucator;

    [Header("Setări Mișcare")]
    // Cu cât valoarea este mai mare, cu atât camera este mai "leneșă" (recomandat: 0.1 - 0.3)
    public float smoothTime = 0.15f;

    // Offset-ul de 2 unități pentru a ține jucătorul pe linia 3 (Y jucător + 2 = Centru Cameră)
    public float offsetY = 2f;

    [Header("Limitele Nivelului")]
    // Bazat pe harta ta de 20 de pătrate care începe de la Y: -4
    // Limita jos 0 înseamnă că marginea de jos a camerei atinge Y: -4.5
    public float limitaJos = 0f;
    // Limita sus 11 înseamnă că marginea de sus a camerei atinge Y: 15.5
    public float limitaSus = 11f;

    // Variabilă internă necesară pentru funcția SmoothDamp (nu o modifica)
    private Vector3 vitezaCurenta = Vector3.zero;

    void LateUpdate()
    {
        if (jucator == null) return;

        // 1. Calculăm unde AR TREBUI să fie camera (Poziția Țintă)
        // X rămâne 0, Z rămâne -10, Y este poziția jucătorului + offset-ul de 2
        float tintaY = jucator.position.y + offsetY;

        // 2. Aplicăm limitele (Clamp) ca să nu vedem în afara hărții
        tintaY = Mathf.Clamp(tintaY, limitaJos, limitaSus);

        // 3. Creăm vectorul destinație
        Vector3 pozitieTinta = new Vector3(0, tintaY, -10f);

        // 4. Mișcăm camera lin de la poziția actuală la cea țintă
        // SmoothDamp calculează automat acea creștere de 0.5 sau cât e nevoie pentru fluiditate
        transform.position = Vector3.SmoothDamp(transform.position, pozitieTinta, ref vitezaCurenta, smoothTime);
    }
}
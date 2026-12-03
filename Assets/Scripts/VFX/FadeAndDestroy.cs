using System.Collections;
using UnityEngine;

public class FadeAndDestroy : MonoBehaviour
{
    public float stayDuration = 3f;   // Segundos que se queda visible al 100%
    public float fadeDuration = 1.5f; // Segundos que tarda en desaparecer

    void Start()
    {
        StartCoroutine(FadeRoutine());
    }

    IEnumerator FadeRoutine()
    {
        yield return new WaitForSeconds(stayDuration);

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            Material mat = rend.material; // Crea instancia propia para no afectar otros prefabs
            Color startColor = mat.color;
            float timer = 0f;

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(startColor.a, 0f, timer / fadeDuration);
                mat.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return null;
            }
        }

        Destroy(gameObject);
    }
}
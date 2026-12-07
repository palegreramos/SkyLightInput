using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CambiarSuave : MonoBehaviour
{
    [SerializeField] private Material skyboxDia, skyboxNoche;
    [SerializeField] private Light touchLight, dLight;
    [SerializeField,Min(0.1f)] private float fadeDuration = 4f;
    [SerializeField] private GameObject ghosts, pelota;
    [SerializeField] private TMP_Text texto;
    
    private bool cambiando = false;

    public bool Cambiando => cambiando;

    public void Cambiar(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && !cambiando)
        {
            cambiando = true;
            
            Material skyboxFinal = RenderSettings.skybox == skyboxDia ? skyboxNoche : skyboxDia;
            
            StartCoroutine(FadeSkybox(skyboxFinal));
        }
    }

    private IEnumerator FadeSkybox(Material skyboxFinal)
    {
        float t = 0f;

        // Fade out
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            texto.text = new string('.', 1 + (int)(t * 2) % 4);
            RenderSettings.skybox.SetFloat("_Exposure", Mathf.Lerp(1f, 0f, t / fadeDuration));
            yield return null;
        }

        RenderSettings.skybox = skyboxFinal;
       

        bool deDia = RenderSettings.skybox == skyboxDia;
        
        touchLight.enabled = !deDia;
        dLight.enabled = deDia;
        ghosts.SetActive(!deDia);
        pelota.SetActive(deDia);

        t = 0f;

        //Fade in
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            texto.text = new string('.', 1 + (int)(t * 2) % 4);
            RenderSettings.skybox.SetFloat("_Exposure", Mathf.Lerp(0f, 1f, t / fadeDuration));
            yield return null;
        }
        DynamicGI.UpdateEnvironment();
        texto.text = deDia ? "Good morning!" : "Good night!";
        cambiando = false;
    }
}
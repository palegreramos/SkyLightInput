using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CambiarSkyboxDayNight : MonoBehaviour
{

    [SerializeField] private Material skyboxDia, skyboxNoche;
    [SerializeField] private GameObject ghosts;
    [SerializeField] private GameObject pelota;
    [SerializeField] private Light touchLight, dLight;
    [SerializeField] private CambiarSuave cambiarSuave;
    [SerializeField] private TMP_Text texto;
    
    private void Start()
    {
        //Inicializamos en modo día
        RenderSettings.skybox = skyboxDia;
        RenderSettings.skybox.SetFloat("_Exposure", 1f);
        DynamicGI.UpdateEnvironment();
        pelota.SetActive(true);
        ghosts.SetActive(false);
        touchLight.enabled = false;
        dLight.enabled = true;
        texto.text = "Good morning!";
    }
    public void Cambiar(InputAction.CallbackContext ctx)
    {     
        print(ctx.phase);
        if (ctx.performed && !cambiarSuave.Cambiando)
        {
            //Cambiar de día a noche o viceversa
            RenderSettings.skybox = RenderSettings.skybox == skyboxDia ? skyboxNoche : skyboxDia;
            print($"Cambiando Skybox {RenderSettings.skybox}");
            print(RenderSettings.skybox);
            RenderSettings.skybox.SetFloat("_Exposure", 1f);
            DynamicGI.UpdateEnvironment();
            ghosts.SetActive(RenderSettings.skybox == skyboxNoche);
            pelota.SetActive(RenderSettings.skybox == skyboxDia);
            touchLight.enabled = RenderSettings.skybox == skyboxNoche;
            dLight.enabled = RenderSettings.skybox == skyboxDia;
            texto.text = RenderSettings.skybox == skyboxDia
                ? "Good morning!" : "Good night!";
        }
        
    }
}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Linterna : MonoBehaviour
{
    [SerializeField] private Light touchLight;

    public void CambiarLight(InputAction.CallbackContext ctx)
    {
      if (ctx.performed)
        touchLight.enabled = !touchLight.enabled;
      
        
    }
}

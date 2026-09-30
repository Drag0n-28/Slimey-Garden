using SlimeyGarden.Player;
using SlimeyGarden.Utilities;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] Image health;
    [SerializeField] Image stamina;
    [SerializeField] Image oxygen;
    [SerializeField] RectTransform healthTransform;
    [SerializeField] RectTransform staminaTransform;
    [SerializeField] RectTransform oxygenTransform;
    [SerializeField] float positionShift;
    [SerializeField] float HUDInterpolationSpeed;
    [SerializeField] float defaultHUDPos;
    private PlayerController controller;
    private PlayerMovement movement;

    private void Start()
    {
        controller = VitalComponents.Get<PlayerController>();
        movement = controller.GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        stamina.fillAmount = Mathf.Lerp(stamina.fillAmount, movement.stamina / movement.maxStamina, HUDInterpolationSpeed * Time.deltaTime);
        oxygen.fillAmount = Mathf.Lerp(oxygen.fillAmount, controller.oxygen / controller.maxOxygen, HUDInterpolationSpeed * Time.deltaTime);
        health.fillAmount = Mathf.Lerp(health.fillAmount, controller.health / controller.maxHealth, HUDInterpolationSpeed * Time.deltaTime);

        if (movement.stamina <= movement.maxStamina)
        {
            staminaTransform.anchoredPosition = new Vector2(staminaTransform.anchoredPosition.x, Mathf.Lerp(staminaTransform.anchoredPosition.y, defaultHUDPos + positionShift, HUDInterpolationSpeed * Time.deltaTime));
            stamina.color = Color.Lerp(stamina.color, new Color(stamina.color.r, stamina.color.g, stamina.color.b, 1), HUDInterpolationSpeed * Time.deltaTime);
        }
        else
        {
            staminaTransform.anchoredPosition = new Vector2(staminaTransform.anchoredPosition.x, Mathf.Lerp(staminaTransform.anchoredPosition.y, defaultHUDPos, HUDInterpolationSpeed * Time.deltaTime));
            stamina.color = Color.Lerp(stamina.color, new Color(stamina.color.r, stamina.color.g, stamina.color.b, 0), HUDInterpolationSpeed * Time.deltaTime);
        }

        if (controller.oxygen < controller.maxOxygen)
        {
            oxygenTransform.anchoredPosition = new Vector2(oxygenTransform.anchoredPosition.x, Mathf.Lerp(oxygenTransform.anchoredPosition.y, defaultHUDPos - positionShift, HUDInterpolationSpeed * Time.deltaTime));
            oxygen.color = Color.Lerp(oxygen.color, new Color(oxygen.color.r, oxygen.color.g, oxygen.color.b, 1), HUDInterpolationSpeed * Time.deltaTime);
        }
        else
        {
            oxygenTransform.anchoredPosition = new Vector2(oxygenTransform.anchoredPosition.x, Mathf.Lerp(oxygenTransform.anchoredPosition.y, defaultHUDPos, HUDInterpolationSpeed * Time.deltaTime));
            oxygen.color = Color.Lerp(oxygen.color, new Color(oxygen.color.r, oxygen.color.g, oxygen.color.b, 0), HUDInterpolationSpeed * Time.deltaTime);
        }
    }
}

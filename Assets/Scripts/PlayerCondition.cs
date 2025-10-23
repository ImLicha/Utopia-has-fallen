using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCondition : MonoBehaviour
{
    public float hunger = 100f;
    public float thirst = 100f;

    float interval = 5f;
    float cooldown = 0f;

    float damageFromCondition = 2f;

    [SerializeField] Slider hungerSlider;
    [SerializeField] Slider thirstSlider;

    private void Start()
    {
        hungerSlider.maxValue = hunger;
        thirstSlider.maxValue = thirst;
    }

    // Update is called once per frame
    void Update()
    {
        LowerHunger();
        LowerThirst();

        if (hunger < 30f || thirst < 30f)
        {
            cooldown += Time.deltaTime;
            if (cooldown > interval)
            {
                cooldown = 0f;
                GetComponent<Stats>().TakeDamage(damageFromCondition);
            }

            GetComponent<PlayerMovement>().walkSpeed = 1f;
            GetComponent<PlayerMovement>().runSpeed = 2.5f;
        }
        else
        {
            GetComponent<PlayerMovement>().walkSpeed = 2;
            GetComponent<PlayerMovement>().runSpeed = 5;
        }

        UpdateSliderValues();
    }

    private void UpdateSliderValues()
    {
        hungerSlider.value = hunger;
        thirstSlider.value = thirst;
    }

    void LowerHunger()
    {
        hunger -= Time.deltaTime/30;
    }

    void LowerThirst()
    {
        thirst -= Time.deltaTime/15;
    }

    public void IncreaseThirst(float amount)
    {
        thirst += amount;
    }

    public void IncreaseHunger(float amount)
    {
        hunger += amount;
    }
}

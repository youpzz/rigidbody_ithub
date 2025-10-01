using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float Health = 100f;
    [SerializeField] private Slider healthSlider;

    private float healthVelocity = 0;


    void Awake()
    {
        healthSlider.maxValue = 100;
    }

    void Update()
    {
        UpdateStatsBars();
    }
    public void TakeDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0) SceneManager.LoadScene(0);
    }

    void UpdateStatsBars()
    {
        float currentHealth = Mathf.SmoothDamp(healthSlider.value, Health, ref healthVelocity, 100 * Time.deltaTime);
        healthSlider.value = currentHealth;

    }
}

using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour, Observer
{
    [SerializeField] private Slider healthBar;

    void Start()
    {
        healthBar.value = 100;
        PlayerHealth.instance.subscribe(this);
    }

    public void NotifyHealthUpdate(int health)
    {
        healthBar.value = health;
    }
}

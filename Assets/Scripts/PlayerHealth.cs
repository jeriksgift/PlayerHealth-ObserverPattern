using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth instance;

    private void Awake()
    {
        instance = this;
    }

    [SerializeField]
    private int health = 100;
    
    private List<Observer> observers = new List<Observer>();

    public void subscribe(Observer observer)
    {
        observers.Add(observer);
    }
    public void unsubscribe(Observer observer)
    {
        observers.Remove(observer);
    }
    public void TakeDamage(int health)
    {
        this.health -= health;
        notifyObservers();
    }
    private void notifyObservers()
    {
        foreach (Observer observer in observers)
        {
            observer.NotifyHealthUpdate(health);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            TakeDamage(10);
            Debug.Log("Player took damage, current health: " + health);
        }
        if(health <= 0)
        {
            Debug.Log("Player is dead");
            Debug.Log("Restarting the game...");
            health = 100;
            notifyObservers();
        }
    }
}

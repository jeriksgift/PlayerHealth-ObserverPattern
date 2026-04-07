using UnityEngine;
public class SoundSystem : MonoBehaviour, Observer
{
    [SerializeField]
    private AudioSource hurt_Audio;
    void Start()
    {
        PlayerHealth.instance.subscribe(this);
    }
    public void NotifyHealthUpdate(int health)
    {
        hurt_Audio.Play();
    }
}

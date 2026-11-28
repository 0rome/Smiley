using UnityEngine;

public class Radio : InteractableBase
{
    [SerializeField] private AudioSource audioSource;

    private bool isPlaying = true;

    public override void Interact()
    {
        isPlaying = !isPlaying;

        audioSource.enabled = isPlaying;   
    }
}

using UnityEngine;

public abstract class HidebleBase : InteractableBase
{
    [Header("Audio")]
    [SerializeField] private AudioSource objectAudioSource;
    [SerializeField] private AudioClip hideClip;

    public override void Interact()
    {
        HidePlayer();

        if(objectAudioSource == null || hideClip == null) return;

        objectAudioSource.PlayOneShot(hideClip);
    }
    public abstract void HidePlayer();
}

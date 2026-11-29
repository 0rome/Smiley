using UnityEngine;

public abstract class HidebleBase : InteractableBase
{
    [Header("Audio")]
    [SerializeField] private AudioSource objectAudioSource;
    [SerializeField] private AudioClip hideClip;

    public bool PlayerInside { get; protected set; }

    protected virtual void Update()
    {
        if (PlayerInside && Input.GetKeyDown(KeyCode.Space))
        {
            Interact();
        }
    }

    public override void Interact()
    {
        if (isAnimating)
            return;

        HidePlayer();
    }

    protected bool isAnimating;

    public abstract void HidePlayer();

    protected void MakeHideSound()
    {
        if (objectAudioSource == null || hideClip == null)
            return;

        objectAudioSource.pitch = Random.Range(0.65f, 1.05f);
        objectAudioSource.PlayOneShot(hideClip);
    }
}
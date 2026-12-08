using UnityEngine;
using Zenject;

public abstract class HidebleBase : InteractableBase
{
    [Header("Audio")]
    [SerializeField] private AudioSource objectAudioSource;
    [SerializeField] private AudioClip hideClip;

    [Header("Enemy Search")]
    [SerializeField] private Transform enemySearchPoint;

    [Inject] protected PlayerHidingState playerHidingState;

    public Transform EnemySearchPoint => enemySearchPoint;

    public bool PlayerInside { get; protected set; }
    public bool IsPlayerHidingAnimation { get; protected set; }

    protected bool isAnimating;

    protected virtual void Update()
    {
        if (PlayerInside && Input.GetKeyDown(KeyCode.Space))
            Interact();
    }
    public virtual void SearchByEnemy()
    {
        Debug.Log($"SmileMan проверяет укрытие: {name}", this);
    }

    public override void Interact()
    {
        if (!isAnimating)
            HidePlayer();
    }

    public abstract void HidePlayer();

    protected void NotifyPlayerEntered()
    {
        playerHidingState.StartHiding(this);
    }

    protected void NotifyPlayerExited()
    {
        playerHidingState.StopHiding();
    }

    protected void MakeHideSound()
    {
        if (objectAudioSource == null || hideClip == null)
            return;

        objectAudioSource.pitch = Random.Range(0.65f, 1.05f);
        objectAudioSource.PlayOneShot(hideClip);
    }
}
using UnityEngine;
using Zenject;
using DG.Tweening;

public abstract class HidebleBase : InteractableBase
{
    [Header("Enemy Search Settings")]
    [Tooltip("Триггер анимации, если укрытие ПУСТОЕ")]
    [SerializeField] private string enemySearchTrigger = "LookUnderBed_1";

    [Tooltip("Имя состояния в Animator, если игрок ПОЙМАН внутри")]
    [SerializeField] private string enemyCatchState = "CatchUnderBed_1";

    [Header("Audio")]
    [SerializeField] private AudioSource objectAudioSource;
    [SerializeField] private AudioClip hideClip;

    [Header("Enemy Search")]
    [SerializeField] private Transform enemySearchPoint;

    [Inject] protected PlayerHidingState playerHidingState;
    [Inject] protected PlayerStateSwitcher playerStateSwitcher;
    [Inject] protected ScreenClueManager screenClueManager;

    public Transform EnemySearchPoint => enemySearchPoint;
    public string EnemySearchTrigger => enemySearchTrigger;
    public string EnemyCatchState => enemyCatchState;

    public bool PlayerInside { get; protected set; }
    public bool IsPlayerHidingAnimation { get; protected set; }

    protected bool isAnimating;
    protected bool isBeingSearchedByEnemy; // Блокируем выход игрока во время поимки

    protected virtual void Update()
    {
        // Игрок может выйти по Space, только если враг его прямо сейчас не достаёт
        if (PlayerInside && !isBeingSearchedByEnemy && Input.GetKeyDown(KeyCode.Space))
            Interact();
    }

    public virtual void SearchByEnemy()
    {
        Debug.Log($"SmileMan проверяет укрытие: {name}", this);

        if (PlayerInside)
        {
            isBeingSearchedByEnemy = true;
        }
    }

    public override void Interact()
    {
        if (!isAnimating && !isBeingSearchedByEnemy)
            HidePlayer();
    }

    public abstract void HidePlayer();

    protected void NotifyPlayerEntered()
    {
        playerHidingState.StartHiding(this);
    }

    protected void NotifyPlayerExited()
    {
        isBeingSearchedByEnemy = false;
        playerHidingState.StopHiding();
    }

    protected void MakeHideSound()
    {
        if (objectAudioSource == null || hideClip == null)
            return;

        objectAudioSource.pitch = Random.Range(0.65f, 1.05f);
        objectAudioSource.PlayOneShot(hideClip);
    }
    public virtual void ForceResetHiding()
    {
        PlayerInside = false;
        IsPlayerHidingAnimation = false;
        isAnimating = false;
        isBeingSearchedByEnemy = false;

        // Убиваем активные твины перемещения, если поимка случилась в момент залазания под кровать
        if (playerStateSwitcher != null)
        {
            playerStateSwitcher.transform.DOKill();
            playerStateSwitcher.ActivatePlayerControl(this); // Снимаем блокировку самого укрытия!
        }

        NotifyPlayerExited();
    }
}

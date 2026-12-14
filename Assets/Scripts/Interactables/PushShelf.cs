
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(Rigidbody))]
public class PushShelf : InteractableBase
{
    [Header("Settings")]
    [SerializeField] private Vector3 pushOffset = new Vector3(20f, 0f, 0f);
    [SerializeField] private float moveDuration = 0.5f;
    [SerializeField] private Ease moveEase = Ease.InOutQuad;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] openClips;
    [SerializeField] private AudioClip[] closeClips;

    private Rigidbody rb;

    private Vector3 startPosition;
    private bool isExtended;
    private bool isAnimating;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        startPosition = rb.position;
    }

    public override void Interact()
    {
        if (isAnimating) return;

        isAnimating = true;

        PlaySound(isExtended ? closeClips : openClips);

        Vector3 targetPosition = isExtended
            ? startPosition
            : startPosition + transform.TransformVector(pushOffset);

        rb.DOMove(targetPosition, moveDuration)
            .SetEase(moveEase)
            .OnComplete(() =>
            {
                isAnimating = false;
                isExtended = !isExtended;
            });
    }

    private void PlaySound(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0 || audioSource == null)
            return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];

        if (clip != null)
            audioSource.PlayOneShot(clip);
    }

    private void OnDestroy()
    {
        DOTween.Kill(rb);
    }
}

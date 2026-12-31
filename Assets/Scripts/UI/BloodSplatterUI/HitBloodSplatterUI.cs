using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HitBloodSplatterUI : MonoBehaviour
{
    [Header("Sprites & Container")]
    [SerializeField] private Sprite[] bloodSprites;
    [SerializeField] private RectTransform splatterContainer;

    [Header("Hit Burst Settings")]
    [SerializeField] private int minDropsPerHit = 2;
    [SerializeField] private int maxDropsPerHit = 5;
    [SerializeField] private Vector2 scaleRange = new Vector2(0.55f, 1.35f);
    [Range(0f, 0.6f)]
    [SerializeField] private float centerAvoidRadius = 0.22f;
    [SerializeField] private float minSpawnInterval = 0.25f;

    [Header("Animation & Drying")]
    [SerializeField] private float punchDuration = 0.08f;
    [SerializeField] private float lifeTime = 3.2f;
    [SerializeField] private float slideDownDistance = 35f;
    [SerializeField] private Color freshTint = new Color(0.85f, 0.05f, 0.05f, 0.9f);
    [SerializeField] private Color driedTint = new Color(0.28f, 0.01f, 0.01f, 0f);

    private class ActiveDrop
    {
        public GameObject obj;
        public RectTransform rect;
        public Image image;
        public float elapsed;
        public float duration;
        public float targetScale;
        public float slideSpeed;
        public float startAlpha;
    }

    private readonly List<ActiveDrop> _activeDrops = new List<ActiveDrop>();
    private readonly Stack<ActiveDrop> _pool = new Stack<ActiveDrop>();
    private float _lastSpawnTime = -10f;

    private void Update()
    {
        float dt = Time.deltaTime;

        for (int i = _activeDrops.Count - 1; i >= 0; i--)
        {
            ActiveDrop drop = _activeDrops[i];
            drop.elapsed += dt;

            // 1. Масштаб
            float punchT = Mathf.Clamp01(drop.elapsed / punchDuration);
            float currentScale = Mathf.Lerp(drop.targetScale * 0.35f, drop.targetScale, 1f - Mathf.Pow(1f - punchT, 3f));
            drop.rect.localScale = new Vector3(currentScale, currentScale, 1f);

            // 2. Сползание вниз
            Vector2 pos = drop.rect.anchoredPosition;
            pos.y -= drop.slideSpeed * dt;
            drop.rect.anchoredPosition = pos;

            // 3. Плавное затухание до строгого alpha = 0
            float lifeT = Mathf.Clamp01(drop.elapsed / drop.duration);
            float fadeT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((lifeT - 0.25f) / 0.75f));

            Color col = Color.Lerp(freshTint, driedTint, fadeT);
            col.a = Mathf.Lerp(drop.startAlpha, 0f, fadeT);
            drop.image.color = col;

            // Убираем в пул ТОЛЬКО когда время вышло И alpha гарантированно стала 0
            if (drop.elapsed >= drop.duration && col.a <= 0f)
            {
                _pool.Push(drop);
                _activeDrops.RemoveAt(i);
            }
        }
    }

    public void OnEnemyHit()
    {
        if (Time.time - _lastSpawnTime < minSpawnInterval)
            return;

        _lastSpawnTime = Time.time;
        SpawnHitSplatter(Random.Range(minDropsPerHit, maxDropsPerHit + 1));
    }

    public void SpawnHitSplatter(int count)
    {
        if (bloodSprites == null || bloodSprites.Length == 0 || splatterContainer == null)
            return;

        Rect containerRect = splatterContainer.rect;
        float halfW = containerRect.width * 0.46f;
        float halfH = containerRect.height * 0.46f;

        for (int i = 0; i < count; i++)
        {
            ActiveDrop drop = GetOrCreateDrop();

            drop.image.sprite = bloodSprites[Random.Range(0, bloodSprites.Length)];
            drop.image.SetNativeSize();

            Vector2 rndDir = Random.insideUnitCircle;
            if (rndDir.sqrMagnitude < 0.0001f)
                rndDir = Vector2.up;
            else
                rndDir.Normalize();

            float distFactor = Random.Range(centerAvoidRadius, 1f);
            Vector2 pos = new Vector2(rndDir.x * halfW * distFactor, rndDir.y * halfH * distFactor);

            drop.rect.anchoredPosition = pos;
            drop.rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

            drop.targetScale = Random.Range(scaleRange.x, scaleRange.y);
            drop.elapsed = 0f;
            drop.duration = lifeTime * Random.Range(0.8f, 1.25f);
            drop.slideSpeed = (slideDownDistance / drop.duration) * Random.Range(0.5f, 1.5f);
            drop.startAlpha = freshTint.a * Random.Range(0.65f, 1f);

            float startScale = drop.targetScale * 0.35f;
            drop.rect.localScale = new Vector3(startScale, startScale, 1f);

            Color startCol = freshTint;
            startCol.a = drop.startAlpha;
            drop.image.color = startCol;

            _activeDrops.Add(drop);
        }
    }

    public void ClearAllImmediate()
    {
        for (int i = _activeDrops.Count - 1; i >= 0; i--)
        {
            ActiveDrop drop = _activeDrops[i];
            Color col = drop.image.color;
            col.a = 0f;
            drop.image.color = col;
            _pool.Push(drop);
        }
        _activeDrops.Clear();
    }

    private ActiveDrop GetOrCreateDrop()
    {
        if (_pool.Count > 0)
            return _pool.Pop();

        GameObject go = new GameObject("BloodDropUI", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(splatterContainer, false);

        Image img = go.GetComponent<Image>();
        img.raycastTarget = false;
        img.color = new Color(freshTint.r, freshTint.g, freshTint.b, 0f);

        return new ActiveDrop
        {
            obj = go,
            rect = go.GetComponent<RectTransform>(),
            image = img
        };
    }
}

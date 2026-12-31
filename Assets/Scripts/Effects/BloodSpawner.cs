using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class BloodSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] bloodPrefabs;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private LayerMask environmentLayer = ~0;

    [Header("Лимит следов")]
    [SerializeField] private int maxActiveSpots = 50; // Максимум следов (старые удаляются только при превышении этого числа)

    [Header("Направление и дальность")]
    [SerializeField] private float yRotationOffset = -90f;
    [SerializeField] private float splashRange = 3.0f;
    [SerializeField] private float wallSpotSize = 1.2f;

    [Header("Опционально: свой статичный материал для стен")]
    [SerializeField] private Material customWallDecalMaterial;

    [Header("Защита от пробития стен и потолков")]
    [SerializeField] private float projectionDepth = 0.06f;
    [SerializeField] private Vector2 angleFade = new Vector2(60f, 80f);

    private readonly List<DecalProjector> activeFloorDecals = new List<DecalProjector>();
    private readonly Queue<GameObject> spawnedSpots = new Queue<GameObject>();
    private Material generatedWallMaterial;

    public void SpawnBlood()
    {
        Transform point = spawnPoint != null ? spawnPoint : transform;
        SpawnBlood(point.position, point.rotation);
    }

    public void SpawnBlood(Vector3 position, Quaternion rotation)
    {
        if (bloodPrefabs == null || bloodPrefabs.Length == 0) return;

        Vector3 forwardDir = rotation * Vector3.forward;
        Quaternion adjustedRotation = rotation * Quaternion.Euler(0f, yRotationOffset, 0f);

        Vector3 actualSpawnPos = position;
        bool hitWall = Physics.SphereCast(position, 0.25f, forwardDir, out RaycastHit wallHit, splashRange, environmentLayer);

        if (hitWall && wallHit.distance < 0.7f)
        {
            actualSpawnPos = wallHit.point - forwardDir * 0.7f;
        }

        // 1. Спавним 3D-брызги + напольную лужу
        GameObject randomPrefab = bloodPrefabs[Random.Range(0, bloodPrefabs.Length)];
        GameObject bloodInstance = Instantiate(randomPrefab, actualSpawnPos, adjustedRotation);
        RegisterSpot(bloodInstance);

        float floorY = actualSpawnPos.y;
        if (Physics.Raycast(actualSpawnPos + Vector3.up * 0.3f, Vector3.down, out RaycastHit floorHit, 10f, environmentLayer))
        {
            floorY = floorHit.point.y;
        }

        // Настраиваем высоту пола и ЗАПРЕЩАЕМ исчезновение напольной лужи по времени
        Component settings = bloodInstance.GetComponent("BFX_BloodSettings");
        if (settings != null)
        {
            var type = settings.GetType();

            FieldInfo groundField = type.GetField("GroundHeight");
            if (groundField != null) groundField.SetValue(settings, floorY);

            FieldInfo freezeField = type.GetField("FreezeDecalDisappearance");
            if (freezeField != null) freezeField.SetValue(settings, true);
        }

        DecalProjector floorDecal = bloodInstance.GetComponentInChildren<DecalProjector>();
        if (floorDecal != null)
        {
            FixProjector(floorDecal, floorDecal.size.x, floorDecal.size.y);
            activeFloorDecals.Add(floorDecal);
        }

        // 2. Спавним постоянное пятно на стену (если брызги долетели до неё)
        if (hitWall && floorDecal != null)
        {
            CreateCleanWallDecal(floorDecal.material, wallHit);
        }
    }

    private void LateUpdate()
    {
        for (int i = activeFloorDecals.Count - 1; i >= 0; i--)
        {
            DecalProjector decal = activeFloorDecals[i];
            if (decal == null)
            {
                activeFloorDecals.RemoveAt(i);
                continue;
            }

            Vector3 s = decal.size;
            s.z = projectionDepth;
            decal.size = s;
            decal.pivot = new Vector3(0f, 0f, projectionDepth * 0.5f);
        }
    }

    private void CreateCleanWallDecal(Material sourceMaterial, RaycastHit wallHit)
    {
        GameObject wallObj = new GameObject("BloodWallDecal");
        wallObj.transform.position = wallHit.point;
        wallObj.transform.rotation = Quaternion.LookRotation(-wallHit.normal) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        RegisterSpot(wallObj);

        DecalProjector projector = wallObj.AddComponent<DecalProjector>();
        projector.scaleMode = DecalScaleMode.ScaleInvariant;
        FixProjector(projector, wallSpotSize, wallSpotSize);

        Material matToUse = customWallDecalMaterial != null ? customWallDecalMaterial : GetOrCreateStaticMaterial(sourceMaterial);
        if (matToUse != null)
        {
            projector.material = matToUse;
        }
    }

    private void RegisterSpot(GameObject spotObj)
    {
        spawnedSpots.Enqueue(spotObj);

        // Удаляем самый старый след только когда превышен лимит maxActiveSpots (50)
        while (spawnedSpots.Count > maxActiveSpots)
        {
            GameObject oldest = spawnedSpots.Dequeue();
            if (oldest != null)
            {
                Destroy(oldest);
            }
        }
    }

    private Material GetOrCreateStaticMaterial(Material sourceMaterial)
    {
        if (generatedWallMaterial != null) return generatedWallMaterial;

        Shader hdrpDecalShader = Shader.Find("HDRP/Decal");
        if (hdrpDecalShader == null) return sourceMaterial;

        generatedWallMaterial = new Material(hdrpDecalShader);
        generatedWallMaterial.enableInstancing = true;
        generatedWallMaterial.SetColor("_BaseColor", new Color(0.35f, 0.01f, 0.01f, 0.95f));
        generatedWallMaterial.SetFloat("_Smoothness", 0.85f);

        if (sourceMaterial != null)
        {
            foreach (string propName in sourceMaterial.GetTexturePropertyNames())
            {
                Texture tex = sourceMaterial.GetTexture(propName);
                if (tex != null)
                {
                    generatedWallMaterial.SetTexture("_BaseColorMap", tex);
                    break;
                }
            }
        }

        return generatedWallMaterial;
    }

    private void FixProjector(DecalProjector projector, float width, float height)
    {
        projector.size = new Vector3(width, height, projectionDepth);
        projector.pivot = new Vector3(0f, 0f, projectionDepth * 0.5f);
        projector.startAngleFade = angleFade.x;
        projector.endAngleFade = angleFade.y;
        projector.drawDistance = 20f;
    }

    private void OnDestroy()
    {
        if (generatedWallMaterial != null) Destroy(generatedWallMaterial);
    }

    private void OnDrawGizmosSelected()
    {
        Transform point = spawnPoint != null ? spawnPoint : transform;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(point.position, point.forward * splashRange);
    }
}

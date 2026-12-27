using UnityEngine;
using System.Collections.Generic;

public class BoneTransfer : MonoBehaviour
{
    [Tooltip("Перетащите сюда объект с новым мешем из нового FBX")]
    public SkinnedMeshRenderer sourceRenderer;

    [ContextMenu("Transfer Mesh and Bones")]
    public void Transfer()
    {
        SkinnedMeshRenderer targetRenderer = GetComponent<SkinnedMeshRenderer>();
        if (sourceRenderer == null || targetRenderer == null) return;

        // Собираем все кости старого скелета по именам
        Transform root = targetRenderer.rootBone;
        while (root.parent != null && root.parent.name != "AnimatedRoot")
            root = root.parent;

        Dictionary<string, Transform> boneMap = new Dictionary<string, Transform>();
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            boneMap[t.name] = t;

        // Переносим меш и перепривязываем кости по именам
        targetRenderer.sharedMesh = sourceRenderer.sharedMesh;
        Transform[] newBones = new Transform[sourceRenderer.bones.Length];
        for (int i = 0; i < sourceRenderer.bones.Length; i++)
        {
            string boneName = sourceRenderer.bones[i].name;
            if (boneMap.TryGetValue(boneName, out Transform foundBone))
                newBones[i] = foundBone;
            else
                Debug.LogWarning("Кость не найдена: " + boneName);
        }

        targetRenderer.bones = newBones;
        if (boneMap.TryGetValue(sourceRenderer.rootBone.name, out Transform newRoot))
            targetRenderer.rootBone = newRoot;

        Debug.Log("Меш и кости успешно перенесены!");
    }
}

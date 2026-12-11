
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CameraController : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] private Camera playerCamera;

    [Header("SmileMan aim constraint")]
    [SerializeField] private MultiAimConstraint multiAimConstraint;

    private Camera currentCutsceneCamera;

    private void Awake()
    {
        if (multiAimConstraint != null && playerCamera != null)
            SetAimTarget(playerCamera.transform);
    }

    public void SwitchToCutsceneCamera(Camera targetCamera)
    {
        if (targetCamera == null || multiAimConstraint == null)
            return;

        if (currentCutsceneCamera != null)
            currentCutsceneCamera.enabled = false;

        SetAimTarget(targetCamera.transform);

        playerCamera.enabled = false;
        targetCamera.enabled = true;

        currentCutsceneCamera = targetCamera;
    }

    public void ReturnToPlayerCamera()
    {
        if (currentCutsceneCamera != null)
            currentCutsceneCamera.enabled = false;

        playerCamera.enabled = true;

        // Возвращаем слежение за обычной камерой игрока.
        SetAimTarget(playerCamera.transform);

        currentCutsceneCamera = null;
    }

    private void SetAimTarget(Transform target)
    {
        var data = multiAimConstraint.data;
        var sources = data.sourceObjects;

        if (sources.Count == 0)
        {
            Debug.LogError("MultiAimConstraint не имеет Source Objects!");
            return;
        }

        sources.SetTransform(0, target);

        data.sourceObjects = sources;
        multiAimConstraint.data = data;
    }
}

using UnityEngine;
using UnityEngine.Animations.Rigging;

public sealed class CameraController : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] private Camera playerCamera;

    [Header("SmileMan Aim")]
    [SerializeField] private MultiAimConstraint multiAimConstraint;

    private Camera currentCutsceneCamera;

    private void Awake()
    {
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

        SetAimTarget(playerCamera.transform);

        currentCutsceneCamera = null;
    }

    private void SetAimTarget(Transform target)
    {
        var data = multiAimConstraint.data;
        var sources = data.sourceObjects;

        bool found = false;

        for (int i = 0; i < sources.Count; i++)
        {
            bool isTarget = sources[i].transform == target;

            sources.SetWeight(i, isTarget ? 1f : 0f);

            if (isTarget)
                found = true;
        }

        if (!found)
        {
            Debug.LogError(
                $"CameraController: Target {target.name} отсутствует в Source Objects!",
                this
            );

            return;
        }

        data.sourceObjects = sources;
        multiAimConstraint.data = data;
    }

    public void SwitchToCutsceneCameraFromCurrentView(Camera targetCamera)
    {
        if (playerCamera == null || targetCamera == null)
            return;

        targetCamera.transform.SetPositionAndRotation(
            playerCamera.transform.position,
            playerCamera.transform.rotation
        );

        SetAimTarget(targetCamera.transform);

        if (currentCutsceneCamera != null)
            currentCutsceneCamera.enabled = false;

        playerCamera.enabled = false;
        targetCamera.enabled = true;

        currentCutsceneCamera = targetCamera;
    }
}
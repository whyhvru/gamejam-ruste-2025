using UnityEngine;
using System.Collections;
using UnityEngine.U2D;

public class CameraZoom : MonoBehaviour
{
    public void SetCameraZoom(float targetPPU)
    {
        PixelPerfectCamera pixelPerfectCamera = Camera.main.GetComponent<PixelPerfectCamera>();
        if (pixelPerfectCamera != null)
        {
            pixelPerfectCamera.assetsPPU = (int)targetPPU;
        }
    }

    public IEnumerator CameraZoomCoroutine(float targetPPU, float zoomSpeed)
    {
        PixelPerfectCamera pixelPerfectCamera = Camera.main.GetComponent<PixelPerfectCamera>();

        if (pixelPerfectCamera != null)
        {
            float startPPU = pixelPerfectCamera.assetsPPU;
            while (Mathf.Abs(pixelPerfectCamera.assetsPPU - targetPPU) > 0.1f)
            {
                pixelPerfectCamera.assetsPPU = (int)Mathf.Lerp(startPPU, targetPPU, zoomSpeed * Time.unscaledDeltaTime);
                yield return null;
            }
            pixelPerfectCamera.assetsPPU = (int)targetPPU;
        }
    }

    public void SetCameraFollow(Transform target)
    {
        CameraFollow cameraFollow = Camera.main.GetComponent<CameraFollow>();
        if (cameraFollow != null)
        {
            cameraFollow.SetFollowTarget(target);
        }
    }
}

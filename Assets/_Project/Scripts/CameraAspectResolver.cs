using UnityEngine;

public class CameraAspectResolver : MonoBehaviour
{
    [SerializeField] Camera cam;
    private const float TARGET_ASPECT = 1080f / 1920f;

    void Awake()
    {
        float currentAspect = (float)Screen.width / Screen.height;

        cam.orthographicSize *= TARGET_ASPECT / currentAspect;
    }
}

using UnityEngine;

[ExecuteAlways]
public class CameraFit : MonoBehaviour
{
    [Header("Android")]
    public float portraitSize = 6.9f;
    public float portraitY = -0.8f;

    [Header("PC")]
    public float landscapeSize = 7.5f;
    public float landscapeY = -0.8f;

    void Start()
    {
        FitCamera();
    }

    void OnValidate()
    {
        FitCamera();
    }

    void Update()
    {
#if UNITY_EDITOR
        FitCamera();
#endif
    }

    void FitCamera()
    {
        UnityEngine.Camera cam =
            GetComponent<UnityEngine.Camera>();

        if (cam == null)
            return;

        cam.orthographic = true;

        bool isPortrait =
            Screen.height > Screen.width;

        if (isPortrait)
        {
            // Android
            cam.orthographicSize =
                portraitSize;

            transform.position =
                new Vector3(
                    0f,
                    portraitY,
                    transform.position.z
                );
        }
        else
        {
            // PC
            cam.orthographicSize =
                landscapeSize;

            transform.position =
                new Vector3(
                    0f,
                    landscapeY,
                    transform.position.z
                );
        }
    }
}
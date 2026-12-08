using Unity.Cinemachine;
using UnityEngine;

public class CinemachineCameraZoom2D : MonoBehaviour
{
    private const float NORMAL_ORTHOGRAPHIC_SIZE = 10f;
    public static CinemachineCameraZoom2D Instance { get; private set; }
    [SerializeField] private CinemachineCamera cinemachineCamera;

    private float targetOrthographicSize = 10f;
    private float zoomSpeed = 5f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {   
        cinemachineCamera.Lens.OrthographicSize = Mathf.Lerp(cinemachineCamera.Lens.OrthographicSize, targetOrthographicSize, zoomSpeed * Time.deltaTime);
    }
    public void SetTargetOrthographicSize(float targetOrthographicSize)
    {
        this.targetOrthographicSize = targetOrthographicSize;
    }

    public void SetNormalOrthographicSize()
    {
        targetOrthographicSize = NORMAL_ORTHOGRAPHIC_SIZE;
    }

}

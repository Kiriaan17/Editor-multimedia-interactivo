
using UnityEngine;

public class MovimientoCamara : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 15f;

    [Header("Zoom")]
    public float zoomSpeed = 5f;
    public float minZoom = 6f;
    public float maxZoom = 20f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        MoveCamera();
        ZoomCamera();
    }

    void MoveCamera()
{
    float horizontal = Input.GetAxis("Horizontal");
    float vertical = Input.GetAxis("Vertical");

    Vector3 movement = new Vector3(horizontal, 0, vertical);

    transform.position += movement * moveSpeed * Time.deltaTime;

    float x = Mathf.Clamp(transform.position.x, minX, maxX);
    float z = Mathf.Clamp(transform.position.z, minZ, maxZ);

    transform.position = new Vector3(x, transform.position.y, z);
}

    void ZoomCamera()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        cam.orthographicSize -= scroll * zoomSpeed;
        cam.orthographicSize = Mathf.Clamp(
            cam.orthographicSize,
            minZoom,
            maxZoom);
    }
[Header("Limites del mapa")]
    public float minX = -40f;
public float maxX = 40f;
public float minZ = -40f;
public float maxZ = 40f;
}

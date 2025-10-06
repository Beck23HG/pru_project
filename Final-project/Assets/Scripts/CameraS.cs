using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraS : MonoBehaviour
{
    public Transform player1;
    public Transform player2;
    [SerializeField]
    public float minFOV;
    //[SerializeField]
    //public float maxFOV;
    [SerializeField]
    public float zoomLimiter;
    [SerializeField]
    public float yAdjustment;
    private float initialY;
    [SerializeField]
    public float maxDistance = 35f;
    [SerializeField]
    public float minYDistance = 5f;
    public GameObject background;
    private float backgroundMinX, backgroundMaxX, backgroundMinY, backgroundMaxY, maxOrthographicSize;
    private Camera cam;
    // Start is called before the first frame update
    void Start()
    {
        cam = GetComponent<Camera>();
        initialY = transform.position.y;
        if (background != null)
        {
            SpriteRenderer bgRenderer = background.GetComponent<SpriteRenderer>();
            if (bgRenderer != null)
            {
                float halfWidth = bgRenderer.bounds.size.x / 2f;
                float halfHeight = bgRenderer.bounds.size.y / 2f;
                Vector3 bgPosition = bgRenderer.transform.position;

                backgroundMinX = bgPosition.x - halfWidth;
                backgroundMaxX = bgPosition.x + halfWidth;
                backgroundMinY = bgPosition.y - halfHeight;
                backgroundMaxY = bgPosition.y + halfHeight;

                maxOrthographicSize = halfHeight;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player1 != null && player2 != null)
        {
            // Tính trung điểm giữa hai nhân vật
            Vector3 midpoint = (player1.position + player2.position) / 2f;

            // Tính khoảng cách giữa hai nhân vật
            float distance = Vector3.Distance(player1.position, player2.position);

            // Điều chỉnh góc nhìn (field of view) dựa trên khoảng cách và giới hạn tối đa
            if (distance <= maxDistance)
            {
                float newFOV = Mathf.Max(minFOV, distance / zoomLimiter);
                cam.orthographicSize = Mathf.Min(newFOV, maxOrthographicSize);
            }

            // Điều chỉnh Y của camera nếu khoảng cách Y giữa hai nhân vật lớn hơn minYDistance
            float yDistance = Mathf.Abs(player1.position.y - player2.position.y);
            float adjustedY = initialY + cam.orthographicSize * yAdjustment;
            if (yDistance > minYDistance)
            {
                adjustedY = (player1.position.y + player2.position.y) / 2f;
            }

            // Cập nhật vị trí của camera với giới hạn trong background
            float cameraHeight = cam.orthographicSize;
            float cameraWidth = cam.orthographicSize * cam.aspect;

            // Giới hạn vị trí của camera trong background để không hiển thị phần trống
            float clampedX = Mathf.Clamp(midpoint.x, backgroundMinX + cameraWidth, backgroundMaxX - cameraWidth);
            float clampedY = Mathf.Clamp(adjustedY, backgroundMinY + cameraHeight, backgroundMaxY - cameraHeight);

            // Cập nhật vị trí camera với giới hạn
            transform.position = new Vector3(clampedX, clampedY, transform.position.z);
        }
    }
}

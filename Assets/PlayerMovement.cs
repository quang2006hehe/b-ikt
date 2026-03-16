using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Lấy đầu vào từ phím AWSD hoặc mũi tên
        moveInput.x = Input.GetAxisRaw("Horizontal"); // Trái - Phải
        moveInput.y = Input.GetAxisRaw("Vertical");   // Lên - Xuống

        // Giúp nhân vật đi chéo không bị nhanh hơn đi thẳng
        moveInput.Normalize();
    }

    void FixedUpdate()
    {
        // Thực hiện di chuyển vật lý
        rb.linearVelocity = moveInput * moveSpeed;
    }
}
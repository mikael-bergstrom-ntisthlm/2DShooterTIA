using UnityEngine;

public class JumperController : MonoBehaviour
{
  [SerializeField]
  float jumpForce = 2;

  [SerializeField]
  GameObject groundChecker;

  [SerializeField]
  LayerMask groundLayer;

  void FixedUpdate()
  {
    bool isGrounded = Physics2D.OverlapCircle(
      groundChecker.transform.position,
      .1f,
      groundLayer
    );

    if (Input.GetAxisRaw("Jump") > 0 && isGrounded == true)
    {
      Rigidbody2D rb = GetComponent<Rigidbody2D>();

      rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
  }
}

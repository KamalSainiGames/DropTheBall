using UnityEngine;

public class BallResetController : MonoBehaviour
{
    public BallLauncher launcher;

    private Rigidbody2D rb;
    private TrailRenderer trail;

    private void Awake()
    {
        rb = launcher.ballRb;
        trail = launcher.trail;
    }
    bool iswinCondition = false;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Fall"))
        {
            StartCoroutine(GameManager.Instance.OnFail());
        }
        if (launcher.IsLaunched)
        {           
            if (collision.transform.CompareTag("CurvePlatform"))
            {
                iswinCondition = true;//for player cannot dropped the ball directly in the box
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("TargetBox") && iswinCondition)
        {
            StartCoroutine(GameManager.Instance.OnWin());
        }
    }

    public void ResetBall()
    {
        iswinCondition = false;
        trail.Clear();
        trail.emitting = false;

        rb.bodyType = RigidbodyType2D.Kinematic;

        launcher.ballRb.transform.localPosition = Vector2.zero;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;

        rb.rotation = 0;

        launcher.ResetLaunch();
    }
}
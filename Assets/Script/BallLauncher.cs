using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("References")]
    public Rigidbody2D ballRb;
    public LineRenderer line;
    public TrailRenderer trail;

    [Header("Settings")]
    public float launchForce = 10f;
    public int points = 30;
    public float timeStep = 0.1f;

    private Vector2 dragStart;
    private Vector2 dragEnd;


    private bool dragging;

    private Coroutine launchRoutine;

    public bool IsLaunched = false;

   

    private void Awake()
    {
        if (ballRb == null)
        {
            Debug.LogError("Ball Rigidbody Missing");
            ballRb=GetComponent<Rigidbody2D>();
        }
    }
    private void Start()
    {
      
        ballRb.bodyType = RigidbodyType2D.Kinematic;

        trail.emitting = false;
    }

    private void Update()
    {
        if (IsLaunched)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            dragging = true;
            dragStart = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        if (dragging)
        {
            dragEnd = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            DrawTrajectory();
        }

        if (Input.GetMouseButtonUp(0))
        {
            dragging = false;

            line.positionCount = 0;

            if (Vector2.Distance(dragStart, dragEnd) > .2f)
            {
                Launch();
            }
        }
    }

    void Launch()
    {
        Vector2 direction = dragStart - dragEnd;

        ballRb.bodyType = RigidbodyType2D.Dynamic;

        ballRb.linearVelocity = Vector2.zero;
        ballRb.angularVelocity = 0;

        ballRb.AddForce(direction * launchForce, ForceMode2D.Impulse);

        trail.Clear();
        trail.emitting = true;

        IsLaunched = true;

        if (launchRoutine != null)
            StopCoroutine(launchRoutine);

        launchRoutine = StartCoroutine(GameManager.Instance.CheckBallStopped());
    }

    void DrawTrajectory()
    {
        Vector2 direction = dragStart - dragEnd;

        Vector2 velocity = direction * launchForce;

        Vector2 gravity = Physics2D.gravity * ballRb.gravityScale;

        line.positionCount = points;

        for (int i = 0; i < points; i++)
        {
            float t = i * timeStep;

            Vector2 pos = ballRb.position + velocity * t + 0.5f * gravity * t * t;

            line.SetPosition(i, pos);
        }
    }

    public void ResetLaunch()
    {
        IsLaunched = false;
        dragging = false;

        dragStart = Vector2.zero;
        dragEnd = Vector2.zero;

        line.positionCount = 0;
    }
}
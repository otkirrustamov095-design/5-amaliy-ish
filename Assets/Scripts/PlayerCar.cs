using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

// O'yinchi mashinasi.
// Sichqoncha: chap tugmani bosib turing - mashina kursor tomonga yuradi.
//             o'ng tugmani bosib turing - orqaga yuradi.
// Klaviatura: W/S - oldinga/orqaga, A/D - burilish (yoki strelkalar).
// Telefonda barmoq bilan bosish ham sichqoncha kabi ishlaydi.
[RequireComponent(typeof(Rigidbody))]
public class PlayerCar : MonoBehaviour
{
    public float speed = 14f;
    public float turnSpeed = 120f;
    public Renderer bodyRenderer; // zarba olganda qizarishi uchun

    [Header("Sichqoncha bilan boshqarish")]
    public bool mouseControl = true;
    public float stopDistance = 1.5f; // kursorga shu masofada yetganda to'xtaydi

    Rigidbody rb;
    Camera cam;
    Plane ground = new Plane(Vector3.up, Vector3.zero); // yer tekisligi (y = 0)
    float moveInput;
    float turnInput;
    Color normalColor;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main; // har kadrda qidirmaslik uchun bir marta saqlab qo'yamiz
        normalColor = bodyRenderer.material.color;
    }

    void Update()
    {
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");

        // Klaviatura bosilmagan bo'lsa - sichqonchani tekshiramiz
        if (mouseControl && Mathf.Approximately(moveInput, 0f) && Mathf.Approximately(turnInput, 0f))
            ReadMouse();
    }

    void ReadMouse()
    {
        bool forward = Input.GetMouseButton(0);
        bool backward = Input.GetMouseButton(1);
        if (!forward && !backward) return;

        // Tugma (UI) ustida bosilgan bo'lsa mashina yurmasin
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        // Kursor ostidagi yer nuqtasini topamiz
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!ground.Raycast(ray, out float enter)) return;
        Vector3 target = ray.GetPoint(enter);

        Vector3 toTarget = target - transform.position;
        toTarget.y = 0f;
        if (toTarget.magnitude < stopDistance) return;

        // Mashina va nishon orasidagi burchak (-180..180)
        float angle = Vector3.SignedAngle(transform.forward, toTarget, Vector3.up);

        if (forward)
        {
            turnInput = Mathf.Clamp(angle / 45f, -1f, 1f);
            // Keskin burilishda sekinlashadi, to'g'ri yo'nalishda to'liq tezlik
            moveInput = Mathf.Lerp(1f, 0.35f, Mathf.Abs(angle) / 180f);
        }
        else
        {
            // Orqaga yurish: mashinaning orqasi kursorga qaraydi
            float backAngle = Vector3.SignedAngle(-transform.forward, toTarget, Vector3.up);
            turnInput = -Mathf.Clamp(backAngle / 45f, -1f, 1f);
            moveInput = -0.6f;
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance.isGameOver)
        {
            rb.velocity = Vector3.zero;
            return;
        }

        // Oldinga harakat
        Vector3 velocity = transform.forward * moveInput * speed;
        velocity.y = rb.velocity.y;
        rb.velocity = velocity;

        // Burilish (orqaga yurganda teskari buriladi, xuddi haqiqiy mashinadek)
        float direction = moveInput >= 0 ? 1f : -1f;
        float turn = turnInput * turnSpeed * direction * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));
    }

    // Dushman urganda mashina qisqa vaqt qizarib ketadi
    public void ShowHit()
    {
        StopAllCoroutines();
        StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        bodyRenderer.material.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        bodyRenderer.material.color = normalColor;
    }
}

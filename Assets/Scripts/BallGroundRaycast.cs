using UnityEngine;
using UnityEngine.InputSystem;

public class BallGroundRaycast : MonoBehaviour
{
    public float moveSpeed = 5f; //topun hareket hızı
    public Vector3 moveDirection = Vector3.forward; //topun hareket yönü
    public float sinkSpeed = 1.2f; //bataklıkta batma hızı
    public float jumpForce = 6f; //topun zıplama kuvveti
    public float jumpCooldown = 0.25f; //topun zıplama cooldown süresi
    private float nextJumpTime = 0f; //cooldown süresi için zamanlayıcı

    private Rigidbody rb; //topun Rigidbody bileşeni
    private bool isInSwamp = false; //topun bataklıkta olup olmadığını kontrol etme
    public float rayDistance = 0.65f; //raycast uzunluğu

    private int groundLayer;
    private int swampLayer;
    private int killZoneLayer;

    private void Start()
    {
        rb = GetComponent<Rigidbody>(); //topun Rigidbody bileşenini al

        groundLayer = LayerMask.NameToLayer("Ground"); //ground layer'ını al
        swampLayer = LayerMask.NameToLayer("Swamp"); //swamp layer'ını al
        killZoneLayer = LayerMask.NameToLayer("KillZone"); //kill zone layer'ını al
    }

    private void FixedUpdate()
    {
        Debug.DrawRay(transform.position, Vector3.down * rayDistance, Color.cyan); //topun altına raycast çiz

        bool hitSomething = Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, rayDistance); //raycast ile topun altındaki nesneyi kontrol et

        if (hitSomething && hit.collider.gameObject.layer == swampLayer) //raycast swamp'a değiyorsa
        {
            isInSwamp = true; //top bataklıkta
        }

        if (isInSwamp) //top bataklıktaysa
        {
            rb.useGravity = false; //yerçekimini kapat
            rb.linearVelocity = new Vector3(0f, -sinkSpeed, 0f); //topu y ekseninde sinkSpeed hızında aşağıya doğru hareket ettir
            return;
        }

        rb.useGravity = true; //top bataklıkta değilse yerçekimini aç

        bool isPressed = (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed) ||
                         (Mouse.current != null && Mouse.current.leftButton.isPressed); //touchscreen veya mouse ile topa basılıp basılmadığını kontrol et

        Vector3 dir = moveDirection.normalized; //topun hareket yönünü normalize et (eğer edilmezse movedirection vektörü topun hızı değişebilir)
        float speed = isPressed ? moveSpeed : 0f; //topa basılıysa moveSpeed, değilse 0f hızında hareket et

        rb.linearVelocity = new Vector3(dir.x * speed, rb.linearVelocity.y, dir.z * speed); //topun x ve z eksenindeki hızını ayarla, y eksenindeki hızı koru

        if (hitSomething && hit.collider.gameObject.layer == groundLayer && Time.time >= nextJumpTime && Mathf.Abs(rb.linearVelocity.y) <= 0.1f)
        { //eğer top ground layer'ına değiyorsa ve cooldown süresi dolmuşsa ve topun y eksenindeki hızı 0.1f'den küçükse
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z); //topun y eksenindeki hızını sıfırla
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); //topa zıplama kuvveti uygula
            nextJumpTime = Time.time + jumpCooldown; //cooldown süresini ayarla
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == killZoneLayer) //kill zone layer'ına çarptığında
        {
            Destroy(gameObject); //topu yok et
        }
    }
}
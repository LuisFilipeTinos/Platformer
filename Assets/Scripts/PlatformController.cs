using System.Threading.Tasks;
using UnityEngine;

public class PlatformController : MonoBehaviour
{
    Rigidbody2D rb2d;
    Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    async private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            await ChangeBody();
        }
    }

    async Task ChangeBody()
    {
        await Awaitable.WaitForSecondsAsync(0.5f);
        animator.SetTrigger("Drop");
        rb2d.bodyType = RigidbodyType2D.Dynamic;
        rb2d.freezeRotation = true;
    }
}

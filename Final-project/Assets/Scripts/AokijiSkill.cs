using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AokijiSkill : MonoBehaviour
{
    Animator animator;
    Camera mainCamera;
    Rigidbody2D rb;
    private float buffer = 800f;
    // Start is called before the first frame update
    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        rb = gameObject.GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        CheckOutOfBounds();
    }
    public void DestroyObject()
    {
        Destroy(gameObject);
    }
    public void NextAnimator()
    {
        animator.SetBool("Next", true);
    }
    private void CheckOutOfBounds()
    {
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(transform.position);

        if (screenPosition.x < -buffer || screenPosition.x > Screen.width + buffer ||
        screenPosition.y < -buffer || screenPosition.y > Screen.height + buffer)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player1") || collision.gameObject.CompareTag("Player2"))
        {
            if (gameObject.CompareTag("HardAttack3"))
            {
                animator.SetBool("isDestroy", true);
                StartCoroutine(wait(2));
                rb.velocity = Vector2.zero;

            }
            else if (gameObject.CompareTag("attack3"))
            {
                Destroy(gameObject);
                CalculateEnergy.Instance.IncreaseEnergy(0.1f);
            }
            else if (gameObject.CompareTag("MediumAttack3"))
            {
                if (animator != null)
                {
                    animator.SetBool("isDestroy", true);
                    StartCoroutine(wait(2));
                    CalculateEnergy.Instance.IncreaseEnergy(0.2f);
                }
                else
                {
                    CalculateEnergy.Instance.IncreaseEnergy(0.2f);
                }
            }
        }
    }
    private IEnumerator wait(float num)
    {
        yield return new WaitForSeconds(num);
    }
    }

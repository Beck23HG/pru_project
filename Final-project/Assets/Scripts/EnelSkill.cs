using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnelSkill : MonoBehaviour
{
    // Start is called before the first frame update
    Animator animator;
    Camera mainCamera;
    Rigidbody2D rb;
    private float buffer = 500f;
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
    public void Step2()
    {
        animator.SetBool("Step2", true);
    }
    public void Step3()
    {
        animator.SetBool("Step3", true);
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
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player1"))
    //    {
    //        Step3();
    //        rb.velocity = Vector2.zero;
    //    }
    //}
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player1") || collision.gameObject.CompareTag("Player3"))
        {
            if (gameObject.CompareTag("HardAttack2"))
            {
                animator.SetBool("isDestroy", true);
                StartCoroutine(wait(2));
                rb.velocity = Vector2.zero;

            }
            else if (gameObject.CompareTag("attack2"))
            {
                Destroy(gameObject);
                CalculateEnel.Instance.IncreaseEnergy(0.1f);
            }
            else if (gameObject.CompareTag("MediumAttack2"))
            {
                if (animator != null)
                {
                    animator.SetBool("isDestroy", true);
                    StartCoroutine(wait(2));
                    CalculateEnel.Instance.IncreaseEnergy(0.2f);
                }
                else
                {
                    CalculateEnel.Instance.IncreaseEnergy(0.2f);
                }
            }
        }

    }
    private IEnumerator wait(float num)
    {
        yield return new WaitForSeconds(num);
    }
}

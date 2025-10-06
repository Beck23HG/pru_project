using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmokerSkill : MonoBehaviour
{
    // Start is called before the first frame update
    Animator animator;
    Camera mainCamera;
    Rigidbody2D rb;
    private float buffer = 800f;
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
        if (collision.gameObject.CompareTag("Player2") || collision.gameObject.CompareTag("Player3"))
        {
            if (gameObject.CompareTag("HardAttack1"))
            {
                rb.velocity = Vector2.zero;

            }
            else if (gameObject.CompareTag("attack1"))
            {
                Destroy(gameObject);
                CalculateSmo.Instance.IncreaseEnergy(0.1f);
            }
            else if (gameObject.CompareTag("MediumAttack1"))
            {
                if (animator != null)
                {
                    CalculateSmo.Instance.IncreaseEnergy(0.2f);
                }
                else
                {
                    CalculateSmo.Instance.IncreaseEnergy(0.2f);
                }
            }
        }
    }
    private IEnumerator wait(float num)
    {
        yield return new WaitForSeconds(num);
    }
}

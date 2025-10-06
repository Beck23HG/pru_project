using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.UI.ScrollRect;

public class AokijiMovement : MonoBehaviour, IMovement
{
    Rigidbody2D rigitBody;
    Vector2 movementInput;
    [SerializeField]
    Animator animator;
    [SerializeField]
    GameObject ShortAttack1Prefab;
    [SerializeField]
    GameObject ShortAttack2Prefab;
    [SerializeField]
    GameObject LongAttack1Prefab;
    [SerializeField]
    float LongAttack1Speed;
    [SerializeField]
    GameObject LongAttack2Prefab;
    [SerializeField]
    GameObject UltimatePrefab;
    [SerializeField]
    float UltimateSpeed;
    [SerializeField]
    float forceX;
    [SerializeField]
    float forceY;
    [SerializeField]
    GameObject CanvasPlayer;


    public string MovementType;

    [SerializeField]
    AudioSource MovementMusic;
    [SerializeField]
    AudioSource SkillMusic;
    public AudioClip ShortAttack1Music;
    public AudioClip LongAttack1Music;
    public AudioClip LongAttack2Music;
    public AudioClip UntiVoice;
    public AudioClip UntiSkill;
    public AudioClip ShortAttack2Music;
    public AudioClip DashMusic;
    public AudioClip JumpMusic;
    public AudioClip Takedmgnhe;
    public AudioClip Takedmgnang;

    public Image Hp { get; set; }
    public Image Energy { get; set; }

    bool isGrounded;
    bool isBusy = false;
    bool isDash = false;
    bool isSitting = false;
    bool canTakeDmg = true;
    private float prevEnergy = 0;
    void Start()
    {
        rigitBody = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        Hp.fillAmount = 1;
        Energy.fillAmount = CalculateEnergy.Instance.GetEnergy();
    }
    public void SetMovement(string movementType)
    {
        MovementType = movementType;
    }
    private void PlayUntiVoiceThenSkill()
    {
        // Phát UntiVoice
        SkillMusic.clip = UntiVoice;
        SkillMusic.Play();

        // Đặt lịch để phát UntiSkill sau khi UntiVoice kết thúc
        Invoke("PlayUntiSkill", UntiVoice.length);
    }

    private void PlayUntiSkill()
    {
        // Phát UntiSkill
        SkillMusic.clip = UntiSkill;
        SkillMusic.Play();
    }
    void Update()
    {
        int attack = 0;
        movementInput = Vector2.zero;
        float cameraLeftBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;
        float cameraRightBound = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;
        //float energyBar = CalculateEnergy.Instance.GetEnergy();
        //if (energyBar > prevEnergy)
        //{
        //    Energy.fillAmount += energyBar;
        //    if(Energy.fillAmount > 1)
        //    {
        //        Energy.fillAmount = 1;
        //    }
        //    prevEnergy = energyBar;
        //}
        Energy.fillAmount = CalculateEnergy.Instance.GetEnergy();
        Vector3 currentPosition = transform.position;

        if (isBusy) return;

        bool isJumping = false;
        bool isMoving = false;

        if (MovementType == "Player1")
        {
            if (Input.GetKey(KeyCode.D) && !isSitting)
            {
                movementInput.x = 1;
                gameObject.transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                isMoving = true;
            }
            else if (Input.GetKey(KeyCode.A) && !isSitting)
            {
                movementInput.x = -1;
                gameObject.transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                isMoving = true;
            }
            currentPosition.x = Mathf.Clamp(currentPosition.x + movementInput.x * Time.deltaTime * 5, cameraLeftBound, cameraRightBound);

            transform.position = currentPosition;
            if (Input.GetKeyDown(KeyCode.W) && !isBusy && isGrounded && !isSitting)
            {
                MovementMusic.clip = JumpMusic;
                MovementMusic.Play();
                rigitBody.AddForce(Vector2.up * forceY, ForceMode2D.Impulse);
                isJumping = true;
            }
            if (Input.GetKey(KeyCode.S) && isGrounded)
            {
                isSitting = true;
                if (Input.GetKeyDown(KeyCode.U) && Energy.fillAmount == 1)
                {
                    PlayUntiVoiceThenSkill();
                    attack = 5;
                    StartCoroutine(Ultimate());
                    CalculateEnergy.Instance.ResetEnergy();
                    isBusy = true;
                }
            }
            else if (!Input.GetKey(KeyCode.S))
            {
                isSitting = false;
            }
            if (Input.GetKeyDown(KeyCode.L) && !isBusy && !isDash && !isSitting)
            {
                MovementMusic.clip = DashMusic;
                MovementMusic.Play();
                StartCoroutine(Dash());
            }
            if (Input.GetKeyDown(KeyCode.J) && !isBusy && !isSitting)
            {
                SkillMusic.clip = ShortAttack1Music;
                SkillMusic.Play();
                attack = 1;
                StartCoroutine(ShortAttack1());
                isBusy = true;
            }
            else if (Input.GetKeyDown(KeyCode.K) && !isBusy && !isSitting && Energy.fillAmount >= 0.2f)
            {
                SkillMusic.clip = ShortAttack2Music;
                SkillMusic.Play();
                attack = 2;
                StartCoroutine(ShortAttack2());
                CalculateEnergy.Instance.DecreaseEnergy(0.2f);
                isBusy = true;
            }
            else if (Input.GetKeyDown(KeyCode.U) && !isBusy && !isSitting)
            {
                SkillMusic.clip = LongAttack1Music;
                SkillMusic.Play();
                attack = 3;
                isBusy = true;
                StartCoroutine(LongAttack1());
            }
            else if (Input.GetKeyDown(KeyCode.I) && !isBusy && isGrounded && !isSitting && Energy.fillAmount >= 0.3f)
            {
                SkillMusic.clip = LongAttack2Music;
                SkillMusic.Play();
                attack = 4;
                StartCoroutine(LongAttack2());
                CalculateEnergy.Instance.DecreaseEnergy(0.3f);
                isBusy = true;
            }
        }
        else if (MovementType == "Player2")
        {
            if (Input.GetKey(KeyCode.RightArrow) && !isSitting)
            {
                movementInput.x = 1;
                gameObject.transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                isMoving = true;
            }
            else if (Input.GetKey(KeyCode.LeftArrow) && !isSitting)
            {
                movementInput.x = -1;
                gameObject.transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                isMoving = true;
            }
            currentPosition.x = Mathf.Clamp(currentPosition.x + movementInput.x * Time.deltaTime * 5, cameraLeftBound, cameraRightBound);

            transform.position = currentPosition;
            if (Input.GetKeyDown(KeyCode.UpArrow) && !isBusy && isGrounded && !isSitting)
            {
                MovementMusic.clip = JumpMusic;
                MovementMusic.Play();
                rigitBody.AddForce(Vector2.up * forceY, ForceMode2D.Impulse);
                isJumping = true;
            }
            if (Input.GetKey(KeyCode.DownArrow) && isGrounded)
            {
                isSitting = true;
                if (Input.GetKeyDown(KeyCode.Keypad4) && Energy.fillAmount == 1)
                {
                    PlayUntiVoiceThenSkill();
                    attack = 5;
                    StartCoroutine(Ultimate());
                    CalculateEnergy.Instance.ResetEnergy();
                    isBusy = true;
                }
            }
            else if (!Input.GetKey(KeyCode.DownArrow))
            {
                isSitting = false;
            }
            if (Input.GetKeyDown(KeyCode.Keypad3) && !isBusy && !isDash && !isSitting)
            {
                MovementMusic.clip = DashMusic;
                MovementMusic.Play();
                StartCoroutine(Dash());
            }
            if (Input.GetKeyDown(KeyCode.Keypad1) && !isBusy && !isSitting)
            {
                SkillMusic.clip = ShortAttack1Music;
                SkillMusic.Play();
                attack = 1;
                StartCoroutine(ShortAttack1());
                isBusy = true;
            }
            else if (Input.GetKeyDown(KeyCode.Keypad2) && !isBusy && !isSitting && Energy.fillAmount >= 0.2f)
            {
                SkillMusic.clip = ShortAttack2Music;
                SkillMusic.Play();
                attack = 2;
                StartCoroutine(ShortAttack2());
                CalculateEnergy.Instance.DecreaseEnergy(0.2f);
                isBusy = true;
            }
            else if (Input.GetKeyDown(KeyCode.Keypad4) && !isBusy && !isSitting)
            {
                SkillMusic.clip = LongAttack1Music;
                SkillMusic.Play();
                attack = 3;
                isBusy = true;
                StartCoroutine(LongAttack1());
            }
            else if (Input.GetKeyDown(KeyCode.Keypad5) && !isBusy && isGrounded && !isSitting && Energy.fillAmount >= 0.3f)
            {
                SkillMusic.clip = LongAttack2Music;
                SkillMusic.Play();
                attack = 4;
                StartCoroutine(LongAttack2());
                CalculateEnergy.Instance.DecreaseEnergy(0.3f);
                isBusy = true;
            }
        }
        Move();

        animator.SetBool("Jumping", isJumping);
        animator.SetInteger("Attack", attack);
        animator.SetBool("Moving", isMoving);
        animator.SetBool("Siting", isSitting);

        if (Hp.fillAmount == 0)
        {
            animator.SetBool("Die", true);
            StartCoroutine(wait(2));
        }
    }
    private IEnumerator wait(float num)
    {
        yield return new WaitForSeconds(num);
        Time.timeScale = 0.5f;
        SceneManager.LoadScene("MapSelectionScene");
    }
    public void ResetBusyState()
    {
        isBusy = false;
    }
    private void Move()
    {
        Vector2 velocity = rigitBody.velocity;
        velocity.x = movementInput.x * forceX; // Đặt vận tốc theo trục X dựa vào input
        rigitBody.velocity = velocity;
    }

    private IEnumerator Dash()
    {


        isDash = true;
        animator.SetBool("Dash", isDash);

        Vector2 originalPosition = transform.position;
        Vector2 targetPosition = originalPosition + new Vector2(transform.localScale.x * 2f, 0); // Lướt theo hướng di chuyển của nhân vật

        float elapsedTime = 0f;
        while (elapsedTime < 0.3f)
        {
            transform.position = Vector2.Lerp(originalPosition, targetPosition, elapsedTime / 0.3f);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
        isDash = false;
        animator.SetBool("Dash", isDash);
    }
    public void ResetBeingAttack()
    {
        animator.SetInteger("BeingAttack", 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("ItemHp"))
        {
            // Restore Hp and ensure it doesn't exceed the maximum fill amount
            Hp.fillAmount = Mathf.Clamp(Hp.fillAmount + 0.1f, 0, 1);

            // Destroy the "ItemHp" object
            Destroy(collision.gameObject);
        }

        // Check if the player collides with an "ItemMana" tagged object
        else if (collision.gameObject.CompareTag("ItemMana"))
        {
            // Restore Energy and ensure it doesn't exceed the maximum fill amount
            CalculateEnergy.Instance.IncreaseEnergy(0.2f);

            // Destroy the "ItemMana" object
            Destroy(collision.gameObject);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canTakeDmg)
        {
            if (collision.gameObject.CompareTag("attack1") || collision.gameObject.CompareTag("attack2"))
            {
                MovementMusic.clip = Takedmgnhe;
                MovementMusic.Play();
                animator.SetInteger("BeingAttack", 1);
                StartCoroutine(HandleDamage(0.05f));
                isBusy = true;
            }
            if (collision.gameObject.CompareTag("MediumAttack1") || collision.gameObject.CompareTag("MediumAttack2"))
            {
                MovementMusic.clip = Takedmgnang;
                MovementMusic.Play();
                animator.SetInteger("BeingAttack", 2);
                StartCoroutine(HandleDamage(0.2f));
                isBusy = true;
            }
            if (collision.gameObject.tag == "HardAttack1" || collision.gameObject.CompareTag("HardAttack2"))
            {
                MovementMusic.clip = Takedmgnang;
                MovementMusic.Play();
                animator.SetInteger("BeingAttack", 2);
                StartCoroutine(HandleDamage(0.4f));
                isBusy = true;
            }
        }

    }
    private IEnumerator HandleDamage(float dmgAmount)
    {
        canTakeDmg = false;
        Hp.fillAmount -= dmgAmount;
        yield return new WaitForSeconds(0.45f);
        canTakeDmg = true;
    }
    //}
    //private IEnumerator ShowFaceAndReturn()
    //{
    //    Time.timeScale = 0f;

    //    CanvasPlayer.SetActive(true);

    //    yield return new WaitForSecondsRealtime(2f);

    //    CanvasPlayer.SetActive(false);

    //    Time.timeScale = 1f;
    //}
    private IEnumerator ShortAttack1()
    {
        yield return new WaitForSeconds(0.2f);

        Vector3 slashSpawnPosition = transform.position + new Vector3(0.5f, 0, 0);
        Quaternion slashRotation = Quaternion.Euler(0, 0, 0);
        GameObject slash = Instantiate(ShortAttack1Prefab, slashSpawnPosition, slashRotation);
        if (transform.localScale.x < 0)
        {
            slash.transform.localScale = new Vector3(-Mathf.Abs(slash.transform.localScale.x), slash.transform.localScale.y, slash.transform.localScale.z);
        }
        else
        {
            slash.transform.localScale = new Vector3(Mathf.Abs(slash.transform.localScale.x), slash.transform.localScale.y, slash.transform.localScale.z);
        }

        yield return new WaitForSeconds(0.2f);
        Destroy(slash);
    }
    private IEnumerator ShortAttack2()
    {
        yield return new WaitForSeconds(0.3f);
        Vector3 slashSpawnPosition;
        if (transform.localScale.x > 0)
        {
            slashSpawnPosition = transform.position + new Vector3(2, 1.75f, 0);
        }
        else
        {
            slashSpawnPosition = transform.position + new Vector3(-2, 1.75f, 0);
        }
        Quaternion slashRotation = Quaternion.Euler(0, 0, 0);
        GameObject slash = Instantiate(ShortAttack2Prefab, slashSpawnPosition, slashRotation);
        if (transform.localScale.x < 0)
        {
            slash.transform.localScale = new Vector3(-Mathf.Abs(slash.transform.localScale.x), slash.transform.localScale.y, slash.transform.localScale.z);
        }
        else
        {
            slash.transform.localScale = new Vector3(Mathf.Abs(slash.transform.localScale.x), slash.transform.localScale.y, slash.transform.localScale.z);
        }
        yield return new WaitForSeconds(0.1f);
    }

    private IEnumerator LongAttack1()
    {
        yield return new WaitForSeconds(0.2f);
        Vector3 slashSpawnPosition;
        float speed;
        if (transform.localScale.x > 0)
        {
            slashSpawnPosition = transform.position + new Vector3(0.5f, 0, 0);
            speed = LongAttack1Speed;
        }
        else
        {
            slashSpawnPosition = transform.position + new Vector3(-0.5f, 0, 0);
            speed = -LongAttack1Speed;
        }
        Quaternion slashRotation = Quaternion.Euler(0, 0, 0);
        GameObject slash = Instantiate(LongAttack1Prefab, slashSpawnPosition, slashRotation);
        Rigidbody2D rigitBody = slash.GetComponent<Rigidbody2D>();
        if (speed < 0)
        {
            slash.transform.localScale = new Vector3(-Mathf.Abs(slash.transform.localScale.x), slash.transform.localScale.y, slash.transform.localScale.z);
        }
        else
        {
            slash.transform.localScale = new Vector3(Mathf.Abs(slash.transform.localScale.x), slash.transform.localScale.y, slash.transform.localScale.z);
        }
        Vector2 slashDirection = new Vector2(1, 0).normalized;
        rigitBody.velocity = speed * slashDirection;
        yield return new WaitForSeconds(0.1f);
    }
    private IEnumerator LongAttack2()
    {
        yield return new WaitForSeconds(0.3f);
        Vector3 startPosition;
        if (transform.localScale.x > 0)
        {
            startPosition = transform.position + new Vector3(1.5f, -1.45f, 0);
        }
        else
        {
            startPosition = transform.position + new Vector3(-1.5f, -1.45f, 0);
        }
        List<GameObject> instantiatedObjects = new List<GameObject>();

        for (int i = 0; i < LongAttack2Prefab.transform.childCount; i++)
        {
            Transform childTransform = LongAttack2Prefab.transform.GetChild(i);
            Vector3 spawnPosition;
            if (transform.localScale.x > 0)
            {
                spawnPosition = startPosition + new Vector3(i * 1.5f, 0, 0);
            }
            else
            {
                spawnPosition = startPosition + new Vector3(i * -1.5f, 0, 0);
            }
            GameObject instantiatedObject = Instantiate(childTransform.gameObject, spawnPosition, childTransform.rotation);

            instantiatedObjects.Add(instantiatedObject);

            yield return new WaitForSeconds(0.1f);
        }

        foreach (GameObject obj in instantiatedObjects)
        {
            Animator animator = obj.GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetBool("isDestroy", true);
            }
        }
    }
    private IEnumerator Ultimate()
    {
        yield return new WaitForSeconds(0.8f);
        Vector3 birdSpawnPosition;
        float speed;
        if (transform.localScale.x > 0)
        {
            birdSpawnPosition = transform.position + new Vector3(0.5f, 1.25f, 0);
            speed = UltimateSpeed;
        }
        else
        {
            birdSpawnPosition = transform.position + new Vector3(-0.5f, 1.25f, 0);
            speed = -UltimateSpeed;
        }
        Quaternion birdRotation = Quaternion.Euler(0, 0, 0);
        GameObject bird = Instantiate(UltimatePrefab, birdSpawnPosition, birdRotation);
        Rigidbody2D rigitBody = bird.GetComponent<Rigidbody2D>();
        if (speed < 0)
        {
            bird.transform.localScale = new Vector3(-Mathf.Abs(bird.transform.localScale.x), bird.transform.localScale.y, bird.transform.localScale.z);
        }
        else
        {
            bird.transform.localScale = new Vector3(Mathf.Abs(bird.transform.localScale.x), bird.transform.localScale.y, bird.transform.localScale.z);
        }
        Vector2 birdDirection = new Vector2(1, 0).normalized;
        rigitBody.velocity = speed * birdDirection;
        yield return new WaitForSeconds(0.1f);
    }
}


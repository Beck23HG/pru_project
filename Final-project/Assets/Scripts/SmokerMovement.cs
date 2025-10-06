using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SmokerMovement : MonoBehaviour, IMovement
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
    float LongAttack2Speed;
    [SerializeField]
    GameObject UltimatePrefab;
    [SerializeField]
    float forceX;
    [SerializeField]
    float forceY;
    [SerializeField]
    GameObject CanvasPlayer;

    public string MovementType;
    public Image Hp { get; set; }
    public Image Energy { get; set; }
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

    bool isGrounded;
    bool isBusy = false;
    bool isDash = false;
    bool isSitting = false;
    bool canTakeDmg = true;
    void Start()
    {
        Hp.fillAmount = 1;
        rigitBody = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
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
        Energy.fillAmount = CalculateSmo.Instance.GetEnergy();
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
                    CalculateSmo.Instance.ResetEnergy();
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
                CalculateSmo.Instance.DecreaseEnergy(0.2f);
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
                CalculateSmo.Instance.DecreaseEnergy(0.3f);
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
                    CalculateSmo.Instance.ResetEnergy();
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
                CalculateSmo.Instance.DecreaseEnergy(0.2f);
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
                CalculateSmo.Instance.DecreaseEnergy(0.3f);
                isBusy = true;
            }
        }
        Move();

        animator.SetBool("Jump", isJumping);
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
    public void NextAnim()
    {
        animator.SetBool("NextAnim", true);
    }
    public void ResetNextAnim()
    {
        animator.SetBool("NextAnim", false);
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
        if (collision.gameObject.CompareTag("Ground"))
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
            CalculateSmo.Instance.IncreaseEnergy(0.2f);

            // Destroy the "ItemMana" object
            Destroy(collision.gameObject);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
    private IEnumerator ShowFaceAndReturn()
    {
        Time.timeScale = 0f;

        CanvasPlayer.SetActive(true);

        yield return new WaitForSecondsRealtime(2f);

        CanvasPlayer.SetActive(false);

        Time.timeScale = 1f;
    }
    private IEnumerator ShortAttack1()
    {
        yield return new WaitForSeconds(0.2f);

        Vector3 slashSpawnPosition = transform.position;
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
        yield return new WaitForSeconds(0.5f);
        Vector3 slashSpawnPosition;
        if (transform.localScale.x > 0)
        {
            slashSpawnPosition = transform.position + new Vector3(2, 1, 0);
        }
        else
        {
            slashSpawnPosition = transform.position + new Vector3(-2, 1, 0);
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
        for (int i = slash.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = slash.transform.GetChild(i);
            child.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.05f);
        }
        yield return new WaitForSeconds(1.8f);
        Destroy(slash);
    }

    private IEnumerator LongAttack1()
    {
        yield return new WaitForSeconds(0.3f);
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
        yield return new WaitForSeconds(0.5f);

        Vector3[] spawnPositions;
        if (transform.localScale.x > 0)
        {
            spawnPositions = new Vector3[]
            {
            transform.position + new Vector3(0, 5f, 0),
            transform.position + new Vector3(1.5f, 6f, 0),
            transform.position + new Vector3(3f, 7f, 0)
            };
        }
        else
        {
            spawnPositions = new Vector3[]
            {
            transform.position + new Vector3(0, 5f, 0),
            transform.position + new Vector3(-1.5f, 6f, 0),
            transform.position + new Vector3(-3f, 7f, 0)
            };
        }

        // Xác định tốc độ và hướng di chuyển (luôn giữ speed dương)
        float speed = LongAttack2Speed;
        Vector2 slashDirection = new Vector2(transform.localScale.x > 0 ? 1 : -1, -1).normalized; // Di chuyển chéo xuống

        // Rotation dựa vào scale của Player
        Quaternion slashRotation = transform.localScale.x > 0 ? Quaternion.Euler(0, 0, -40) : Quaternion.Euler(0, 0, 40);

        foreach (Vector3 spawnPosition in spawnPositions)
        {
            // Tạo đối tượng prefab tại mỗi vị trí spawn
            GameObject slash = Instantiate(LongAttack2Prefab, spawnPosition, slashRotation);
            Rigidbody2D rigidBody = slash.GetComponent<Rigidbody2D>();

            // Điều chỉnh vận tốc để đối tượng di chuyển theo hướng slashDirection
            rigidBody.velocity = speed * slashDirection;

            // Điều chỉnh scale của mỗi đối tượng tạo ra
            float scaleMultiplier = transform.localScale.x > 0 ? 1 : -1;
            slash.transform.localScale = new Vector3(Mathf.Abs(slash.transform.localScale.x) * scaleMultiplier, slash.transform.localScale.y, slash.transform.localScale.z);

        }
    }
    private IEnumerator Ultimate()
    {
        yield return new WaitForSeconds(0.5f);

        // Tọa độ y và z giữ nguyên, chỉ thay đổi x
        Vector3 spawnPositionOffset = new Vector3(1f, 0, 0);  // Khoảng cách giữa các Prefab

        for (int i = 0; i < 4; i++)
        {
            // Tính vị trí cho Prefab bên phải
            Vector3 rightSpawnPosition = transform.position + spawnPositionOffset * (i + 1);
            GameObject rightUltimate = Instantiate(UltimatePrefab, rightSpawnPosition, Quaternion.identity);
            rightUltimate.transform.localScale = new Vector3(Mathf.Abs(rightUltimate.transform.localScale.x), rightUltimate.transform.localScale.y, rightUltimate.transform.localScale.z);

            // Tính vị trí cho Prefab bên trái
            Vector3 leftSpawnPosition = transform.position - spawnPositionOffset * (i + 1);
            GameObject leftUltimate = Instantiate(UltimatePrefab, leftSpawnPosition, Quaternion.identity);
            leftUltimate.transform.localScale = new Vector3(-Mathf.Abs(leftUltimate.transform.localScale.x), leftUltimate.transform.localScale.y, leftUltimate.transform.localScale.z);

            yield return new WaitForSeconds(0.1f);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canTakeDmg)
        {
            if (collision.gameObject.CompareTag("attack2") || collision.gameObject.CompareTag("attack3"))
            {
                MovementMusic.clip = Takedmgnhe;
                MovementMusic.Play();
                animator.SetInteger("BeingAttack", 1);
                StartCoroutine(HandleDamage(0.05f));
                isBusy = true;
            }
            if (collision.gameObject.CompareTag("MediumAttack2") || collision.gameObject.CompareTag("MediumAttack3"))
            {
                MovementMusic.clip = Takedmgnang;
                MovementMusic.Play();
                animator.SetInteger("BeingAttack", 2);
                StartCoroutine(HandleDamage(0.2f));
                isBusy = true;
            }
            if (collision.gameObject.CompareTag("HardAttack2") || collision.gameObject.CompareTag("HardAttack3"))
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
}
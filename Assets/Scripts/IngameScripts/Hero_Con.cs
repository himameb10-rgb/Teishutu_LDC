using System.Collections.Generic;
using UnityEngine;

public class Hero_Con : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Animator animator;
    [SerializeField] AudioSource audiosource;

    [SerializeField] Hero_Status status;

    [SerializeField] List<AudioClip> SEList = new List<AudioClip>();

    public enum SEs
    {
        JumpSE,
        SpringSE,
        RopeSE,
        BuningSE
    }


    float Input_horizontal;
    float Input_jump;

    Vector3 defaultlocalScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defaultlocalScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();

        // 向きの反転処理（キー入力があった時）
        if (Input_horizontal > 0)
        {
            transform.localScale = new Vector3(1 * defaultlocalScale.x, defaultlocalScale.y, 1 * defaultlocalScale.z); // 右向き
        }
        else if (Input_horizontal < 0)
        {
            transform.localScale = new Vector3(-1 * defaultlocalScale.x, defaultlocalScale.y, 1 * defaultlocalScale.z); ;  // 左向き
        }

        // アニメーション更新 条件はジャンプアニメーションが追加されたら直すこと
        if (Input_horizontal != 0 && status.GetisGrounded())
        {
            animator.SetFloat("Speed", 1);
        }
        else
        {
            animator.SetFloat("Speed", 0);
        }

        if (Input_jump != 0 && status.GetisGrounded())
        {
            Jump();
        }
    }

    // 物理移動は FixedUpdate で実行する
    void FixedUpdate()
    {
        Move();
    }

    private void GetInput()
    {
        // 入力の取得
        Input_horizontal = Input.GetAxisRaw("Horizontal");
        Input_jump = Input.GetAxisRaw("Jump");
    }

    private void Move()
    {
        rb.linearVelocity = new Vector2(Input_horizontal * status.GetSpeed(), rb.linearVelocity.y);

        if(status.GetisHanging() && Input_jump != 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, status.GetSpeed());
            PlaySE(SEs.RopeSE);
        }
    }

    private void Jump()
    {
        float targetjumppower;

        if (status.GetisLightWeight())
        {
            targetjumppower = Mathf.Sqrt(2f * 9.81f * status.GetJumpHight() * 2);
            PlaySE(SEs.SpringSE);
        }
        else
        {
            targetjumppower = Mathf.Sqrt(2f * 9.81f * status.GetJumpHight());
            PlaySE(SEs.JumpSE);
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, targetjumppower);

        animator.SetTrigger("StartJump");
    }

    public void PlaySE(SEs se)
    {
        if (!(audiosource.isPlaying && audiosource.clip == SEList[(int)se]))
        {
            audiosource.Stop();
            audiosource.clip = SEList[(int)se];
            audiosource.Play();
        }
    }

    public void MigrationToFallAnimation()
    {
        animator.SetBool("Fall", true);
    }

    public void MigrationFromFallAnimation()
    {
        animator.SetBool("Fall", false);
    }

    public void FinishLandingAnimation()
    {
        animator.SetTrigger("EndJump");
    }
}

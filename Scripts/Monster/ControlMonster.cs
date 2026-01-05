using UnityEngine;
using UnityEngine.AI;

public class ControlMonster : MonoBehaviour
{
    NavMeshAgent navMeshAgent;
    Transform Target;
    Animator animator;

    public static bool PunchAttack = false;

    private bool wasMoving = false;

    // Cooldown control
    private bool canAttack = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Target == null)
        {
            Target = GameObject.FindGameObjectWithTag("Player").transform;
        }
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        navMeshAgent.destination = Target.position;
        Walking();
        Attack();
        HandleDie();
    }

    void Walking()
    {
        bool isMoving = navMeshAgent.velocity.magnitude > 0.1f;

        if (isMoving)
        {
            animator.SetBool("isWalking", true);
        }
        else if (!isMoving)
        {
            animator.SetBool("isWalking", false);
        }

        wasMoving = isMoving;
    }

    void Attack()
    {
        if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
        {
            navMeshAgent.isStopped = true;

            if (canAttack)
            {
                animator.SetBool("isPunch", true);
                canAttack = false;
                StartCoroutine(AttackCooldown());
            }
            else
            {
                animator.SetBool("isPunch", false);
            }
        }
        else
        {
            animator.SetBool("isPunch", false);
            navMeshAgent.isStopped = false;
        }

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("PunchAttack"))
        {
            navMeshAgent.isStopped = true;
        }
    }

    private System.Collections.IEnumerator AttackCooldown()
    {
        // กลับไปท่า Idle
        yield return new WaitForSeconds(0.2f);
        animator.SetBool("isPunch", false);

        // รอ 2 วิ ก่อนโจมตีอีกครั้ง
        yield return new WaitForSeconds(2f);
        canAttack = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Weapon")
        {
            Debug.Log("Monster Dead");
            navMeshAgent.isStopped = true;
            animator.SetTrigger("Dead");
            Destroy(gameObject, 3f);
        }
    }

    void HandleDie()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("Dying"))
        {
            navMeshAgent.isStopped = true;
        }
    }

    // void PlayerDead()
    // {
    //     //if (MovePlayer.PlayerIsDead() == true)
    //     //{
    //     //    navMeshAgent.isStopped = true;
    //     //    animator.SetBool("isWalking", false);
    //     //    animator.SetBool("isPunch", false);

    //     //}
    // }

    public void BeginAttack()
    {
        PunchAttack = true;
    }
}

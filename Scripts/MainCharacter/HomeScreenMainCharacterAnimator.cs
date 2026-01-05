using UnityEngine;
using System.Collections;

public class HomeScreenMainCharacterAnimator : MonoBehaviour
{

    Animator animator;
    private const string idleTrigger = "Idle_1";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(Idle());
        Cursor.visible = true;
    }

    // Update is called once per frame
    void Update()
    {
        Cursor.visible = true;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Application.Quit();
        }
    }

    private IEnumerator Idle()
    {
        while (true)
        {
            yield return new WaitForSeconds(20);
            if (animator != null)
                animator.SetTrigger(idleTrigger);
        }
    }
}

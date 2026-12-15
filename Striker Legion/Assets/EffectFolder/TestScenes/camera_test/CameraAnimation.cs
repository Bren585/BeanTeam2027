using UnityEngine;
using UnityEngine.InputSystem;

public class CameraAnimation : MonoBehaviour
{
    Animator animator;
    public InputActionReference inputRef;
    Transform preTransform;
    bool isMoving = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && isMoving == false)
        {
            animator.Play("VicPerCam");
            isMoving = true;
        }

        if (preTransform != transform)
            isMoving = true;
        else
            isMoving = false;

        preTransform = transform;
    }
}

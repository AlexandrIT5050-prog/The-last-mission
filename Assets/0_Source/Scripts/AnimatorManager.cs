using UnityEngine;

public class AnimatorManager : MonoBehaviour
{
    Animator animator;
    float snappedHorizonatal;
    float snappedVertical;

    private void Awake()
    {
        animator = GetComponent<Animator>();   
    }

    public void HandleAnimatorValues(float horizontalMovement, float verticalMovement)
    {
        if (horizontalMovement > 0) snappedHorizonatal = 1;
        else if (horizontalMovement < 0) snappedHorizonatal = -1;
        else snappedHorizonatal = 0;

        if (verticalMovement > 0) snappedVertical = 1;
        else if (verticalMovement < 0) snappedVertical = -1;
        else snappedVertical = 0;


        animator.SetFloat("Horizontal", snappedHorizonatal, 0.1f, Time.deltaTime);
        animator.SetFloat("Vertical", snappedVertical, 0.1f, Time.deltaTime); 
    }
}

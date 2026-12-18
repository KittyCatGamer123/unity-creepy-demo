using UnityEngine;

public class SwimmingCharacter : MonoBehaviour
{
    [SerializeField] private Animator swimAnimator;

    public void PlayAnimation()
    {
        swimAnimator.SetBool("SwimmingActive", true);
    }
}

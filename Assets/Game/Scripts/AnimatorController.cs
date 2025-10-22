using UnityEngine;
using Mirror;

public class AnimatorController : NetworkBehaviour
{
    [SerializeField] private NetworkAnimator netAnim;

    private float currentSpeed;
    private bool isGrounded;
    private bool isCrouching;
    private bool isJumping;

    public void SetAnimatorValues(float _speed, bool _isGrounded, bool _isCrouching, bool _isJumping)
    {
        netAnim.animator.SetFloat("MoveSpeed", _speed);
        netAnim.animator.SetBool("IsGrounded", _isGrounded);
        netAnim.animator.SetBool("IsCrouching", _isCrouching);
        netAnim.animator.SetBool("IsJumping", _isJumping);
    }
}
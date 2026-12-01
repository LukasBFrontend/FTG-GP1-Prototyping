using System.Collections;
using UnityEngine;

public class PlayerBodyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody2D rootRigidbody;
    [SerializeField] Rigidbody2D headRigidbody;
    [SerializeField] SpringJoint2D springJoint;

    [Header("Spring Mechanics")]
    [Tooltip("For how long should the spring joint relax before stiffening?")]
    [SerializeField] private float relaxDuration = 1;
    [SerializeField] private float relaxedFrequency = 1;
    [SerializeField] private float stiffFrequency = 10;
    [SerializeField] private float jumpInterval = 5;

    [Header("Rotation")]
    [SerializeField] private float headSpeed = 7.5f;

    private static WaitForSeconds waitForSecondsRelax, waitForSecondsJump;

    public void Jump()
    {
        StartCoroutine(JumpRoutine());
    }

    /// <param name="input">A value between -1 and 1</param>
    public void Tilt(float input)
    {
        Vector3 direction = (headRigidbody.transform.position - rootRigidbody.transform.position).normalized;
        Vector3 perpendicular = Vector3.Cross(direction, Vector3.forward);

        headRigidbody.AddForce(perpendicular * headSpeed * input, ForceMode2D.Impulse);
        rootRigidbody.AddForce(-perpendicular * headSpeed * input, ForceMode2D.Impulse);
    }

    private void Awake()
    {
        waitForSecondsRelax ??= new(relaxDuration);
        waitForSecondsJump ??= new(jumpInterval);
    }

    private void Start()
    {
        StartCoroutine(JumpPeriodicallyRoutine());
    }

    private IEnumerator JumpRoutine()
    {
        springJoint.frequency = relaxedFrequency;
        springJoint.distance = 1;
        yield return waitForSecondsRelax;
        springJoint.frequency = stiffFrequency;
        springJoint.distance = 1.5f;
    }

    private IEnumerator JumpPeriodicallyRoutine()
    {
        while (true)
        {
            StartCoroutine(JumpRoutine());
            yield return waitForSecondsJump;
        }
    }
}

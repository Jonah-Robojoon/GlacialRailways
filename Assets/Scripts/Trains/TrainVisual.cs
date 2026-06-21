using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Android;
using static UnityEngine.ParticleSystem;

public class TrainVisual : MonoBehaviour
{
    [SerializeField] private Vector2 horizontalParticleOffset;
    [SerializeField] private Vector2 verticalParticleOffset;
    [SerializeField] private Vector2 diagonalParticleOffset;

    [SerializeField] private GameObject particle;

    private Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
    }
    public void SetVisualAngle(float angle)
    {
        Debug.Log(angle);
        // Normalize to 0-360
        angle = (angle % 360 + 360) % 360;

        // Get which of the 8 directions this falls into
        int direction = Mathf.FloorToInt((angle + 22.5f) / 45f) % 8;

        switch (direction)
        {
            case 0:
                // Facing 0°
                transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, 0));
                transform.localScale = new Vector3(1, 1, 1);
                particle.transform.localPosition = horizontalParticleOffset;
                animator.Play("horizontal_train");
                break;

            case 1:
                // Facing 45°
                transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, 0));
                transform.localScale = new Vector3(1, 1, 1);
                particle.transform.localPosition = diagonalParticleOffset;
                animator.Play("diagonalUp_train");
                break;

            case 2:
                // Facing 90°
                transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, 0));
                transform.localScale = new Vector3(1, 1, 1);
                particle.transform.localPosition = verticalParticleOffset;
                animator.Play("vertical_train");
                break;

            case 3:
                // Facing 135°
                transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, 0));
                transform.localScale = new Vector3(-1, 1, 1);
                particle.transform.localPosition = verticalParticleOffset;
                animator.Play("diagonalUp_train");
                break;

            case 4:
                // Facing 180°
                transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, 0));
                transform.localScale = new Vector3(-1, 1, 1);
                particle.transform.localPosition = horizontalParticleOffset;
                animator.Play("horizontal_train");
                break;

            case 5:
                // Facing 225°
                transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, 0));
                transform.localScale = new Vector3(-1, -1, 1);
                particle.transform.localPosition = verticalParticleOffset;
                animator.Play("diagonalUp_train");
                break;

            case 6:
                // Facing 270°
                transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, 0));
                transform.localScale = new Vector3(1, -1, 1);
                particle.transform.localPosition = verticalParticleOffset;
                animator.Play("vertical_train");
                break;

            case 7:
                // Facing 315°
                transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, 0));
                transform.localScale = new Vector3(1, -1, 1);
                particle.transform.localPosition = verticalParticleOffset;
                animator.Play("diagonalUp_train");
                break;
        }
    }
}

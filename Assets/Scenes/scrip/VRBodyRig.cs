using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRBodyRig : MonoBehaviour
{
    [Header("Target Objects")]
    public Transform headTarget;      // Head Target из IK_Head
    public Transform leftHandTarget;  // Target из IK_LeftArm
    public Transform rightHandTarget; // Target из IK_RightArm

    [Header("VR References")]
    public Transform head;            // Камера (обычно XR Origin/Camera Offset/Main Camera)
    public Transform leftController;  // Левый контроллер (обычно XR Origin/LeftHand Controller)
    public Transform rightController; // Правый контроллер

    void LateUpdate()
    {
        if (headTarget != null && head != null)
            headTarget.position = head.position;

        if (leftHandTarget != null && leftController != null)
        {
            leftHandTarget.position = leftController.position;
            leftHandTarget.rotation = leftController.rotation;
        }

        if (rightHandTarget != null && rightController != null)
        {
            rightHandTarget.position = rightController.position;
            rightHandTarget.rotation = rightController.rotation;
        }
    }
}
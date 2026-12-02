using UnityEngine;

public class WristMenuController : MonoBehaviour
{
    [Tooltip("The custom anchor we just created (LeftWristAnchor).")]
    public Transform wristBoneTransform;
    
    [Tooltip("The menu GameObject (Canvas) to activate.")]
    public GameObject menuToActivate;

    [Tooltip("How much the palm needs to face the camera. 0.5 is 45 degrees.")]
    public float activationThreshold = 0.5f;

    private void Start()
    {
        if (menuToActivate != null)
            menuToActivate.SetActive(false);
    }

    void Update()
    {
        if (wristBoneTransform == null || menuToActivate == null || Camera.main == null)
            return;

        // Direction from wrist to camera
        Vector3 directionToCamera = (Camera.main.transform.position - wristBoneTransform.position).normalized;
        
        // The forward vector of our custom wrist anchor
        Vector3 palmNormal = wristBoneTransform.forward;

        // Dot product: 1 means looking perfectly straight at it, -1 means facing away.
        float dotProduct = Vector3.Dot(palmNormal, directionToCamera);

        // If the dot product is greater than our threshold, show the menu
        if (dotProduct > activationThreshold)
        {
            if (!menuToActivate.activeSelf) menuToActivate.SetActive(true);
        }
        else
        {
            if (menuToActivate.activeSelf) menuToActivate.SetActive(false);
        }
    }
}
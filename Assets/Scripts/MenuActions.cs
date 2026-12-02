using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuActions : MonoBehaviour
{
    [Tooltip("Drag your left and right hand visual objects here.")]
    public GameObject[] handVisualizations; 

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RestartTask()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToggleHandVisualization()
    {
        if (handVisualizations != null && handVisualizations.Length > 0)
        {
            // Check the state of the first object in the array
            bool currentState = handVisualizations[0].activeSelf;
            
            // Loop through and set all hands to the opposite state
            foreach (var hand in handVisualizations)
            {
                if (hand != null) hand.SetActive(!currentState);
            }
            
            Debug.Log($"Hands toggled: {!currentState}");
        }
    }
}
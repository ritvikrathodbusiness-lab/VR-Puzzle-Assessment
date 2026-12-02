using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle Setup")]
    public PuzzleSocket[] allSockets; // Drag your 3 sockets here

    [Header("Door Setup")]
    public Animator doorAnimator;
    public string doorBoolParameter = "doorOpen"; // Must match your Animator parameter exactly
    public GameObject WinTxt;

    // This function is called by the sockets whenever their state changes
    public void CheckPuzzleState()
    {
        int solvedCount = 0;

        // Count how many sockets currently have the correct object
        foreach (var socket in allSockets)
        {
            if (socket.IsSolved)
            {
                solvedCount++;
            }
        }

        Debug.Log($"Puzzle Manager: {solvedCount} / {allSockets.Length} solved.");

        // If all sockets are solved, open the door
        if (solvedCount >= allSockets.Length)
        {
            if (doorAnimator != null)
                doorAnimator.SetBool(doorBoolParameter, true);
                WinTxt.SetActive(true);
        }
        else
        {
            // If an object is removed (or wrong object placed), close the door
            if (doorAnimator != null)
                doorAnimator.SetBool(doorBoolParameter, false);
        }
    }
}
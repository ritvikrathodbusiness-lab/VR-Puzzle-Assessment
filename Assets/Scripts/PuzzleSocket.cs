using UnityEngine;
using System.Collections;

public class PuzzleSocket : MonoBehaviour
{
    [Header("Validation")]
    public string correctTag; 

    [Header("Materials")]
    public Material defaultMaterial; // Gray
    public Material successMaterial; // Green
    public Material wrongMaterial;   // Red

    [Header("Respawn Settings")]
    public Vector3 respawnPosition; 
    public float respawnDelay = 0.5f; 

    [Header("Manager Reference")]
    public PuzzleManager puzzleManager; 

    private MeshRenderer socketRenderer;
    private bool isSolved = false;
    private float lastSnapTime = 0f; // NEW: Tracks when we last snapped

    public bool IsSolved => isSolved; 

    void Start()
    {
        socketRenderer = GetComponent<MeshRenderer>();
        if (socketRenderer != null && defaultMaterial != null)
            socketRenderer.material = defaultMaterial;
    }

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return; 

        if (other.CompareTag(correctTag))
        {
            if (isSolved) return; 
            HandleCorrectPlacement(other.gameObject, rb);
        }
        else
        {
            HandleIncorrectPlacement(other.gameObject, rb);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(correctTag) && isSolved)
        {
            // NEW: If the object just snapped less than 0.5 seconds ago, 
            // ignore this exit. It's just physics jitter, not the player grabbing it.
            if (Time.time - lastSnapTime < 0.5f) return;

            isSolved = false;
            if (socketRenderer != null && defaultMaterial != null)
                socketRenderer.material = defaultMaterial;
                
            Rigidbody rb = other.attachedRigidbody;
            if (rb != null) rb.isKinematic = false;

            if (puzzleManager != null) puzzleManager.CheckPuzzleState(); 
        }
    }

    private void HandleCorrectPlacement(GameObject shape, Rigidbody rb)
    {
        isSolved = true;
        lastSnapTime = Time.time; // NEW: Record the time of the snap

        if (socketRenderer != null && successMaterial != null)
            socketRenderer.material = successMaterial;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayCorrectSound(transform.position);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true; 
        
        shape.transform.position = transform.position;
        shape.transform.rotation = transform.rotation;

        if (puzzleManager != null) puzzleManager.CheckPuzzleState(); 
    }

    private void HandleIncorrectPlacement(GameObject shape, Rigidbody rb)
    {
        if (socketRenderer != null && wrongMaterial != null)
            socketRenderer.material = wrongMaterial;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayIncorrectSound(transform.position);

        if (isSolved)
        {
            isSolved = false;
            if (puzzleManager != null) puzzleManager.CheckPuzzleState();
        }

        rb.isKinematic = false;
        rb.AddForce(Vector3.up * 2f, ForceMode.Impulse); 

        StartCoroutine(RespawnObject(shape, rb));
    }

    private IEnumerator RespawnObject(GameObject shape, Rigidbody rb)
    {
        yield return new WaitForSeconds(respawnDelay);
        
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero; 
        rb.angularVelocity = Vector3.zero;

        shape.transform.position = respawnPosition;

        if (socketRenderer != null && defaultMaterial != null)
            socketRenderer.material = defaultMaterial;
    }
}
using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public enum Side { Left, Right }
    [SerializeField] private Side side;
    [SerializeField] private GameManager gm;
    [SerializeField] private string ballTag = "Ball";

    [Header("Sound Effects")]
    [SerializeField] private AudioClip goalSound;  
    [SerializeField] private AudioClip failSound;   

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = FindObjectOfType<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!gm) return;

        bool isBall = other.CompareTag(ballTag) ||
                     (other.attachedRigidbody && other.attachedRigidbody.CompareTag(ballTag));
        if (!isBall) return;

        if (side == Side.Left)
        {
            gm.ScoreLeft();
            if (failSound && audioSource) audioSource.PlayOneShot(failSound);
        }
        else
        {
            gm.ScoreRight();
            if (goalSound && audioSource) audioSource.PlayOneShot(goalSound);
        }
    }
}

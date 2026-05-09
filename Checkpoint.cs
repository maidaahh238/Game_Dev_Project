using UnityEngine;

/// <summary>
/// Checkpoint zone that updates the player's respawn point when entered.
/// Place on road sections with a Box Collider set as trigger.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private bool isFinishLine = false;
    [SerializeField] private ParticleSystem checkpointEffect;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        Vector3 spawnPos = respawnPoint != null ? respawnPoint.position : transform.position;
        Quaternion spawnRot = respawnPoint != null ? respawnPoint.rotation : transform.rotation;

        if (isFinishLine)
        {
            GameManager.Instance?.OnFinishLineReached();

            if (checkpointEffect != null)
                checkpointEffect.Play();
        }
        else
        {
            GameManager.Instance?.OnCheckpointReached(spawnPos, spawnRot);

            if (checkpointEffect != null)
                checkpointEffect.Play();
        }
    }

    /// <summary>
    /// Reset checkpoint so it can be triggered again (for level restart).
    /// </summary>
    public void ResetCheckpoint()
    {
        triggered = false;
    }
}

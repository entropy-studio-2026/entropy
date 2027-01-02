using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] float deathHeight = -10f;

    [SerializeField] PlayerControls playerControls;
    [SerializeField] PlayerInteraction playerInteraction;
    [SerializeField] RunningAduio runningAudio;
    [SerializeField] PauseMenu pauseMenu;
    [SerializeField] DeathMenu deathMenu;

    bool isDead;

    void Update()
    {
        if (isDead || Time.timeScale == 0f)
            return;

        if (transform.position.y < deathHeight)
            Die();
    }

    void Die()
    {
        isDead = true;

        pauseMenu.StopAllCoroutines();
        pauseMenu.enabled = false;
        playerControls.enabled = false;
        playerInteraction.enabled = false;
        runningAudio.enabled = false;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        deathMenu.Show();
    }
}

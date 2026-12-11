using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverPanel : UIPanel
{
    private static readonly int Death = Animator.StringToHash("Death");
    
    [SerializeField] private TMP_Text gameOverField;
    [SerializeField] private float zoomTime = 2f;
    [SerializeField] private AnimationCurve zoomCurve;
    [SerializeField] private SpriteRenderer zoomBackground;
    [SerializeField] private float playerDeathAnimTime = 1.5f;
    [SerializeField] private float zoomFov;
    [SerializeField] private float bulletOpacity = 0.2f;
    [SerializeField] private UnityEvent chronoDisplay;

    private Camera _cam;
    private Vector2 _camStartPos;
    private float _startFov;

    public void Display(bool win)
    {
        Open();
        
        if (gameOverField) gameOverField.text = win ? "You win!" : "You lose!";
    }

    public IEnumerator DieRoutine(Player player, Bullet bullet)
    {
        _cam = Camera.main;
        if (_cam)
        {
            _camStartPos = _cam.transform.position;
            _startFov = _cam.orthographicSize;
        }
        
        Time.timeScale = 0;
        zoomBackground.color = new Color(0.08f, 0.08f, 0.08f, 1f);
        
        player.SetDeathLayer();
        bullet.SetDeathLayer(bulletOpacity);

        float t = 0f;
        bool playerDeathAnimStarted = false;

        while (t < zoomTime)
        {
            t += Time.unscaledDeltaTime;
            float zoom = zoomCurve.Evaluate(t);

            if (!playerDeathAnimStarted && t >= playerDeathAnimTime)
            {
                playerDeathAnimStarted = true;
                player.TriggerAnim(Death);
                gameObject.SetActive(true);
            }

            Vector2 camPos = Vector2.Lerp(_camStartPos, Player.Pos, zoom);
            _cam.transform.position = new Vector3(camPos.x, camPos.y, _cam.transform.position.z);
            _cam.orthographicSize = Mathf.Lerp(_startFov, zoomFov, zoom);
            
            yield return null;
        }
    }

    public void Restart()
    {
        Close();
        
        Game.Instance.SetTransfer();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void DisplayChrono()
    {
        chronoDisplay.Invoke();
    }
}

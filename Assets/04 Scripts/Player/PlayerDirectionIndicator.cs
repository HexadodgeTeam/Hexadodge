using UnityEngine;

public class PlayerDirectionIndicator : MonoBehaviour
{
    [SerializeField] private float minScaleX = 0.65f;
    [SerializeField] private float maxScaleX = 1.2f;
    [SerializeField] private float minGhostScale = 0.5f;
    [SerializeField] private float maxGhostScale = 0.8f;
    [SerializeField] private Transform ghost;

    public void SetScale01(float scale01)
    {
        transform.localScale = new Vector3(Mathf.Lerp(minScaleX, maxScaleX, scale01), 1, 1);

        float ghostScale = Mathf.Lerp(minGhostScale, maxGhostScale, scale01);
        ghost.localScale = new Vector3(ghostScale, ghostScale, 1);
    }

    public void IsInputting(bool visibility)
    {
        gameObject.SetActive(visibility);
        ghost.gameObject.SetActive(visibility);
    }

    public void SetGhostPosition(Vector3 position)
    {
        ghost.position = position;
        float rotation = Vector2.SignedAngle(Vector2.right, position - transform.position);
        transform.localEulerAngles = new Vector3(0f, 0f, rotation);
    }
}

using UnityEngine;

[CreateAssetMenu(fileName = "B_Name", menuName = "Scriptable Objects/Bullets/Bullet")]
public class BulletData : ScriptableObject
{
    public BulletTransform transform;
    public BulletProperties properties;
    public BulletAnimation animation;
}
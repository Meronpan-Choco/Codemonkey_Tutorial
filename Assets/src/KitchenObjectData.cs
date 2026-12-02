using UnityEngine;

[CreateAssetMenu()]
public class KitchenObjectData : ScriptableObject
{
    public Transform prefab;
    public Sprite    sprite;
    public string    objectName;
}
using UnityEngine;

public class KitchenObject : MonoBehaviour
{
    [SerializeField] private KitchenObjectData kitchenObjectData;

    private ClearCounter _clearCounter;

    public KitchenObjectData GetKitchenObjectData()
    {
        return kitchenObjectData;
    }

    public void SetClearCounter(ClearCounter clearCounter)
    {
        if (this._clearCounter != null)
        {
            this._clearCounter.clearKitchenObject();
        }

        this._clearCounter = clearCounter;

        if (clearCounter.HasKitchenObject())
        {
            Debug.LogError("このカウンターにはすでにキッチンオブジェクトがあります");
        }

        _clearCounter.SetKitchenObject(this);

        transform.parent        = clearCounter.GetKitchenObjectFllowTransform();
        transform.localPosition = Vector3.zero;
    }

    public ClearCounter GetClearCounter()
    {
        return _clearCounter;
    }
}
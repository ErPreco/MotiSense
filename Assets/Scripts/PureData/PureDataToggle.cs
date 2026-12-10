using UnityEngine;

public abstract class PureDataToggle : MonoBehaviour
{
    public bool Value { get; private set; }

    public void Send()
    {
        Value = !Value;
    }
}

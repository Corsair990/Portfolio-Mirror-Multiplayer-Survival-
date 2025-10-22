using UnityEngine;

public class Utils : MonoBehaviour
{
    public static byte QuantizeMoveInput(float _value)
    {
        byte value = (byte)((_value + 1.0f) * 127.5f);

        return value;
    }

    public static float DequantizeMoveInput(byte _value)
    {
        float value = ((float)_value / 127.5f) - 1.0f;

        return value;
    }
}

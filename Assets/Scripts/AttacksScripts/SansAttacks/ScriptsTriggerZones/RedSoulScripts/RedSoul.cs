using UnityEngine;

public class RedSoul : MonoBehaviour
{
    public void RedMethod(ref bool _blueI, ref bool _blueII, ref bool _blueIII)
    {
        if (_blueI)
        {
            _blueI = false;
        }

        if (_blueII)
        {
            _blueII = false;
        }

        if (_blueIII)
        {
            _blueIII = false;
        }
    }
}
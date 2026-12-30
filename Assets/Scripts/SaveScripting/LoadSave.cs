using UnityEngine;

public class LoadSave : MonoBehaviour
{
    public SaveManager _saveLoader;
    public GameObject[] LentaUndertale;

    public void Start()
    {
        SaveScript data = _saveLoader.LoadGame();

        if (data != null)
        {
            _IfMethod(data._win, true, LentaUndertale[0], false);
            _IfMethod(data._win, true, LentaUndertale[1], true);

            _IfMethod(data._winManeken, true, LentaUndertale[2], false);
            _IfMethod(data._winManeken, true, LentaUndertale[3], true);

            _IfMethod(data._killManeken, true, LentaUndertale[2], false);
            _IfMethod(data._killManeken, true, LentaUndertale[4], true);
            
            _IfMethod(data._spareToriel, true, LentaUndertale[5], false);
            _IfMethod(data._spareToriel, true, LentaUndertale[6], true);

            _IfMethod(data._killToriel, true, LentaUndertale[5], false);
            _IfMethod(data._killToriel, true, LentaUndertale[7], true);

            _IfMethod(data._sparePapyrus, true, LentaUndertale[8], false);
            _IfMethod(data._sparePapyrus, true, LentaUndertale[9], true);

            _IfMethod(data._killPapyrus, true, LentaUndertale[8], false);
            _IfMethod(data._killPapyrus, true, LentaUndertale[10], true);

            _IfMethod(data._spareUndyne, true, LentaUndertale[11], false);
            _IfMethod(data._spareUndyne, true, LentaUndertale[13], true);

            _IfMethod(data._killUndyne, true, LentaUndertale[11], false);
            _IfMethod(data._killUndyne, true, LentaUndertale[14], true);

            _IfMethod(data._killUndyne, true, LentaUndertale[12], false);
            _IfMethod(data._killUndyne, true, LentaUndertale[14], true);

            _IfMethod(data._winMettaton, true, LentaUndertale[15], false);
            _IfMethod(data._winMettaton, true, LentaUndertale[16], true);
            
            _IfMethod(data._spareMaffet, true, LentaUndertale[17], false);
            _IfMethod(data._spareMaffet, true, LentaUndertale[18], true);

            _IfMethod(data._killMaffet, true, LentaUndertale[17], false);
            _IfMethod(data._killMaffet, true, LentaUndertale[19], true);

            _IfMethod(data._spareMettatonEXE, true, LentaUndertale[20], false);
            _IfMethod(data._spareMettatonEXE, true, LentaUndertale[21], true);

            _IfMethod(data._killMettatonEXE, true, LentaUndertale[20], false);
            _IfMethod(data._killMettatonEXE, true, LentaUndertale[22], true);

            _IfMethod(data._killMettatonEXE, true, LentaUndertale[23], false);
            _IfMethod(data._killMettatonEXE, true, LentaUndertale[22], true);

            _IfMethod(data._spareSans, true, LentaUndertale[24], false);
            _IfMethod(data._spareSans, true, LentaUndertale[25], true);

            _IfMethod(data._killSans, true, LentaUndertale[27], false);
            _IfMethod(data._killSans, true, LentaUndertale[26], true);
        }
    }

    private void _IfMethod(bool _data, bool _winer, GameObject _GameObj, bool _setActive)
    {
        if (_data == _winer)
        {
            _GameObj.SetActive(_setActive);
        }
    }
}
using UnityEngine;

public class BPMController : MonoBehaviour
{

    [SerializeField] private JuegoRitmoMPR121 _ritmoScript;
    [SerializeField] private float _bpm;


    void Update()
    {
        float perSecond=_bpm / 60;
        float margin = 1 / perSecond;
        Debug.Log(_bpm+" BPM, calculated "+margin+" seconds between notes");
        _ritmoScript.segundosEntreNotas = margin;
    }
}

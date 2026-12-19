using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class InterfaceManagement : MonoBehaviour
{
    [SerializeField] private GameObject _timeManager;
    private TimeManagement _timeManagement;
    [SerializeField] private TextMeshProUGUI textCronometer;
    [SerializeField] private TextMeshProUGUI daysText;


    void Start()
    {
        _timeManagement = _timeManager.GetComponent<TimeManagement>();
    }

    // Update is called once per frame
    void Update()
    {
        daysText.text = $"Day {_timeManagement._days:00}";
        textCronometer.text = $"{_timeManagement._hours:00}:{_timeManagement._minutes:00}:{_timeManagement._seconds:00}";  
    }
}

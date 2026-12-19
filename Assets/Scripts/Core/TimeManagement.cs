using UnityEngine;

public class TimeManagement : MonoBehaviour
{
    private double elapsedTime;
    [SerializeField] private float timeMultiplier = 250f;

    public int _days {get; private set;}
    public int _hours {get; private set;}
    public int _minutes {get; private set;}
    public double _seconds {get; private set;}

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime * timeMultiplier;


        _days = (int)(elapsedTime / 86400); // Dias passados

        int divisionForHours = (int)(elapsedTime / 3600); // Quantidade de horas completas

        _hours = divisionForHours % 24; // Horas reais passadas

        int amountOfSecondsInOneHour = (int)(elapsedTime % 3600); // Quantidade de segundos restantes dentro de uma hora

        int divisionForMinutes = amountOfSecondsInOneHour / 60; // Conversão de segundos restantes em minutos completos

        _minutes = divisionForMinutes % 60; // Limitação dos minutos entre 0 e 59;

        _seconds = elapsedTime % 60; // Segundos restantes


    }
}

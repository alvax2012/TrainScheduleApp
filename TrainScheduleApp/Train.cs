using System;
using System.Collections.Generic;
using System.Text;

namespace TrainScheduleApp
{
    [Serializable]
    public class Train
    {
        public string Destination { get; set; }  // Пункт назначения
        public int TrainNumber { get; set; }     // Номер поезда
        public string DepartureTime { get; set; } // Время отправления

        public Train()
        {
            Destination = "";
            TrainNumber = 0;
            DepartureTime = "";
        }

        public Train(string destination, int trainNumber, string departureTime)
        {
            Destination = destination;
            TrainNumber = trainNumber;
            DepartureTime = departureTime;
        }

        // Метод для отображения информации о поезде
        public override string ToString()
        {
            return $"Поезд №{TrainNumber} | Направление: {Destination} | Отправление: {DepartureTime}";
        }
    }
}

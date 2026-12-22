
using System;

delegate void TemperatureHandler(double temperature);


class WeatherStation
{
 
    public event TemperatureHandler TemperatureChanged;

    public void SetTemperature(double temperature)
    {
        Console.WriteLine(
            "\nWeather Station: Temperature updated to "
            + temperature + " C");

        TemperatureChanged?.Invoke(temperature);
    }
}


class MobileApp
{
    public void ShowTemperature(double temperature)
    {
        Console.WriteLine(
            "Mobile App: Current temperature is "
            + temperature + " C");
    }
}


class Website
{
    public void DisplayTemperature(double temperature)
    {
        Console.WriteLine(
            "Website: Temperature updated to "
            + temperature + " C");
    }
}

class Program
{
    static void Main(string[] args)
    {
        WeatherStation station = new WeatherStation();

        MobileApp mobile = new MobileApp();
        Website website = new Website();

       

        station.TemperatureChanged += mobile.ShowTemperature;
        station.TemperatureChanged += website.DisplayTemperature;

        
        station.SetTemperature(30);

        station.TemperatureChanged -= website.DisplayTemperature;

       
        station.SetTemperature(35);

        Console.ReadLine();
    }
}

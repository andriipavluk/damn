using Database;
namespace StacjaPogody
{
    internal class Utils
    {
        internal Weather ChangeWeather(Weather weather)
        {
            var objectToChange = new Weather();
            Console.WriteLine($"Weather measured by: {weather.MeasuredBy}");
            objectToChange.MeasuredBy = "Station A";
            return objectToChange;
        }
    }
}

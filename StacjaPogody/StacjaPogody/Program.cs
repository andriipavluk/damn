using Database;
using StacjaPogody;

Console.WriteLine("Enter the weather measurement:");
Console.ReadKey();

var weather1 = new Weather();
var weather2 = new Weather();

var utils = new Utils();

weather2 = utils.ChangeWeather(weather1);

Console.WriteLine($"Weather measured by: {weather1.MeasuredBy}");
Console.WriteLine($"Weather1 measured by: {weather2.MeasuredBy}");
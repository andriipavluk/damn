namespace Database
{
    public class Weather
    {
        public int id { get; set; }
        public string MeasuredBy { get; set; } = string.Empty;
        public DateTime MeasurementDate { get; set; }
    }
}

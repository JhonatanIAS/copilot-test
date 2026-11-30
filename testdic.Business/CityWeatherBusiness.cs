namespace testdic.Business
{
    class CityWeatherBusiness : ICityWeatherBusiness
    {
        public int GetRandomTemperature()
        {
            return Random.Shared.Next(-20, 55);
        }
    }
}

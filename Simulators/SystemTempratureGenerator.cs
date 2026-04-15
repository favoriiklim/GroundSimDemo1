namespace GroundSimDemo1;

public class SystemTempratureGenerator
{
    private readonly Random random = new Random();

    private const double EarthRadiusKm = 6371.0;
    private const double AltitudeKm = 500.0;
    private const double Mu = 398600.0;

    private readonly double orbitalPeriodSec;

    public SystemTempratureGenerator()
    {
        double semiMajorAxisKm = EarthRadiusKm + AltitudeKm;
        orbitalPeriodSec = 2.0 * Math.PI * Math.Sqrt(Math.Pow(semiMajorAxisKm, 3) / Mu);
    }

    public float GetTemperature(uint unixTime)
    {
        double t = unixTime % orbitalPeriodSec;

        double avgTempK = 300.0;
        double amplitudeK = 12.0;

        double noiseK = (random.NextDouble() * 3.0) - 1.5;

        double temp =
            avgTempK +
            amplitudeK * Math.Sin(2.0 * Math.PI * t / orbitalPeriodSec) +
            noiseK;

        return (float)temp;
    }
}
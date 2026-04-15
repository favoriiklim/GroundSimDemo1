namespace GroundSimDemo1;

class Program
{
    static void Main()
    {
        Simulator sim = new Simulator();
        GroundStation gcs = new GroundStation();
        uint idCounter = 1;
        
        Console.WriteLine("Cubesat Sim is starting");
        while (true)
        {
            TelemetryPacket newPacket = sim.GenerateNextPacket(idCounter);
            gcs.ProcessTelemetry(newPacket);
            idCounter++;
            Thread.Sleep(2000);
            
        }
    }
}
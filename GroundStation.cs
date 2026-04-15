namespace GroundSimDemo1;

public class GroundStation
{
    public void ProcessTelemetry(TelemetryPacket packet)
    {
        Console.WriteLine($"\n[PACKET #{packet.PacketId}] Recieved. Processing...");

        if (packet.BatteryVoltage < 6.5f)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[CRITICAL WARNING] Battery very low. current: {packet.BatteryVoltage:F2}V");
            Console.ResetColor();
            //==================uyduya gönderilecek kapatma emirleri buraya ===========================
        }
        else if (packet.BatteryVoltage < 7f)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[WARNING] Battery low. current: {packet.BatteryVoltage:F2}V");
            Console.ResetColor();
        }
        if(packet.SystemTemperature  >330f)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[CRITICAL WARNING] System temperature TOO HIGH. Temprature: {packet.SystemTemperature:F2}K");
            Console.ResetColor();
        }
        if (packet.SystemState == 1)
        {
            Console.WriteLine("INFO: SAFE MODE is active");
        }
        else
        {
            Console.WriteLine("INFO: SAFE MODE is inactive");
        }
    }
}
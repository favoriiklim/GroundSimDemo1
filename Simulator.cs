using System;

namespace GroundSimDemo1;

public class Simulator
{
    private Random random = new Random();
    private float currentBattery = 8.4f;

    public TelemetryPacket GenerateNextPacket(uint packetId)
    {
        currentBattery -= (float)(random.NextDouble() * 0.01);

        return new TelemetryPacket()
        {
            PacketId = packetId,
            TimeStamp = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            SystemState = currentBattery < 6.5f ? (byte)1 : (byte)2,
            BatteryVoltage = currentBattery,
            TotalCurrent = (float)(random.Next(100, 600)),
            SystemTemperature = (float)(285 + random.NextDouble() * 30.0),
            MagTorqueCurrentX = (float)random.Next(-200, 200)
        };
    }
}
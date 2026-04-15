using System.Runtime.InteropServices;

namespace GroundSimDemo1;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct TelemetryPacket
{
    //packets
    public uint PacketId; //sıra numarası
    public uint TimeStamp;
    public byte SystemState;
    
    //eps
    public float BatteryVoltage;
    public float TotalCurrent;
    
    //ADCS / Magnetorquer
    public float MagTorqueCurrentX; 
    public float MagTorqueCurrentY;
    public float MagTorqueCurrentZ;
    public float SystemTemperature; //kelvin
    
    //gyro
    public float GyroX;
    public float GyroY;
    public float GyroZ;
    
}
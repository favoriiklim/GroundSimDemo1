namespace GroundSimDemo1;

public class MagneTorque
{

    public int id { get; set; }
    private float heat{get;set;}//celcius
    private float current;
    private float resistance{get;set;}
    private float mass{get;set;}
    private float distance{get;set;}
    private float numberOfTurns{get;set;}
    private float coreArea{get;set;}
    private float permability{get;set;}
    private float maximumDipol{get;set;}

    public float Current
    {
        get{return current;}
        set
        {
            current = Math.Clamp(value, -5.0f, 5.0f);
        }
    }
}
namespace ConsoleApp3;

public class Temprature
{
    private double _celcius;
    private double _farenheit;

    public Temprature(double f)
    {
        Farenheit = f;

    }
    
    

    public double Farenheit
    {
        get
        {
            return _farenheit;
        }
        set
        {
            _farenheit = value;
            _celcius = FarenheitToCelcius(value);

        }
        
    }
    public static double FarenheitToCelcius( double f)
    {
        return ( f - 32  ) * 5/9;
    }
    
    
    public double Celcius =>_celcius;

}
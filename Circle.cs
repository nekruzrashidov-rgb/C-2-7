namespace Main;

public class Circle
{
    public double Radius { get; set; }
    public double Pi = 3.14;

    public Circle()
    {
        
    }
    public Circle(double radius)
    {
        Radius = radius;      
    }
    public double GetArea()
    {
        return Pi * (Radius * Radius);
    }
    public double GetDiameter()
    {
        return 2 * Radius;
    }
    public double GetCircumference()
    {
        return 2 * Pi * Radius;
    }
}

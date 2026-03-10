namespace InheritanceShapes;

public class AreaCalculate : Rectangle
{
    protected double area;

    public void CalculateArea()
    {
        area = width * length;
    }

    public double GetArea()
    {
        return area;
    }

}

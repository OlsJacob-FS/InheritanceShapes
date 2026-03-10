namespace InheritanceShapes;

public class VolumeCalculator : AreaCalculate
{
    protected double volume;
    protected double height;

    public void SetVolume(double volume)
    {
        this.volume = volume;
    }

    public double GetVolume()
    {
        return volume;
    }
    public void SetHeight(double height)
    {
        this.height = height;
    }

    public double GetHeight()
    {
        return height;
    }

    public void CalculateVolume()
    {
        volume = area * height;
    }

    public double GetCalculatedVolume()
    {
        return volume;
    }

}

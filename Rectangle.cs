// Task 1

public class Rectangle
{
    public double Length { get; set; }
    public double Breadth { get; set; }

    public double GetArea() => Length * Breadth;

    public string ShowDetails() => $"Length: {Length}, Breadth: {Breadth}";

    public double GetPerimeter() => 2 * (Length + Breadth);
}

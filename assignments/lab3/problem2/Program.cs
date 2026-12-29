using System.Globalization;

namespace Problem2;

/// <summary>
/// Represents an error caused by creating a shape with invalid dimensions.
/// </summary>
public class InvalidShapeException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidShapeException"/> class.
    /// </summary>
    /// <param name="message">The reason the shape data is invalid.</param>
    public InvalidShapeException(string message) : base(message)
    {
    }
}

/// <summary>
/// Base type for all 2D shapes.
/// </summary>
public abstract class Shape
{
    /// <summary>
    /// Computes the area of the shape.
    /// </summary>
    /// <returns>The area of the shape.</returns>
    public abstract double Area();

    /// <summary>
    /// Computes the perimeter of the shape.
    /// </summary>
    /// <returns>The perimeter of the shape.</returns>
    public abstract double Perimeter();

    /// <summary>
    /// Describes the shape using its type name and computed metrics.
    /// </summary>
    /// <returns>A formatted description of the shape.</returns>
    public virtual string Describe()
    {
        return $"{GetType().Name}: Area={Area():F2}, Perimeter={Perimeter():F2}";
    }
}

/// <summary>
/// Defines a contract for scaling a shape.
/// </summary>
public interface IScalable
{
    /// <summary>
    /// Scales the shape dimensions by the specified factor.
    /// </summary>
    /// <param name="factor">The scaling factor.</param>
    void Scale(double factor);
}

/// <summary>
/// Represents a circle with a radius.
/// </summary>
public class Circle : Shape, IScalable
{
    private double radius;

    /// <summary>
    /// Initializes a new instance of the <see cref="Circle"/> class.
    /// </summary>
    /// <param name="radius">The circle radius.</param>
    /// <exception cref="InvalidShapeException">Thrown when the radius is not greater than zero.</exception>
    public Circle(double radius)
    {
        if (radius <= 0)
        {
            throw new InvalidShapeException("Circle radius must be greater than zero.");
        }

        this.radius = radius;
    }

    /// <summary>
    /// Gets or sets the circle radius.
    /// </summary>
    public double Radius
    {
        get => radius;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException("Circle radius must be greater than zero.");
            }

            radius = value;
        }
    }

    /// <inheritdoc/>
    public override double Area() => Math.PI * Radius * Radius;

    /// <inheritdoc/>
    public override double Perimeter() => 2 * Math.PI * Radius;

    /// <inheritdoc/>
    public override string Describe()
    {
        return $"Circle\n| r={Radius:F2}\n| Area: {Area():F2} | Perimeter: {Perimeter():F2}";
    }

    /// <inheritdoc/>
    public void Scale(double factor)
    {
        Radius *= factor;
    }
}

/// <summary>
/// Represents a rectangle with width and height dimensions.
/// </summary>
public class Rectangle : Shape, IScalable
{
    private double width;
    private double height;

    /// <summary>
    /// Initializes a new instance of the <see cref="Rectangle"/> class.
    /// </summary>
    /// <param name="width">The rectangle width.</param>
    /// <param name="height">The rectangle height.</param>
    /// <exception cref="InvalidShapeException">Thrown when either dimension is not greater than zero.</exception>
    public Rectangle(double width, double height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new InvalidShapeException("Rectangle dimensions must be greater than zero.");
        }

        this.width = width;
        this.height = height;
    }

    /// <summary>
    /// Gets or sets the rectangle width.
    /// </summary>
    public double Width
    {
        get => width;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException("Rectangle width must be greater than zero.");
            }

            width = value;
        }
    }

    /// <summary>
    /// Gets or sets the rectangle height.
    /// </summary>
    public double Height
    {
        get => height;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException("Rectangle height must be greater than zero.");
            }

            height = value;
        }
    }

    /// <inheritdoc/>
    public override double Area() => Width * Height;

    /// <inheritdoc/>
    public override double Perimeter() => 2 * (Width + Height);

    /// <inheritdoc/>
    public override string Describe()
    {
        return $"Rectangle | {Width:F2}x{Height:F2}| Area: {Area():F2} | Perimeter: {Perimeter():F2}";
    }

    /// <inheritdoc/>
    public void Scale(double factor)
    {
        Width *= factor;
        Height *= factor;
    }
}

/// <summary>
/// Represents a triangle with three sides.
/// </summary>
public class Triangle : Shape, IScalable
{
    private double sideA;
    private double sideB;
    private double sideC;

    /// <summary>
    /// Initializes a new instance of the <see cref="Triangle"/> class.
    /// </summary>
    /// <param name="sideA">The first side length.</param>
    /// <param name="sideB">The second side length.</param>
    /// <param name="sideC">The third side length.</param>
    /// <exception cref="InvalidShapeException">Thrown when any side is not greater than zero.</exception>
    public Triangle(double sideA, double sideB, double sideC)
    {
        if (sideA <= 0 || sideB <= 0 || sideC <= 0)
        {
            throw new InvalidShapeException("Triangle sides must be greater than zero.");
        }

        this.sideA = sideA;
        this.sideB = sideB;
        this.sideC = sideC;
    }

    /// <summary>
    /// Gets or sets the first side length.
    /// </summary>
    public double SideA
    {
        get => sideA;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException("Triangle side A must be greater than zero.");
            }

            sideA = value;
        }
    }

    /// <summary>
    /// Gets or sets the second side length.
    /// </summary>
    public double SideB
    {
        get => sideB;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException("Triangle side B must be greater than zero.");
            }

            sideB = value;
        }
    }

    /// <summary>
    /// Gets or sets the third side length.
    /// </summary>
    public double SideC
    {
        get => sideC;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException("Triangle side C must be greater than zero.");
            }

            sideC = value;
        }
    }

    /// <inheritdoc/>
    public override double Area()
    {
        double s = (SideA + SideB + SideC) / 2.0;
        return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
    }

    /// <inheritdoc/>
    public override double Perimeter() => SideA + SideB + SideC;

    /// <inheritdoc/>
    public override string Describe()
    {
        return $"Triangle | a={SideA:F2} b={SideB:F2} c={SideC:F2} | Area: {Area():F2} | Perimeter: {Perimeter():F2}";
    }

    /// <inheritdoc/>
    public void Scale(double factor)
    {
        SideA *= factor;
        SideB *= factor;
        SideC *= factor;
    }
}

/// <summary>
/// Runs the shape polymorphism demonstration.
/// </summary>
public class Program
{
    /// <summary>
    /// Starts the demonstration of the shape hierarchy.
    /// </summary>
    public static void Main()
    {
        var shapes = new List<Shape>
        {
            new Circle(5.0),
            new Rectangle(4.0, 6.0),
            new Triangle(3.0, 4.0, 5.0)
        };

        Console.WriteLine("=== Shape Report ===");

        foreach (Shape shape in shapes)
        {
            Console.WriteLine(shape.Describe());
        }

        Console.WriteLine("--- Scaling all shapes by 2.00 ---");

        foreach (Shape shape in shapes)
        {
            if (shape is IScalable scalable)
            {
                scalable.Scale(2.0);
            }

            Console.WriteLine(shape.Describe());
        }
    }
}

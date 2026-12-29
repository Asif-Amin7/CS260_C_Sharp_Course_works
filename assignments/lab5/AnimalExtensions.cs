public static class AnimalExtensions
{
    public static string ToDisplayString(this Animal a)
    {
        return a.Name + " (" + a.GetType().Name + ", " + a.Age + " years)";
    }
}

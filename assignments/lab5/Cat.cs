public sealed class Cat : Animal
{
    public Cat(string name, int age) : base(name, age)
    {
    }

    public override string Speak()
    {
        return "Meow";
    }
}

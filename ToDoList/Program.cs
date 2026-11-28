// Section 4, Lesson 128 - JSON

Person person = new Programmer();
Console.WriteLine(person.Greet());

Console.ReadKey();

public class Person
{
    public virtual string Greet() => "Hello";
}

public class Programmer : Person
{
    public override string Greet() => "Hello! What is your favourite language?";
}
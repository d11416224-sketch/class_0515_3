using System;

public interface IName
{
    public string GetName();
}

public class Person : IName
{
    public string GetName()
    {
        return "Person";
    }
}
public class Student : Person, IName
{
    public string GetName()
    {
        return "Student";
    }
}
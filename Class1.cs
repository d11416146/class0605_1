using System;//實作介面

public class Person
{
	public virtual string GetName()
	{
        return "Person";
	}
}

public class Student:Person
{
    public override string GetName()
    {
        return "Student";
    }
}

public class people
{
    public  string GetName()
    {
        return "People";
    }
}

public class Teacher:people
{
    public new string GetName()
    {
        return "Teacher";
    }
}


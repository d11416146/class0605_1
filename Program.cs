namespace class0605_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();
            Console.WriteLine(s.GetName());
            Person s2 = new Student();
            Console.WriteLine(s2.GetName());
            Console.WriteLine(((Person)s2).GetName());
            Console.WriteLine("*********");

            Teacher t = new Teacher();
            Console.WriteLine(t.GetName());

            people t2 = new Teacher();
            Console.WriteLine(t2.GetName());
            Console.WriteLine(((Teacher)t2).GetName());
            //建立物件
        }
    }
}

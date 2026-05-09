using System;
using System.Reflection;
using System.Text;

abstract class Figure
{
    protected double x;
    protected double y;
    public void SetDimension(double i, double j)
    {
        x = i;
        y = j;
    }
    public abstract void ShowSquare();
}

class Triangle : Figure
{
    public override void ShowSquare()
    {
        Console.WriteLine("\nПлоща трикутника: {0}", x * 0.5 * y);
    }
}

class Rectangle : Figure
{
    public override void ShowSquare()
    {
        Console.WriteLine("\nПлоща прямокутника: {0}", x * y);
    }
}

class Circle : Figure
{
    public override void ShowSquare()
    {
        Console.WriteLine("\nПлоща кола: {0}", 3.14 * x * x);
    }
}

class Student : IComparable
{
    int age;
    string name;
    string surname;
    double avg;

    static int counter = 0;
    public Student()
    {
        this.Code = ++counter;
    }

    public int CompareTo(object obj)
    {
        Student r = (Student)obj;
        return name.CompareTo(r.name);
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value > 0)
                age = value;
        }
    }

    public int Code { get; }

    public string Name
    {
        get { return name; }
        set
        {
            if (value != "")
                name = value;
        }
    }

    public string Surname
    {
        get { return surname; }
        set
        {
            if (value != "")
                surname = value;
        }
    }

    public double Average
    {
        get { return avg; }
        set
        {
            if (value >= 0 && value <= 12)
                avg = value;
        }
    }

    public string Phone { get; set; }
}

public record Team(string Name, string City);
public record struct Person(string Name);

class EntryPoint
{
    enum Day_Of_Week { Sunday, Monday, Thuesday, Wednesday, Thursday, Friday, Saturday };

    static void Info(Type t)
    {
        Console.WriteLine("\n----------Тип " + t.FullName);

        if (t.IsAbstract)
            Console.WriteLine("Абстрактний клас");
        else if (t.IsClass)
            Console.WriteLine("Звичайний клас");
        else if (t.IsEnum)
            Console.WriteLine("Перелічення");
        else if (t.IsValueType)
            Console.WriteLine("Структура");

        Console.WriteLine("Базовий клас " + t.BaseType);

        Console.WriteLine("\nЧлени класу:\n ");
        foreach (MemberInfo mi in t.GetMembers())
        {
            Console.WriteLine(mi.DeclaringType + " " + mi.MemberType + " " + mi.Name);
        }

        MethodInfo[] met = t.GetMethods();
        foreach (MethodInfo m in met)
        {
            Console.WriteLine("\nМетод: " + m);
            ParameterInfo[] pi = m.GetParameters();
            if (pi.Length > 0)
                Console.WriteLine("Параметри: ");
            foreach (ParameterInfo p in pi)
                Console.WriteLine(p);
        }

        FieldInfo[] fi = t.GetFields();
        if (fi.Length > 0)
            Console.WriteLine("\nПоля: ");
        foreach (FieldInfo f in fi)
            Console.WriteLine(f);

        PropertyInfo[] pr = t.GetProperties();
        if (pr.Length > 0)
            Console.WriteLine("\nВластивості:");
        foreach (PropertyInfo prop in pr)
        {
            Console.WriteLine("{0} {1}", prop.PropertyType, prop.Name);
        }

        Type[] ii = t.GetInterfaces();
        if (ii.Length > 0)
            Console.WriteLine("\nРеалізовані інтерфейси:");
        foreach (Type i in ii)
        {
            Console.WriteLine(i.Name);
        }

        Console.ReadLine();
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Type t = typeof(Team);
        Info(t);

        t = typeof(Person);
        Info(t);

        var student = (Name: "Іван", Surname: "Іванов", Age: 25, Rating: 11.5);
        t = student.GetType();
        Info(t);

        // Рефлексія — це процес виявлення типів під час виконання програми (Run-Time).
        // Клас System.Type представляє досліджуваний тип, інкапсулюючи всю інформацію про нього.
        t = typeof(Figure);
        Info(t);

        Figure f = new Triangle();
        t = f.GetType();
        Info(t);

        f = new Circle();
        t = f.GetType();
        Info(t);

        Type myType = Type.GetType("rectangle",
            false /* виняток не буде згенеровано, якщо клас не вдасться знайти */,
            true /* регістр не враховується у першому параметрі */);

        Info(myType);

        Student st = new Student();
        t = st.GetType();
        Info(t);

        t = typeof(Day_Of_Week);
        Info(t);

        t = typeof(int);
        Info(t);

        t = Type.GetType("System.Collections.Generic.List`1");
        Info(t);
    }
}
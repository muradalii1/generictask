public class Teacher : Person
{
    public double Salary { get; }

    public Teacher(string name, string surname, int age, double salary)
        : base(name, surname, age)
    {
        Salary = salary;
    }

    public override string ShowInfo()
    {
        return base.ShowInfo() + $", Salary: {Salary}";
    }

    public static bool operator >(Teacher t1, Teacher t2)
        => t1.Salary > t2.Salary;

    public static bool operator <(Teacher t1, Teacher t2)
        => t1.Salary < t2.Salary;
}

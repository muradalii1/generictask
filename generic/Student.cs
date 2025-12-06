public class Student : Person
{
    public int Point { get; }

    public Student(string name, string surname, int age, int point)
        : base(name, surname, age)
    {
        Point = point;
    }

    public override string ShowInfo()
    {
        return base.ShowInfo() + $", Point: {Point}";
    }

    public static bool operator >(Student s1, Student s2)
        => s1.Point > s2.Point;

    public static bool operator <(Student s1, Student s2)
        => s1.Point < s2.Point;
}

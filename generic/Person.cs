public abstract class Person
{
    private static int _counter = 0;

    public int Id { get; }
    public string Name { get; }
    public string Surname { get; }
    public int Age { get; }

    protected Person(string name, string surname, int age)
    {
        Id = ++_counter; 
        Name = name;
        Surname = surname;
        Age = age;
    }

    public virtual string ShowInfo()
    {
        return $"ID: {Id}, Name: {Name}, Surname: {Surname}, Age: {Age}";
    }
}

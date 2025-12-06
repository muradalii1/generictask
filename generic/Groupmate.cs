public class GroupMate
{
    private Student[] _students = new Student[0];

    public Student this[int index]
    {
        get => _students[index];
        set => _students[index] = value;
    }

    public void Add(Student student)
    {
        Array.Resize(ref _students, _students.Length + 1);
        _students[^1] = student; 
    }

    public void Sort()
    {
        
        Array.Sort(_students, (a, b) => b > a ? 1 : -1);
    }

    public void Print()
    {
        foreach (var s in _students)
            Console.WriteLine(s.ShowInfo());
    }
}

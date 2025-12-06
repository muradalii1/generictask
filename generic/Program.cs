namespace generic
{
    using System;
    public class Program
    {
        public static void Main(string[] args)
        {
            //Mylist<int> list = new Mylist<int>();
            //list.Add(1);
            //list.Add(2);
            //list.Add(3);
            //list.Add(4);
            //list.Add(5);
            //list.Clear();
            Person[] people =
{
    new Student("Ali", "Karimov", 20, 90),
    new Teacher("Ramin", "Hüseynov", 45, 1500),
    new Student("Veli", "Məmmədov", 19, 75),
    new Teacher("Leyla", "Əliyeva", 39, 1800),
    new Student("Aysu", "Quliyeva", 21, 95)
};

            GroupMate group = new GroupMate();

            foreach (var person in people)
            {
                if (person is Student s)
                    group.Add(s); 
            }
            group.Sort();
            group.Print();


        }
    }
}

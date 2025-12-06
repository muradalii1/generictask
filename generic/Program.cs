namespace generic
{
    using System;
    public class Program
    {
        public static void Main(string[] args)
        {
            Mylist<int> list = new Mylist<int>();
            list.Add(1);
            list.Add(2);
            list.Add(3);
            list.Add(4);
            list.Add(5);
            list.Clear();
            
        }
    }
}

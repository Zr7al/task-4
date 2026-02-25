namespace RuntimeApp
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Student()
        {
            Name = "Unknown";
            Age = 0;
        }
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public void SayHello()
        {
            Console.WriteLine("Hello my name is " + Name);
        }
        public void AddYears(int years)
        {
            Age += years;
            Console.WriteLine("Age updated to " + Age);
        }
    }
}
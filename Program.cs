namespace Assignment10._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] inputOne = { 2, -1, 3, -3, 10, -200 };
            var resultOne = from number in inputOne
                            where number > 0
                            select number;
            Console.WriteLine("These are all the positive numbers: ");
            foreach (var item in resultOne)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();

            List<Employee> employees = new List<Employee>()
            {
                new Employee(){ Name = "John", Age = 25, salary = 50000 },
                new Employee(){ Name = "Jane", Age = 31, salary = 60000 },
                new Employee(){ Name = "Bob", Age = 35, salary = 55000 },
                new Employee(){ Name = "Alice", Age = 28, salary = 70000 },
                new Employee(){ Name = "Tom", Age = 40, salary = 45000 }
            };
            //var resultTwo = employees.Where(x => x.Age > 30 && x.salary > 50000);
            var resultTwo =from employee in employees
                            where employee.Age > 30 && employee.salary > 50000
                            select employee;
            Console.WriteLine("These are the employees who are older than 30 and have a salary greater than 50000");
            foreach (var item in resultTwo)
            {
                Console.WriteLine($"Name: {item.Name}, Age: {item.Age}, Salary: {item.salary}");
            }
            Console.WriteLine();


            //3. Write a LINQ query to find all the cities that start with the letter 'A' and end with the letter 'M' from the given array.
            string[] cities = { "ROME", "LONDON", "NAIROBI", "CALIFORNIA", "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };
            var resultThree = cities.Where(x=> x.StartsWith("A") && x.EndsWith("M"));
            Console.WriteLine("The cities that start with 'A' and 'M' are: ");
            foreach (var item in resultThree)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();

            Console.WriteLine("All the positive numbers above 80 are: ");
            //4. Write a LINQ query to find all the numbers greater than 80 from the given array.
            int[] inputFour = { 55, 200, 740, 76, 230, 482, 95 };
            var resultFour = inputFour.Where(x => x > 80);
            foreach (var item in resultFour)
            {
                Console.WriteLine(item);
            }


        }

    }
}

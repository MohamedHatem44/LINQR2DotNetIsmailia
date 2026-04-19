using LINQDemo.BeforeLINQ;

namespace LINQDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*------------------------------------------------------------------*/
            #region Named Object
            //Student student = new Student
            //{
            //    Id = 1,
            //    Name = "John Doe",
            //    Age = 20
            //};
            //// Named Object => Object with a name (student)
            //student.Name = "Updated";
            //Console.WriteLine(student);
            //// Output: LINQDemo.Student
            //// override ToString()
            #endregion
            /*------------------------------------------------------------------*/
            #region Anonymous Object
            //// Anonymous Object => Object without a name
            //List<Student> students = new List<Student>
            //{
            //    new Student { Id = 1, Name = "John Doe", Age = 20 },
            //    new Student { Id = 2, Name = "Jane Doe", Age = 22 },
            //    new Student { Id = 3, Name = "Jim Doe", Age = 21 }
            //};

            //// Object on the fly
            //new Student();
            #endregion
            /*------------------------------------------------------------------*/
            #region Anonymous Function
            //// (int x, int y) => { return x + y; }
            //Func<int, int, double> add = (x, y) => x + y;

            //// Delegates
            //// 1- Predicate
            //// Return type bool and 1 input params
            //Predicate<Student> predicate = s => s.Age > 20;

            //// 2- Action
            //// Return type void and from 0 to 16 input params
            //Action action1 = () => Console.WriteLine("Hello World");
            //Action<string> action2 = message => Console.WriteLine(message);

            //// 3- Func
            //// Return Type Generic and take from 0 to 16 input params
            //Func<int, int, int> func1 = (x, y) => x + y;
            //Func<int> func2 = () => 1;
            #endregion
            /*------------------------------------------------------------------*/
            #region Anonymous Type
            //Student student1 = new Student
            //{
            //    Id = 1,
            //    Name = "John Doe",
            //    Age = 20
            //};

            //var student2 = new Student
            //{
            //    Id = 1,
            //    Name = "John Doe",
            //    Age = 20
            //};

            //var student3 = new
            //{
            //    SSN = 1,
            //    Name = "John Doe",
            //    Age = 20
            //};

            //Console.WriteLine(student3);

            //// XXX => Anonymous Type is ReadOnly
            ////student3.Name = "Updated";

            //// var 
            //// LINQ
            ////var x = 10;
            ////x = "";
            ////var z; XXXXX
            #endregion
            /*------------------------------------------------------------------*/
            #region Collections
            //// Base for All Collections in C#
            //// 1- IEnumerable
            //// 2- ICollection

            //List<int> ints1 = new List<int> { 1, 2, 3, 4, 5 };
            //IEnumerable<int> ints2 = new List<int> { 1, 2, 3, 4, 5 };
            ////IEnumerable<int> ints3 = new IEnumerable<int> { 1, 2, 3, 4, 5 };

            //// LINQ => Return IEnumerable
            #endregion
            /*------------------------------------------------------------------*/
            #region Before LINQ
            //// item / 2
            //List<int> ints = new List<int> { 1, 2, 3, 4, 5 };
            //List<int> result = new List<int>();
            //foreach (var item in ints)
            //{
            //    if (item % 2 == 0)
            //    {
            //        result.Add(item);
            //    }
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Extension Methods
            //string str = "Hello World From ITI";
            //int count1 = Helper.GetWordsCount(str);
            //Console.WriteLine(count1);

            //int count2 = str.GetWordsCount();
            //Console.WriteLine(count2);

            //int count3 = ExtensionMethod.GetWordsCount(str);
            //Console.WriteLine(count3);
            #endregion
            /*------------------------------------------------------------------*/
            #region Before LINQ
            //// V01
            //var q1 = HelperV01.GetEmployeesWithNameStartWith("J");
            //var q2 = HelperV01.GetEmployeesWithNameEndWith("J");
            //var q3 = HelperV01.GetEmployeesWithNameContains("J");

            //// V02
            //var q4 = HelperV02.FilterEmployees(Repository.GetEmployees(), emp => emp.Name.ToLower().StartsWith("J"));

            //// V03
            //var employees = Repository.GetEmployees();
            //var q5 = employees.FilterEmployees(emp => emp.Name.ToLower().StartsWith("J"));
            //var q6 = HelperV03.FilterEmployees(employees, emp => emp.Name.ToLower().StartsWith("J"));
            #endregion
            /*------------------------------------------------------------------*/
            #region LINQ Definition
            // Features Added on Collections
            // 40 Additional Methods (Extention Methods) System.linq
            // "LINQ stands for Language Integrated Query, a Microsoft .NET Framework
            // that provides a standardized way to query data from various data sources using
            // a common syntax within programming languages like C#"
            #endregion
            /*------------------------------------------------------------------*/
            #region LINQ
            // 1- Query Syntax => Like SQL Syntax [Limited 12/40 Method]
            // 2- Method Syntax [Fluent API] => Lambda Expression [All 40 Method]
            #endregion
            /*------------------------------------------------------------------*/
            #region Respository
            var employees = Repository.GetEmployees();
            var departments = Repository.GetDepartments();

            //Console.WriteLine("---------------------------------------------------");
            //foreach (var item in employees)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("---------------------------------------------------");
            //foreach (var item in departments)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("---------------------------------------------------");
            #endregion
            /*------------------------------------------------------------------*/
            #region Method Syntax [Fluent API] Function Chanining
            //// select * from employees
            //// select * from employees where Age > 25
            //// select * from employees where DeptId == 1

            //// namespace System.Linq
            //// Enumerable => Class contains all LINQ Methods
            //var q7 = employees.Where(e => e.Age > 30);
            //var q8 = Enumerable.Where(employees, e => e.Age > 30);

            //var q9 = employees.Where(e => e.DeptId == 1);

            //var q10 = employees // 10
            //    .Where(e => e.DeptId == 1) // 3
            //    .Where(e => e.Age > 25); // 2

            //var q11 = employees.Where(e => e.Age > 25 && e.DeptId == 1);

            //List<Employee> q12 = employees.Where(e => e.Age > 25 && e.DeptId == 1).ToList();

            //IEnumerable<Employee> q13 = employees.Where(e => e.Age > 25 && e.DeptId == 1);

            //var q14 = employees
            //    .Where(e => e.Age > 25)
            //    .OrderBy(e => e.DeptId);

            //var q15 = employees
            //    .Where(e => e.Age > 25)
            //    .OrderBy(e => e.DeptId)
            //    .OrderBy(e => e.Name); // XXXX

            //var q16 = employees
            //    .Where(e => e.Age > 25)
            //    .OrderBy(e => e.DeptId)
            //    .ThenBy(e => e.Name);

            //foreach (var item in q11)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Query Syntax
            //// select * from employees
            //// select * from employees where Age > 25
            //// select * from employees where DeptId == 1

            //// from - where - select
            //var q17 = from e in employees
            //          select e;

            //var q18 = from e in employees
            //          where e.Age > 25
            //          select e;

            //var q19 = from e in employees
            //          where e.Age > 25 && e.DeptId == 1
            //          select e;

            //var q20 = from e in employees
            //          where e.Age > 25 && e.DeptId == 1
            //          orderby e.Name
            //          select e;

            //Console.WriteLine(q20);
            //// System.Linq.Enumerable+OrderedIterator`2[LINQDemo.Employee,System.String]
            //foreach (var item in q20)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Single Element => Return one Element Only
            // Fluent API
            // First
            // FirstOrDefault
            // Last
            // LastOrDefault
            // Single
            // SingleOrDefault
            // ElementAt
            // ElementAtOrDefault
            // Find => EF

            #region First and FirstOrDefault
            // Top 1
            //Employee q21_1 = employees.First();
            //var q21 = employees.First();
            //var q22 = employees.First(e => e.DeptId == 2);
            //var q23 = employees.First(e => e.Id == 200000);
            ////Console.WriteLine(q23);

            //// First
            //// 1- Return the first element in the sequence
            //// 2- If No Element Found => Throw Exception => Sequence contains no matching element
            //// 3- If Found => Return the Element
            //// 4- If More than One Element Found => Return the First Element

            //var q24 = employees.FirstOrDefault();
            //var q25 = employees.FirstOrDefault(e => e.DeptId == 2);
            //var q26 = employees.FirstOrDefault(e => e.Id == 200000);

            //if (q26 == null)
            //{
            //    Console.WriteLine("No Element Found");
            //}
            //else
            //{
            //    Console.WriteLine(q26);
            //}

            //// FirstOrDefault
            //// 1- Return the first element in the sequence
            //// 2- If No Element Found => Return Null (Default)
            //// 3- If Found => Return the Element
            //// 4- If More than One Element Found => Return the First Element
            #endregion

            #region Last and LastOrDefault
            //var q27 = employees.Last();
            //var q28 = employees.Last(e => e.DeptId == 2);
            //var q29 = employees.Last(e => e.Id == 200000);
            //Console.WriteLine(q29);

            //// Last
            //// 1- Return the Last element in the sequence
            //// 2- If No Element Found => Throw Exception => Sequence contains no matching element
            //// 3- If Found => Return the Element
            //// 4- If More than One Element Found => Return the Last Element

            //var q30 = employees.LastOrDefault();
            //var q31 = employees.LastOrDefault(e => e.DeptId == 2);
            //var q32 = employees.LastOrDefault(e => e.Id == 200000);
            //Console.WriteLine(q32);

            //// LastOrDefault
            //// 1- Return the Last element in the sequence
            //// 2- If No Element Found => Return Null (Default)
            //// 3- If Found => Return the Element
            //// 4- If More than One Element Found => Return the Last Element
            #endregion

            #region Single and SingleOrDefault
            //// Single => Return Single element only
            //var q33 = employees.Single(e => e.Id == 1);
            //var q34 = employees.Single(e => e.Id == 1111111);
            //var q35 = employees.Single(e => e.DeptId == 1);
            //Console.WriteLine(q35);

            //// Single
            //// 1- Return Single Element Only
            //// 2- If No Element Found => Throw Exception => Sequence contains no matching element
            //// 3- If Found one => Return the Element
            //// 4- If More than One Element Found => Throw Exception => Sequence contains more than one matching element

            //var q36 = employees.SingleOrDefault(e => e.Id == 1);
            //var q37 = employees.SingleOrDefault(e => e.Id == 1111111);
            //var q38 = employees.SingleOrDefault(e => e.DeptId == 1);
            //Console.WriteLine(q38);

            //// SingleOrDefault
            //// 1- Return Single Element Only
            //// 2- If No Element Found => Return Null (Default)
            //// 3- If Found one => Return the Element
            //// 4- If More than One Element Found => Throw Exception => Sequence contains more than one matching element
            #endregion

            #region ElementAt and ElementAtOrDefault
            //// ElementAt => Return the element at the specified index in the sequence
            //var q39 = employees.ElementAt(1);
            //var q40 = employees.ElementAt(1000);
            //Console.WriteLine(q39);

            // ElementAt
            // 1- Return the element at the specified index in the sequence
            // 2- If Index out of range => Throw Exception => Index was out of range. Must be non-negative and less than the size of the collection.
            // 3- If Index in range => Return the Element

            //var q41 = employees.ElementAtOrDefault(1);
            //var q42 = employees.ElementAtOrDefault(1000);
            //Console.WriteLine(q42);

            // ElementAtOrDefault
            // 1- Return the element at the specified index in the sequence
            // 2- If Index out of range => Return Null (Default)
            // 3- If Index in range => Return the Element
            #endregion

            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}

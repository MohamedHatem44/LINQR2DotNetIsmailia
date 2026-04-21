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
            #region Deferred Execution vs Immediate Execution
            // All LINQ Methods => Deferred Execution => Not Executed until we iterate over the result or Casting
            // Expect Single Object

            //var q43 = employees.Where(e => e.DeptId == 1);

            //var emp1 = new Employee
            //{
            //    Id = 11,
            //    Name = "A",
            //    Salary = 5000,
            //    Age = 1,
            //    DeptId = 1,
            //};
            //employees.Add(emp1);

            //foreach (var item in q43) // Execute Here
            //{
            //    Console.WriteLine(item);
            //}

            //var q44 = employees.Where(e => e.DeptId == 1).ToList(); // Immediate Execution => Execute Here

            //var emp2 = new Employee
            //{
            //    Id = 11,
            //    Name = "A",
            //    Salary = 5000,
            //    Age = 1,
            //    DeptId = 1,
            //};
            //employees.Add(emp2);

            //foreach (var item in q44)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Select Top and Paging
            //// Take
            //// TakeLast
            //// TakeWhile
            //// Skip
            //// SkipLast
            //// SkipWhile

            //var q45 = employees.Take(3);
            //var q46 = employees.Take(300);

            //var q47 = employees.TakeLast(3);
            //var q48 = employees.TakeLast(300);

            //var q49 = employees.Skip(2);
            //var q50 = employees.Skip(2).Skip(2);

            //var q51 = employees.Skip(2).Take(2);
            //var q52 = employees.SkipLast(3);

            //var q53 = employees.TakeWhile(e => e.DeptId == 1);
            //var q54 = employees.TakeWhile(e => e.DeptId == 2);

            //var q55 = employees.SkipWhile(e => e.DeptId == 1);
            //var q56 = employees.SkipWhile(e => e.DeptId == 2);

            //// Take with Range
            //Range range = new Range(2, 6);
            //var q57 = employees.Take(range);

            //var q58 = employees.Take(2..6);

            //foreach (var item in q58)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region All and Any
            //List<int> ints2 = new List<int> { 1, 2, 3, 4, 5 };
            //var q59 = ints2.All(i => i % 2 == 0);
            //var q60 = ints2.Any(i => i % 2 == 0);
            //Console.WriteLine(q59);
            //Console.WriteLine(q60);
            #endregion
            /*------------------------------------------------------------------*/
            #region Distinct
            //List<int> ints3 = new List<int> { 1, 1, 2, 2, 2, 3, 4, 5 };
            //var q61 = ints3.Distinct();

            //foreach (var item in q61)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Distinct and DistinctBy Employee
            //var emps = new List<Employee>()
            //{
            //    new Employee { Id = 1, Name = "Ahmed", Age = 26 , Salary = 1234, DeptId = 1 },
            //    new Employee { Id = 2, Name = "Mohamed", Age = 36 , Salary = 2234, DeptId = 2 },
            //    new Employee { Id = 3, Name = "Sara", Age = 46 , Salary = 4234, DeptId = 3 },
            //    new Employee { Id = 4, Name = "Omar", Age = 25 , Salary = 5234, DeptId = 4 },
            //    new Employee { Id = 5, Name = "Ali", Age = 23 , Salary = 6234, DeptId = 1 },
            //    new Employee { Id = 6, Name = "Mai", Age = 36 , Salary = 7234, DeptId = 2 },
            //    new Employee { Id = 7, Name = "Ramy", Age = 49 , Salary = 8234, DeptId = 3 },
            //    new Employee { Id = 8, Name = "Hamada", Age = 18 , Salary = 9234, DeptId = 4 },
            //    new Employee { Id = 9, Name = "Hatem", Age = 26 , Salary = 10234, DeptId = 1 },
            //    new Employee { Id = 10, Name = "Osama", Age = 25 , Salary = 17234, DeptId = 2 },
            //    new Employee { Id = 10, Name = "Osama", Age = 25 , Salary = 17234, DeptId = 2 },
            //    new Employee { Id = 10, Name = "Osama", Age = 25 , Salary = 17234, DeptId = 2 },
            //    new Employee { Id = 10, Name = "Osama", Age = 25 , Salary = 17234, DeptId = 2 },
            //};

            //var q62 = emps.Distinct(); // XXXX

            //var q63 = emps.Distinct(new EmpComp());

            //var q64 = emps.DistinctBy(e => e.Id);

            //foreach (var item in q64)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Projection => Select Columns
            //var q65 = employees
            //    .Where(e => e.DeptId == 1)
            //    .Select(e => e.Name);

            //var q66 = from e in employees
            //          where e.DeptId == 1
            //          select e.Name;

            ////var q67_1 = from e in employees
            ////          where e.DeptId == 1
            ////          select e.Name && e.Age; // XXXX

            //var q67 = from e in employees
            //          where e.DeptId == 1
            //          select new Employee
            //          {
            //              Id = e.Id,
            //              Name = e.Name,
            //          };

            //var q68 = employees
            // .Where(e => e.DeptId == 1)
            // .Select(e => new Employee { Id = e.Id, Name = e.Name, Salary = e.Salary });

            //var q69 = employees
            // .Where(e => e.DeptId == 1)
            // .Select(e => new { SSN = e.Id, Name = e.Name });

            //var q70 = employees
            //.Where(e => e.DeptId == 1)
            //.Select(e => new { SSN = e.Id, FullName = e.Name });

            //var q71 = employees
            //.Where(e => e.DeptId == 1)
            //.Select(e => new { SSN = e.Id, FullName = e.Name })
            //.OrderBy(e=>e.SSN);

            //foreach (var item in q70)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Join [Query Syntax]
            //// Select All Employees With Department Name
            //var q72 = from e in employees
            //          join d in departments
            //          on e.DeptId equals d.DeptId
            //          select new
            //          {
            //              EmployeeId = e.Id,
            //              EmployeeName = e.Name,
            //              EmployeeAge = e.Age,
            //              Department = d.DeptName
            //          };

            //var q73 = from e in employees
            //          join d in departments
            //          on e.DeptId equals d.DeptId
            //          select new
            //          {
            //              Employee = e,
            //              Department = d.DeptName
            //          };

            //foreach (var item in q73)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Join [Method Syntax]
            ////public static IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>
            ////(this IEnumerable<TOuter> outer,
            ////(this IEnumerable<Employee> outer,

            ////IEnumerable<TInner> inner,
            ////IEnumerable<Department> inner,

            ////Func<TOuter, TKey> outerKeySelector,
            ////Func<Employee, DeptId> outerKeySelector,

            ////Func<Department, DeptId> innerKeySelector,
            ////Func<TOuter, TInner, TResult> resultSelector) =>

            ////Func<Employee, Department, TResult> resultSelector) =>
            ////Join(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer: null);
            //var q74 = employees.Join(
            //    departments,
            //    e => e.DeptId,
            //    d => d.DeptId,
            //    (e, d) => new { Employee = e, Department = d.DeptName }
            //    );

            ////Func<TOuter, TKey> outerKeySelector,
            ////Func<Employee, DeptId> outerKeySelector,
            //// e => e.DeptId,
            //// (e) => {  return e.DeptId; }

            //var q75 = departments.Join(
            //    employees,
            //    d => d.DeptId,
            //    e => e.DeptId,
            //    (d, e) => new { Employee = e, Department = d.DeptName });

            //foreach (var item in q74)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Min, Max, Count, Avg, Sum
            //var q76 = employees.Min(e => e.Salary);
            //var q77 = employees.Max(e => e.Salary);
            //var q78 = employees.Count(e=>e.Salary > 5000);
            //var q79 = employees.Average(e => e.Salary);
            //var q80 = employees.Sum(e => e.Salary);

            //Console.WriteLine(q76);
            //Console.WriteLine(q77);
            //Console.WriteLine(q78);
            //Console.WriteLine(q79);
            //Console.WriteLine(q80);

            //var q81 = employees.Where(e => e.Salary > employees.Average(e => e.Salary));
            //var q82 = employees.Where(e => e.Salary > q76);
            #endregion
            /*------------------------------------------------------------------*/
            #region OfType
            //List<User> users = new List<User>
            //{
            //    new Male { Id = 1, Name = "Ahmed"},
            //    new Male { Id = 2, Name = "Mohamed"},
            //    new Female { Id = 3, Name = "Sara"},
            //    new Female { Id = 4, Name = "Mai"},
            //};

            //var q83 = users.OfType<Male>();
            //var q84 = users.OfType<Female>();

            //foreach (var item in q84)
            //{
            //    Console.WriteLine(item.Name);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Concat, Union, Except, Intersect
            //List<int> ints1 = new List<int> { 1, 1, 1, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //List<int> ints2 = new List<int> { 8, 9, 10, 11 };

            //var q85 = ints1.Concat(ints2);
            //var q86 = ints1.Union(ints2);
            //var q87 = ints1.Except(ints2);
            //var q88 = ints1.Intersect(ints2);

            //////var q88 = ints1.Intersect(Comparer)
            ////var q89 = ints1.IntersectBy(ints2, e => e.Id);

            //foreach (var item in q88)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Zip operator
            //List<int> nums = new List<int> { 1, 2, 3, 4 };
            //List<string> names = new List<string> { "A", "B", "C" };

            //var q90 = nums.Zip(names);
            //var q91 = nums.Zip(names, (num, nam) => new { Num = num, Name = nam });

            //foreach (var item in q91)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Indexed Select, Indexed Where
            //var q92 = employees.Select((e, i) => new { Employee = e, Index = i });
            //foreach (var item in q92)
            //{
            //    Console.WriteLine(item);
            //}

            //var q93 = employees.Where((e,i) => e.DeptId == 1 && i < 5);
            //foreach (var item in q93)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Insert, Update, Delete
            //// Insert
            //var emp2 = new Employee
            //{
            //    Id = 11,
            //    Name = "A",
            //    Salary = 5000,
            //    Age = 1,
            //    DeptId = 1,
            //};
            //employees.Add(emp2);
            //foreach (var item in employees)
            //{
            //    Console.WriteLine(item);
            //}

            //// Update
            //// 1- Catch the Object To Update
            //var empToUpdate = employees.FirstOrDefault(e => e.Id == 1);
            //if (empToUpdate == null)
            //{
            //    Console.WriteLine("No Element Found");
            //}
            //else
            //{
            //    // Update the Object
            //    empToUpdate.Name = "Updated Name";
            //    empToUpdate.Salary = 10000;
            //}

            //// Delete
            //// 1- Catch the Object To Delete
            //var empToDelete = employees.FirstOrDefault(e => e.Id == 1);
            //if (empToDelete == null)
            //{
            //    Console.WriteLine("No Element Found");
            //}
            //else
            //{
            //    // Delete the Object
            //    employees.Remove(empToDelete);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region GroupBy
            //var q94 = employees.GroupBy(e => e.DeptId);
            ////foreach (var item in q94)
            ////{
            ////    Console.WriteLine(item); //System.Linq.Grouping`2[System.Int32,LINQDemo.Employee]
            ////}

            //var q95 = from e in employees
            //          group e by e.DeptId;

            //var q96 = employees.Join(
            //    departments,
            //    e => e.DeptId,
            //    d => d.DeptId,
            //    (e, d) => new { Employee = e, Department = d.DeptName }
            //    ).GroupBy(a => a.Department);

            //var q97 = from e in employees
            //          join d in departments
            //          on e.DeptId equals d.DeptId
            //          group e by d.DeptName;

            //var q98 = from e in employees
            //          join d in departments
            //          on e.DeptId equals d.DeptId
            //          group e by d.DeptName into g
            //          select g;

            //foreach (var item in q98)
            //{
            //    Console.WriteLine($"Department Name: {item.Key}");
            //    foreach (var emp in item)
            //    {
            //        Console.WriteLine(emp);
            //    }
            //}

            //// IEnumerable<IGrouping<TKey, TSource>>
            //// [{1, Emp1}, {1, Emp2}, {1, Emp3}, {2, Emp4}, {2, Emp5}]
            //// [{Key = 1, List<Empolyee>}, {Key = 2, List<Empolyee>}]
            //// Key => item.Key
            //// List<Employee> => item
            #endregion
            /*------------------------------------------------------------------*/
            #region GroupBy and Aggregate Functions
            //var q99 = from e in employees
            //          join d in departments
            //          on e.DeptId equals d.DeptId
            //          group e by d.DeptName into g
            //          select new
            //          {
            //              Department = g.Key,
            //              TotalSalary = g.Sum(e=>e.Salary),
            //              MinSalary = g.Min(e => e.Salary),
            //              MaxSalary = g.Max(e => e.Salary),
            //              AvgSalary = g.Average(e => e.Salary),
            //          };

            //var q100 = employees.Join(
            //    departments,
            //    e => e.DeptId,
            //    d => d.DeptId,
            //    (e, d) => new { Employee = e, Department = d.DeptName }
            //    )
            //    .GroupBy(a => a.Department)
            //    .Select(g => new
            //    {
            //        Department = g.Key,
            //        TotalSalary = g.Sum(e => e.Employee.Salary),
            //        MinSalary = g.Min(e => e.Employee.Salary),
            //        MaxSalary = g.Max(e => e.Employee.Salary),
            //        AvgSalary = g.Average(e => e.Employee.Salary),
            //    });

            //foreach (var item in q99)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Mix
            //var q101 = (from e in employees
            //            where e.DeptId == 1
            //            select e).FirstOrDefault();
            //Console.WriteLine(q101);
            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}

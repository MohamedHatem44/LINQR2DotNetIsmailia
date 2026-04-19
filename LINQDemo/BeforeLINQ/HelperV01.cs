namespace LINQDemo.BeforeLINQ
{
    public class HelperV01
    {
        /*------------------------------------------------------------------*/
        public static List<Employee> GetEmployeesWithNameStartWith(string val)
        {
            var employees = Repository.GetEmployees();
            var result = new List<Employee>();

            foreach (var emp in employees)
            {
                if (emp.Name.ToLower().StartsWith(val.ToLower()))
                {
                    result.Add(emp);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
        public static List<Employee> GetEmployeesWithNameEndWith(string val)
        {
            var employees = Repository.GetEmployees();
            var result = new List<Employee>();

            foreach (var emp in employees)
            {
                if (emp.Name.ToLower().EndsWith(val.ToLower()))
                {
                    result.Add(emp);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
        public static List<Employee> GetEmployeesWithNameContains(string val)
        {
            var employees = Repository.GetEmployees();
            var result = new List<Employee>();

            foreach (var emp in employees)
            {
                if (emp.Name.ToLower().Contains(val.ToLower()))
                {
                    result.Add(emp);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
    }
}

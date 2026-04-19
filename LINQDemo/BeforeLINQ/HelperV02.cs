namespace LINQDemo.BeforeLINQ
{
    public class HelperV02
    {
        /*------------------------------------------------------------------*/
        public static List<Employee> FilterEmployees(List<Employee> employees, Predicate<Employee> predicate)
        {
            //var employees = Repository.GetEmployees();
            var result = new List<Employee>();

            foreach (var emp in employees)
            {
                if (predicate(emp))
                {
                    result.Add(emp);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
    }
}

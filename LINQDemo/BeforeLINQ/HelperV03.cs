namespace LINQDemo.BeforeLINQ
{
    public static class HelperV03
    {
        /*------------------------------------------------------------------*/
        public static List<Employee> FilterEmployees(this List<Employee> employees, Predicate<Employee> predicate)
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

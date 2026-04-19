namespace LINQDemo.BeforeLINQ
{
    public static class HelperV04
    {
        /*------------------------------------------------------------------*/
        public static IEnumerable<T> Filter<T>(this IEnumerable<T> collection, Predicate<T> predicate)
        {
            var result = new List<T>();

            foreach (var item in collection)
            {
                if (predicate(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
    }
}

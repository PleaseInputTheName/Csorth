namespace Csorth.src.Extensions
{
    public static class ListExtensions
    {
        public static void Push<T>(this List<T> arr, T value)
        {
            arr.Add(value);
        }

        public static T Pop<T>(this List<T> arr)
        {
            if (arr is null || arr.Count == 0)
            {
                throw new InvalidOperationException("ERROR: could not pop an empty list");
            }
            T item = arr[^1];
            arr.RemoveAt(arr.Count - 1);
            return item;
        }
    }
}

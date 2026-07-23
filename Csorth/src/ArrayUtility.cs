namespace Csorth.src
{
    public static class ArrayUtility
    {
        public static void Deconstruct<T>(this T[] array, out T? first, out T[] rest)
        {
            if (array == null || array.Length == 0)
            {
                first = default;
                rest = [];
            }
            else
            {
                first = array[0];
                rest = array[1..];
            }
        }
    }
}

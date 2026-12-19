using System;
using System.Collections.Generic;

namespace _Content.Scripts.Utils
{
    public static class Extensions
    {
        public static void Shuffle<T>(this List<T> list)
        {
            var rnd = new Random();
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = rnd.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public static T Random<T>(this T[] array)
        {
            var rnd = new Random();
            return array[rnd.Next(array.Length)];
        }
    }
}
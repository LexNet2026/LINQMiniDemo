using System;
using System.Collections.Generic;
using System.Text;

namespace LINQMiniDemo;

internal static class LINQDemoExtensions
{
    public static IEnumerable<T> CustomWhere<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        foreach (T item in source)
        {
            if(predicate(item))
                yield return item;
        }
    }
}

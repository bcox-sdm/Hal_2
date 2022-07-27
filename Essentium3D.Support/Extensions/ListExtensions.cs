using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Support.Extensions
{
    public static class ListExtensions
    {
        /// <summary>
        /// Returns a shallow copy of the specified <paramref name="collection"/>.
        /// </summary>
        public static List<T> Copy<T>(this List<T> collection)
        {
            return collection.ToList();
        }
    }
}

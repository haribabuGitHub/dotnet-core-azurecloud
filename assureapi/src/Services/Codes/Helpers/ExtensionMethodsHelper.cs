// <copyright file="ExtensionMethodsHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Helpers
{
    using System;
    using System.Linq;
    using System.Linq.Expressions;

    /// <summary>
    /// ExtensionMethodsHelper.
    /// </summary>
    public static class ExtensionMethodsHelper
    {
        /// <summary>
        /// OrderByField.
        /// </summary>
        /// <typeparam name="T">T.</typeparam>
        /// <param name="q">q.</param>
        /// <param name="fieldToSort">fieldToSort.</param>
        /// <param name="isAscending">isAscending.</param>
        /// <returns>IQueryable.</returns>
        public static IQueryable<T> OrderByField<T>(this IQueryable<T> q, string fieldToSort, bool isAscending)
        {
            var param = Expression.Parameter(typeof(T), "p");
            var prop = Expression.Property(param, fieldToSort);
            var exp = Expression.Lambda(prop, param);
            string method = isAscending ? "OrderBy" : "OrderByDescending";
            Type[] types = new Type[] { q.ElementType, exp.Body.Type };
            var mce = Expression.Call(typeof(Queryable), method, types, q.Expression, exp);
            return q.Provider.CreateQuery<T>(mce);
        }
    }
}

using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Extensions
{
    public static class IQueryableExtensions
    {
        /// <summary>
        /// Applies filtering based on a search term and a list of searchable properties.
        /// </summary>
        public static IQueryable<T> ApplyFiltering<T>(this IQueryable<T> query, string? search, params Expression<Func<T, string>>[] searchableProperties)
        {
            if (!string.IsNullOrEmpty(search) && searchableProperties.Any())
            {
                var parameter = Expression.Parameter(typeof(T), "x");
                Expression? filterExpression = null;

                foreach (var property in searchableProperties)
                {
                    var member = property.Body as MemberExpression ?? throw new ArgumentException("Invalid property expression");
                    var propertyAccess = Expression.Property(parameter, member.Member.Name);
                    var searchExpression = Expression.Constant(search);
                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                    var containsCall = Expression.Call(propertyAccess, containsMethod!, searchExpression);

                    filterExpression = filterExpression == null ? containsCall : Expression.OrElse(filterExpression, containsCall);
                }

                var lambda = Expression.Lambda<Func<T, bool>>(filterExpression, parameter);
                query = query.Where(lambda);
            }

            return query;
        }

        /// <summary>
        /// Applies sorting dynamically based on a single column and sort order.
        /// </summary>
        public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, string? sortColumn, string? sortOrder)
        {
            if (string.IsNullOrEmpty(sortColumn))
                return query;

            var property = typeof(T).GetProperty(sortColumn, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (property == null) return query;

            var param = Expression.Parameter(typeof(T), "x");
            var propertyAccess = Expression.Property(param, property);
            var lambda = Expression.Lambda(propertyAccess, param);

            bool isDescending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            var method = isDescending ? "OrderByDescending" : "OrderBy";

            return ApplyOrder(query, method, lambda);
        }

        private static IOrderedQueryable<T> ApplyOrder<T>(IQueryable<T> query, string methodName, LambdaExpression keySelector)
        {
            var type = typeof(Queryable);
            var method = type.GetMethods()
                .FirstOrDefault(m => m.Name == methodName && m.GetParameters().Length == 2)
                ?.MakeGenericMethod(typeof(T), keySelector.Body.Type);

            return (IOrderedQueryable<T>)method!.Invoke(null, new object[] { query, keySelector })!;
        }

        /// <summary>
        /// Applies pagination to the query.
        /// </summary>
        public static async Task<PagedResult<T>> ApplyPaginationAsync<T>(this IQueryable<T> query, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            int totalRecords = await query.CountAsync(cancellationToken);
            var data = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PagedResult<T>(data, pageNumber, pageSize, totalRecords);
        }
    }
}

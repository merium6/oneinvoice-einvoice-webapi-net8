using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class InvoiceService : IInvoiceService
    {
        public InvoiceResponseError MapError(InvoiceResponseError error, InvoiceResponseError? parent = null)
        {
            var entity = new InvoiceResponseError(
                      error.ErrorCode
                    , error.ErrorMessage
                    , error.ErrorMessageMS ?? null
                    , error.PropertyName ?? null
                    , error.PropertyPath
                    );
            if (parent != null)
            {
                entity.SetParent(parent);
            }
            if (error.InnerError != null && error.InnerError.Any())
            {
                entity.Children = new List<InvoiceResponseError>();
                foreach (var inner in error.InnerError)
                {
                    var childEntity = MapError(inner, entity);
                    entity.AddChild(childEntity);
                }
            }
            return entity;
        }
        public void AddErrorToList(InvoiceResponseError root, List<InvoiceResponseError> list)
        {
            list.Add(root);
            if (root.Children != null)
            {
                foreach (var child in root.Children)
                {
                    AddErrorToList(child, list);
                }
            }
        }
        public async Task<Result<T>> GetOrThrowIfNullAsync<T>(int? id, Func<int, Task<T?>> fetchFunc, string entityName) where T : class
        {
            if (id == null || id <= 0)
            {
                return Result.Failure<T>(new Error($"{entityName}", $"{entityName} with ID is required and must be valid."));
            }
            var entity = await fetchFunc(id.Value);
            if (entity == null)
            {
                return Result.Failure<T>(new Error($"{entityName}", $"{entityName} with ID {id} does not exist."));
            }
            return entity;
        }
    }
}

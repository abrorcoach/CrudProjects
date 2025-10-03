using CqrsProduct.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CqrsProduct.Application.Interfaces;

public interface IProductWriteRepository
{
    Task<int> AddAsync(Product product);
    Task DeleteAsync(Product product);
    Task UpdateAsync(Product product);
}

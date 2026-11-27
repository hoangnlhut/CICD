using DemoCICD.Domain.Abstractions.Dappers;
using DemoCICD.Domain.Abstractions.Dappers.Repositories.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoCICD.Infrastructure.Dapper
{
    public class UnitOfWork : IUnitOfWork
    {
        public UnitOfWork(IProductRepository productRepository)
        {
            this.ProductRepository = productRepository;
        }

        public IProductRepository ProductRepository { get; }
    }
}

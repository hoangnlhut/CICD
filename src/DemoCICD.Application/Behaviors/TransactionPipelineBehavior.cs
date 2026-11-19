using DemoCICD.Domain.Abstractions;
using DemoCICD.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DemoCICD.Application.Behaviors
{
    public class TransactionPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IUnitOfWork _unitOfWork; // SQL-SERVER-STRATEGY-2
        private readonly ApplicationDbContext _context; // SQL-SERVER-STRATEGY-1

        public TransactionPipelineBehavior(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }
        public async Task<TResponse> Handle(TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
        {
            Console.WriteLine($"TransactionPipelineBehavior SECONDDDD: {typeof(TRequest).Name}");
            if (!IsCommand()) // In case TRequest is QueryRequest just ignore
                return await next();

            #region ============== SQL-SERVER-STRATEGY-1 ==============

            //// Use of an EF Core resiliency strategy when using multiple DbContexts within an explicit BeginTransaction():
            //// Can use pair with retry execution strategy - WARNING
            //// https://learn.microsoft.com/ef/core/miscellaneous/connection-resiliency
            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                {
                    var response = await next();
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    Console.WriteLine($"TransactionPipelineBehavior SECONDDDD: COMPLETED");
                    return response;
                }

            });
            #endregion ============== SQL-SERVER-STRATEGY-1 ==============

            #region ============== SQL-SERVER-STRATEGY-2 ==============

            //IMPORTANT: passing "TransactionScopeAsyncFlowOption.Enabled" to the TransactionScope constructor. This is necessary to be able to use it with async/await.
            // Can not use pair with retry execution strategy - WARNING
            //using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            //{
            //    var response = await next(); //this is where the actual command handler is called and executed
            //    await _unitOfWork.SaveChangesAsync(cancellationToken);
            //    transaction.Complete();
            //    await _unitOfWork.DisposeAsync();
            //    return response;
            //}
            #endregion ============== SQL-SERVER-STRATEGY-2 ==============
            

        }

        private bool IsCommand()
            => typeof(TRequest).Name.EndsWith("Command");
    }
}

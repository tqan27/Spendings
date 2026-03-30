using System;
using System.Collections.Generic;
using System.Text;
using Spendings.Domain.Entities;

namespace Spendings.Application.Interfaces
{
    public interface ISpendingsServices
    {
        //read
        Task<List<SpendingsTransaction>> GettAllAsync();
        Task<List<SpendingsAccount>> GetAllAccountSync();
        Task<List<SpendingsCategory>> GetAllCategoryAsync();
        Task<List<SpendingsTransfer>> GetSpendingsTransfersAsync();

        //create
        Task AddAsync(SpendingsTransaction transaction);
        Task AddAccountSync(SpendingsAccount account);
        Task AddCategoryAsync(SpendingsCategory category);
        Task AddTransferAsync(SpendingsTransfer transfer);
    }
}

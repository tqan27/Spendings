using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Spendings.Domain.Entities;
using Spendings.Application.Interfaces;
using Spendings.Infrastructure.Persistence;
using Microsoft.Build.Framework;


namespace Spendings.Infrastructure.Repositories
{
    public class SpendingsRepository : ISpendingsServices
    {
        private readonly AppDbContext _db;

        public SpendingsRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<SpendingsTransaction>> GettAllAsync()
        {
            return await _db.Transactions.ToListAsync();
        }

        public async Task AddAsync(SpendingsTransaction transaction)
        {
            await _db.Transactions.AddAsync(transaction);
            await _db.SaveChangesAsync();
        }

        public async Task<List<SpendingsAccount>> GetAllAccountSync()
        {
            return await _db.Accounts.ToListAsync();
        }
        public async Task AddAccountSync(SpendingsAccount account)
        {
            await _db.Accounts.AddAsync(account);
            await _db.SaveChangesAsync();
        }

        public async Task<List<SpendingsCategory>> GetAllCategoryAsync()
        {
            return await _db.Categories.ToListAsync();
        }

        public async Task AddCategoryAsync(SpendingsCategory category)
        {
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
        }

        public async Task<List<SpendingsTransfer>> GetSpendingsTransfersAsync()
        {
            return await _db.Transfers.ToListAsync();
        }

        public async Task AddTransferAsync(SpendingsTransfer transfer)
        {
            await _db.Transfers.AddAsync(transfer);
            await _db.SaveChangesAsync();
        }
    }
}


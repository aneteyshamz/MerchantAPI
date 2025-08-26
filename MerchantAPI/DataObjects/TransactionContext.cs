using MerchantAPI.AdminObjects;
using Microsoft.EntityFrameworkCore;

namespace MerchantAPI.DataObjects
{
    public class TransactionContext : DbContext
    {
       


    
        public TransactionContext(DbContextOptions<TransactionContext> options) : base(options) { }

        public DbSet<Transaction> Transactions { get; set; }
    

}
}

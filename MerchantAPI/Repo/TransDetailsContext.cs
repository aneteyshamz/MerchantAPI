using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;


namespace MerchantAPI.Repo
{
    public class TransDetailsContext : DbContext
    {


            public TransDetailsContext(DbContextOptions<TransDetailsContext> options)
                : base(options)
            {
            }

            public DbSet<TransactionDetail> Remittances { get; set; }
        
    

}
}

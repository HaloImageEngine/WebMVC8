using Microsoft.EntityFrameworkCore;
using WebMVC8.Models;

namespace WebMVC8.Data
{
    public class DataContextItems : DbContext
    {

        public DataContextItems(DbContextOptions<DataContextItems> options) : base(options) { }

        public DbSet<Item> Items { get; set; }



    }
}

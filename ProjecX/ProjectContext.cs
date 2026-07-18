using Microsoft.EntityFrameworkCore;
using ProjecX.Models;

namespace ProjecX
{
    public class ProjectContext : DbContext
    {
        public DbSet<User> users {  get; set; }



    }
}

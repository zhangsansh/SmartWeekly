using SmartWeekly.Models;
using System.Data.Entity;

namespace SmartWeekly.DBContext
{
    public class SmartWeeklyContext : DbContext
    {
        public SmartWeeklyContext():base("name=SmartWeekly")
        {
        }

        public virtual DbSet<Accept> Accepts { get; set; }
        public virtual DbSet<Coworker> Coworkers { get; set; }
        public virtual DbSet<Delay> Delays { get; set; }
        public virtual DbSet<Feedback> Feedbacks { get; set; }
        public virtual DbSet<Handover> Handovers { get; set; }
        public virtual DbSet<Hasten> Hastens { get; set; }
        public virtual DbSet<Todo> Todos { get; set; }
        public virtual DbSet<TodoType> TodoTypes { get; set; }
        public virtual DbSet<User> Users { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using crashCource_2.Models;

namespace crashCource_2.Data
{
    public class AlicationDB_2Context : DbContext
    {
        public AlicationDB_2Context (DbContextOptions<AlicationDB_2Context> options)
            : base(options)
        {
        }

        public DbSet<crashCource_2.Models.joke> joke { get; set; } = default!;
    }
}

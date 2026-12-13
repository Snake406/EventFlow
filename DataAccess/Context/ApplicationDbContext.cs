using Common.Models;
using Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using DataAccess.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Context
{




    //What is the role of this context class?
    //- This is an abstraction of the database
    //- in other words a database represented as a class
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {


        public DbSet<Event> Events { get; set; }
        public DbSet<Session> Sessions { get; set; }

        //other things which go inside the context class:
        //configuring the identity seed
        //generating column values e.g. Guid datatypes to be automatically stored in id columns
        //enabling lazy loading
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
        }

    }
}

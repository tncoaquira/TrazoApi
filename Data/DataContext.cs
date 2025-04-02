using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using TrazoApi.Application.Models;

namespace TrazoApi.Data
{
    public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
    {
        public DbSet<Parametric> Parametrics { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Procedure> Procedures { get; set; }
        public DbSet<Workflow> Workflows { get; set; }
        public DbSet<Node> Nodes { get; set; }
        public DbSet<Connection> Connections { get; set; }
        public DbSet<Field> Fields { get; set; }
        public DbSet<Container> Containers { get; set; }
        public DbSet<ContainerField> ContainerFields { get; set; }
        public DbSet<DataSet> DataSets  { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Parametric>(x =>
            {
                x.HasOne(y => y.Group)
                 .WithMany(y => y.Parametrics)
                 .HasForeignKey(y => y.GroupId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
            builder.Entity<DropdownOption>(x =>
            {
                x.HasOne(y => y.DropdownList)
                 .WithMany(y => y.DropdownOptions)
                 .HasForeignKey(y => y.DropdownListId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Procedure>(x =>
            {
                
                x.HasOne(y => y.Company)
                 .WithMany(y => y.Procedures)
                 .HasForeignKey(y => y.CompanyId)
                 .OnDelete(DeleteBehavior.Restrict);

                x.HasMany(y => y.DataSets)
                 .WithOne(y => y.Procedure)
                 .HasForeignKey(y => y.ProcedureId)
                 .OnDelete(DeleteBehavior.Restrict);
            }
            );

            builder.Entity<Workflow>(x =>
            {
                x.HasMany(y => y.Nodes)
                .WithOne(y => y.Workflow)
                .HasForeignKey(y => y.WorkflowId)
                .OnDelete(DeleteBehavior.Restrict);
            }
            );

            builder.Entity<Node>(x =>
            {
                x.HasOne(y => y.Container)
                 .WithMany(y => y.Nodes)
                 .HasForeignKey(y => y.ContainerId)
                 .OnDelete(DeleteBehavior.Restrict);
            }
            );

            builder.Entity<Connection>(x =>
            {
                x.HasOne(y => y.FromNode)
                 .WithMany(y => y.Connections)
                 .HasForeignKey(y => y.FromNodeId)
                 .OnDelete(DeleteBehavior.Restrict);

                x.HasOne(y => y.ToNode)
                 .WithMany()
                 .HasForeignKey(y => y.ToNodeId)
                 .OnDelete(DeleteBehavior.Restrict);
            }
            );

            builder.Entity<Container>(x =>
            {
                x.HasMany(y => y.ContainerFields)
                 .WithOne(y => y.Container)
                 .HasForeignKey(y => y.ContainerId)
                 .OnDelete(DeleteBehavior.Restrict);

                x.HasMany(y => y.DataSets)
                 .WithOne(y => y.Container)
                 .HasForeignKey(y => y.ContainerId)
                 .OnDelete(DeleteBehavior.Restrict);

                 x.HasOne(y => y.ParentContainer)
                 .WithMany(y => y.ChildContainers) 
                 .HasForeignKey(y => y.ParentContainerId)
                 .OnDelete(DeleteBehavior.Restrict);
            }
            );

            builder.Entity<Field>(x =>
            {
                x.HasMany(y => y.ContainerFields)
                 .WithOne(y => y.Field)
                 .HasForeignKey(y => y.FieldId)
                 .OnDelete(DeleteBehavior.Restrict);

                x.HasMany(y => y.DataSets)
                 .WithOne(y => y.Field)
                 .HasForeignKey(y => y.FieldId)
                 .OnDelete(DeleteBehavior.Restrict);
            }
            );
        }
    }

}
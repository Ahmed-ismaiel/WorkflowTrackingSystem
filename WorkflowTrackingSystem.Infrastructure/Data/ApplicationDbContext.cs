using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Emit;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace WorkflowTrackingSystem.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Workflow> Workflows { get; set; }
        public DbSet<WorkflowStep> WorkflowSteps { get; set; }
        public DbSet<Process> Processes { get; set; }
        public DbSet<ProcessStep> ProcessSteps { get; set; }
        public DbSet<ValidationLog> ValidationLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Workflow configuration
            modelBuilder.Entity<Workflow>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.HasIndex(e => e.Name);

                entity.HasMany(e => e.Steps)
                    .WithOne(s => s.Workflow)
                    .HasForeignKey(s => s.WorkflowId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Processes)
                    .WithOne(p => p.Workflow)
                    .HasForeignKey(p => p.WorkflowId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // WorkflowStep configuration
            modelBuilder.Entity<WorkflowStep>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.StepName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.AssignedTo).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ActionType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.NextStep).HasMaxLength(200);
                entity.Property(e => e.ValidationEndpoint).HasMaxLength(500);

                entity.HasIndex(e => new { e.WorkflowId, e.StepName });
            });

            // Process configuration
            modelBuilder.Entity<Process>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Initiator).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CurrentStep).HasMaxLength(200);

                entity.HasMany(e => e.ProcessSteps)
                    .WithOne(ps => ps.Process)
                    .HasForeignKey(ps => ps.ProcessId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.WorkflowId);
                entity.HasIndex(e => e.Initiator);
            });

            // ProcessStep configuration
            modelBuilder.Entity<ProcessStep>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.StepName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.AssignedTo).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PerformedBy).HasMaxLength(100);
                entity.Property(e => e.Action).HasMaxLength(50);
                entity.Property(e => e.Comments).HasMaxLength(1000);
                entity.Property(e => e.ValidationMessage).HasMaxLength(1000);

                entity.HasIndex(e => new { e.ProcessId, e.Status });
                entity.HasIndex(e => e.AssignedTo);
            });

            // ValidationLog configuration
            modelBuilder.Entity<ValidationLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.StepName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ValidationResponse).HasMaxLength(2000);
                entity.Property(e => e.ValidationEndpoint).HasMaxLength(500);
                entity.Property(e => e.ErrorMessage).HasMaxLength(1000);

                entity.HasIndex(e => e.ProcessId);
                entity.HasIndex(e => e.ValidatedAt);
            });
        }
    }
}

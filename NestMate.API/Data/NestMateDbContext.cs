using Microsoft.EntityFrameworkCore;
using NestMate.API.Models;

namespace NestMate.API.Data;

/// <summary>
/// The DbContext is the bridge between your C# code and the database.
/// It manages entity objects during runtime, including querying and saving data.
/// Think of it as a "session" with the database.
/// </summary>
public class NestMateDbContext : DbContext
{
    public NestMateDbContext(DbContextOptions<NestMateDbContext> options) : base(options) { }

    // Each DbSet represents a table in the database
    public DbSet<User> Users => Set<User>();
    public DbSet<Flat> Flats => Set<Flat>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseSplit> ExpenseSplits => Set<ExpenseSplit>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<BorrowedItem> BorrowedItems => Set<BorrowedItem>();
    public DbSet<Settlement> Settlements => Set<Settlement>();
    public DbSet<ExpenseHistory> ExpenseHistories => Set<ExpenseHistory>();

    /// <summary>
    /// OnModelCreating lets us configure relationships, constraints, and indexes
    /// that can't be expressed with data annotations alone.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User email must be unique
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // One Flat has many Members (Users)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Flat)
            .WithMany(f => f.Members)
            .HasForeignKey(u => u.FlatId)
            .OnDelete(DeleteBehavior.SetNull);

        // One User has many Expenses (as payer)
        modelBuilder.Entity<Expense>()
            .HasOne(e => e.PaidByUser)
            .WithMany(u => u.Expenses)
            .HasForeignKey(e => e.PaidByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // One Flat has many Expenses
        modelBuilder.Entity<Expense>()
            .HasOne(e => e.Flat)
            .WithMany(f => f.Expenses)
            .HasForeignKey(e => e.FlatId)
            .OnDelete(DeleteBehavior.Cascade);

        // ExpenseSplit relationships
        modelBuilder.Entity<ExpenseSplit>()
            .HasOne(es => es.Expense)
            .WithMany(e => e.Splits)
            .HasForeignKey(es => es.ExpenseId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ExpenseSplit>()
            .HasOne(es => es.User)
            .WithMany(u => u.ExpenseSplits)
            .HasForeignKey(es => es.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Note relationships
        modelBuilder.Entity<Note>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notes)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Note>()
            .HasOne(n => n.Flat)
            .WithMany(f => f.SharedNotes)
            .HasForeignKey(n => n.FlatId)
            .OnDelete(DeleteBehavior.SetNull);

        // BorrowedItem - Owner relationship (no cascade to avoid cycles)
        modelBuilder.Entity<BorrowedItem>()
            .HasOne(b => b.Owner)
            .WithMany()
            .HasForeignKey(b => b.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // BorrowedItem - Borrower relationship
        modelBuilder.Entity<BorrowedItem>()
            .HasOne(b => b.BorrowedBy)
            .WithMany()
            .HasForeignKey(b => b.BorrowedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Expense - ModifiedBy relationship
        modelBuilder.Entity<Expense>()
            .HasOne(e => e.ModifiedByUser)
            .WithMany()
            .HasForeignKey(e => e.ModifiedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ExpenseHistory relationships
        modelBuilder.Entity<ExpenseHistory>()
            .HasOne(h => h.Expense)
            .WithMany(e => e.History)
            .HasForeignKey(h => h.ExpenseId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ExpenseHistory>()
            .HasOne(h => h.ModifiedByUser)
            .WithMany()
            .HasForeignKey(h => h.ModifiedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Settlement relationships
        modelBuilder.Entity<Settlement>()
            .HasOne(s => s.PaidByUser)
            .WithMany()
            .HasForeignKey(s => s.PaidByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Settlement>()
            .HasOne(s => s.PaidToUser)
            .WithMany()
            .HasForeignKey(s => s.PaidToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Settlement>()
            .HasOne(s => s.Flat)
            .WithMany()
            .HasForeignKey(s => s.FlatId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

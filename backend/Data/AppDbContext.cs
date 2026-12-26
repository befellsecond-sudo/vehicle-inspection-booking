using InspectionBooking.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace InspectionBooking.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<InspectionType> InspectionTypes => Set<InspectionType>();
    public DbSet<User> Users => Set<User>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Remove(typeof(ForeignKeyIndexConvention));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var roles = modelBuilder.Entity<StaffRole>();
        roles.ToTable("roles");
        roles.HasKey(item => item.Code).HasName("roles_pkey");
        roles.Property(item => item.Code).HasColumnName("code").HasMaxLength(32);
        roles.Property(item => item.Name).HasColumnName("name").HasMaxLength(64).IsRequired();
        roles.HasData(
            new StaffRole { Code = "Receiver", Name = "Принимающий" },
            new StaffRole { Code = "Expert", Name = "Технический эксперт" });

        var statuses = modelBuilder.Entity<InspectionStatus>();
        statuses.ToTable("statuses");
        statuses.HasKey(item => item.Code).HasName("statuses_pkey");
        statuses.Property(item => item.Code).HasColumnName("code").HasMaxLength(32);
        statuses.Property(item => item.Name).HasColumnName("name").HasMaxLength(64).IsRequired();
        statuses.HasData(
            new InspectionStatus { Code = "New", Name = "Новая" },
            new InspectionStatus { Code = "InProgress", Name = "В работе" },
            new InspectionStatus { Code = "Closed", Name = "Закрыта" },
            new InspectionStatus { Code = "Cancelled", Name = "Отменена" });

        var inspectionTypes = modelBuilder.Entity<InspectionType>();
        inspectionTypes.ToTable("inspection_types", table =>
        {
            table.HasCheckConstraint("inspection_types_id_check", "id > 0");
            table.HasCheckConstraint("inspection_types_name_check", "btrim(name) <> ''");
        });
        inspectionTypes.HasKey(type => type.Id).HasName("inspection_types_pkey");
        inspectionTypes.Property(type => type.Id).HasColumnName("id").ValueGeneratedNever();
        inspectionTypes.Property(type => type.Name).HasColumnName("name").HasMaxLength(128).IsRequired();

        var users = modelBuilder.Entity<User>();
        users.ToTable("users", table =>
        {
            table.HasCheckConstraint("users_id_check", "id > 0");
            table.HasCheckConstraint("users_login_check", "btrim(login) <> ''");
        });
        users.HasOne<StaffRole>().WithMany()
            .HasForeignKey(item => item.Role).OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("users_role_fkey");
        users.HasKey(user => user.Id).HasName("users_pkey");
        users.HasAlternateKey(user => user.Login).HasName("users_login_key");
        users.Property(user => user.Id).HasColumnName("id").ValueGeneratedNever();
        users.Property(user => user.Login).HasColumnName("login").HasMaxLength(128).IsRequired();
        users.Property(user => user.Role).HasColumnName("role").HasMaxLength(32).IsRequired();
        users.Property(user => user.PasswordHash).HasColumnName("password_hash");

        var tickets = modelBuilder.Entity<Ticket>();
        tickets.ToTable("tickets", table =>
        {
            table.HasCheckConstraint("tickets_number_check", "btrim(number) <> ''");
            table.HasCheckConstraint("tickets_title_check", "char_length(btrim(title)) >= 5");
            table.HasCheckConstraint("tickets_description_check", "char_length(description) >= 10");
            table.HasCheckConstraint("tickets_in_progress_assignee_check", "status <> 'InProgress' OR assignee_user_id IS NOT NULL");
        });
        tickets.HasOne<InspectionStatus>().WithMany()
            .HasForeignKey(item => item.Status).OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("tickets_status_fkey");
        tickets.HasKey(ticket => ticket.Id).HasName("tickets_pkey");
        tickets.HasAlternateKey(ticket => ticket.Number).HasName("tickets_number_key");
        tickets.HasIndex(ticket => ticket.Status).HasDatabaseName("tickets_status_idx");
        tickets.HasIndex(ticket => ticket.InspectionTypeId).HasDatabaseName("tickets_inspection_type_id_idx");

        tickets.Property(ticket => ticket.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        tickets.Property(ticket => ticket.Number).HasColumnName("number").HasMaxLength(32).IsRequired();
        tickets.Property(ticket => ticket.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
        tickets.Property(ticket => ticket.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
        tickets.Property(ticket => ticket.Status).HasColumnName("status").HasMaxLength(32).HasDefaultValue(TicketStatus.New).IsConcurrencyToken();
        tickets.Property(ticket => ticket.InspectionTypeId).HasColumnName("inspection_type_id");
        tickets.Property(ticket => ticket.CreatedByUserId).HasColumnName("created_by_user_id");
        tickets.Property(ticket => ticket.AssigneeUserId).HasColumnName("assignee_user_id").IsConcurrencyToken();
        tickets.Property(ticket => ticket.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        tickets.HasOne(ticket => ticket.InspectionType).WithMany()
            .HasForeignKey(ticket => ticket.InspectionTypeId).OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("tickets_inspection_type_id_fkey");
        tickets.HasOne<User>().WithMany()
            .HasForeignKey(ticket => ticket.CreatedByUserId).OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("tickets_created_by_user_id_fkey");
        tickets.HasOne(ticket => ticket.Assignee).WithMany()
            .HasForeignKey(ticket => ticket.AssigneeUserId).OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("tickets_assignee_user_id_fkey");
    }
}

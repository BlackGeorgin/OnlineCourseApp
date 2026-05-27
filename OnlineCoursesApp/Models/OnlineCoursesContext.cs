using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OnlineCoursesApp.Models;

public partial class OnlineCoursesContext : DbContext
{
    public OnlineCoursesContext()
    {
    }

    public OnlineCoursesContext(DbContextOptions<OnlineCoursesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseTeacher> CourseTeachers { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentCourse> StudentCourses { get; set; }

    public virtual DbSet<StudentTask> StudentTasks { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<TaskTeacher> TaskTeachers { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Allow override via environment variable or connection file placed next to exe.
            // Env var: ONLINECOURSES_CONNECTION
            // File: connection.txt (contains connection string)
            var baseDir = AppContext.BaseDirectory;
            var filePath = System.IO.Path.Combine(baseDir, "connection.txt");
            var envCs = System.Environment.GetEnvironmentVariable("ONLINECOURSES_CONNECTION");
            if (!string.IsNullOrEmpty(envCs))
            {
                try
                {
                    using var conn = new Microsoft.Data.SqlClient.SqlConnection(envCs);
                    conn.Open();
                    conn.Close();
                    optionsBuilder.UseSqlServer(envCs);
                    return;
                }
                catch { }
            }
            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    var fileCs = System.IO.File.ReadAllText(filePath).Trim();
                    if (!string.IsNullOrEmpty(fileCs))
                    {
                        using var conn = new Microsoft.Data.SqlClient.SqlConnection(fileCs);
                        conn.Open();
                        conn.Close();
                        optionsBuilder.UseSqlServer(fileCs);
                        return;
                    }
                }
                catch { }
            }

            // Try a set of common local connection strings and pick the first that works.
            var candidates = new[]
            {
                // Prioritise the user's shown instance
                "Server=ERROR\\SQLEXPRESS;Database=OnlineCourses;Trusted_Connection=True;TrustServerCertificate=True;",
                "Server=(localdb)\\MSSQLLocalDB;Database=OnlineCourses;Trusted_Connection=True;",
                "Server=.\\SQLEXPRESS;Database=OnlineCourses;Trusted_Connection=True;",
                "Server=localhost;Database=OnlineCourses;Trusted_Connection=True;"
            };

            foreach (var cs in candidates)
            {
                try
                {
                    using var conn = new Microsoft.Data.SqlClient.SqlConnection(cs);
                    conn.Open();
                    conn.Close();

                    optionsBuilder.UseSqlServer(cs);
                    return;
                }
                catch
                {
                    // try next
                }
            }

            // Fallback: use first candidate (may still fail)
            optionsBuilder.UseSqlServer(candidates[0]);
        }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.IdCourse).HasName("PK__Course__E2B749CD9CFF81E9");

            entity.ToTable("Course");

            entity.Property(e => e.IdCourse).HasColumnName("ID_Course");
            entity.Property(e => e.Category).HasMaxLength(40);
            entity.Property(e => e.Cost).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.Description).HasMaxLength(40);
            entity.Property(e => e.Title).HasMaxLength(30);
        });

        modelBuilder.Entity<CourseTeacher>(entity =>
        {
            entity.HasKey(e => e.IdCourseTeacher).HasName("PK__Course_T__2553867D57FD4843");

            entity.ToTable("Course_Teacher");

            entity.Property(e => e.IdCourseTeacher).HasColumnName("ID_Course_Teacher");
            entity.Property(e => e.IdCourse).HasColumnName("ID_Course");
            entity.Property(e => e.IdTeacher).HasColumnName("ID_Teacher");

            entity.HasOne(d => d.IdCourseNavigation).WithMany(p => p.CourseTeachers)
                .HasForeignKey(d => d.IdCourse)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Course_Te__ID_Co__37A5467C");

            entity.HasOne(d => d.IdTeacherNavigation).WithMany(p => p.CourseTeachers)
                .HasForeignKey(d => d.IdTeacher)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Course_Te__ID_Te__36B12243");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.IdStudent).HasName("PK__Student__B9FFFA955BFB1CF5");

            entity.ToTable("Student");

            entity.Property(e => e.IdStudent).HasColumnName("ID_Student");
            entity.Property(e => e.IdUser).HasColumnName("ID_User");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Students)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Student__ID_User__2A4B4B5E");
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.HasKey(e => e.IdStudentCourse).HasName("PK__Student___1D6C3F27E2A1B720");

            entity.ToTable("Student_Course");

            entity.Property(e => e.IdStudentCourse).HasColumnName("ID_Student_Course");
            entity.Property(e => e.ComplitionDate).HasColumnName("Complition date");
            entity.Property(e => e.IdCourse).HasColumnName("ID_Course");
            entity.Property(e => e.IdStudent).HasColumnName("ID_Student");
            entity.Property(e => e.StartDate).HasColumnName("Start date");
            entity.Property(e => e.Status).HasMaxLength(10);

            entity.HasOne(d => d.IdCourseNavigation).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => d.IdCourse)
                .HasConstraintName("FK__Student_C__ID_Co__32E0915F");

            entity.HasOne(d => d.IdStudentNavigation).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => d.IdStudent)
                .HasConstraintName("FK__Student_C__ID_St__33D4B598");
        });

        modelBuilder.Entity<StudentTask>(entity =>
        {
            entity.HasKey(e => e.IdStudentTask).HasName("PK__Student___07A3B32393F04272");

            entity.ToTable("Student_Task");

            entity.Property(e => e.IdStudentTask).HasColumnName("ID_Student_Task");
            entity.Property(e => e.IdStudent).HasColumnName("ID_Student");
            entity.Property(e => e.IdTask).HasColumnName("ID_Task");

            // Student's response moved to StudentTask table

            entity.Property(e => e.Rating)
                .HasColumnName("Rating");

            entity.HasOne(d => d.IdStudentNavigation).WithMany(p => p.StudentTasks)
                .HasForeignKey(d => d.IdStudent)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Student_T__ID_St__3A81B327");

            entity.HasOne(d => d.IdTaskNavigation).WithMany(p => p.StudentTasks)
                .HasForeignKey(d => d.IdTask)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Student_T__ID_Ta__3B75D760");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.IdTask).HasName("PK__Task__C94D903DA1B66931");

            entity.ToTable("Task", tb => tb.HasTrigger("triggerTask"));

            entity.Property(e => e.IdTask).HasColumnName("ID_Task");
            entity.Property(e => e.Description).HasMaxLength(70);
            entity.Property(e => e.IdCourse).HasColumnName("ID_Course");
            entity.Property(e => e.IdTeacher).HasColumnName("ID_Teacher");
            // Student's response moved to StudentTask table
            entity.Property(e => e.Title).HasMaxLength(70);

            entity.HasOne(d => d.IdCourseNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdCourse)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Task__ID_Course__2F10007B");

            entity.HasOne(d => d.IdTeacherNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdTeacher)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Task__ID_Teacher__300424B4");
        });

        modelBuilder.Entity<TaskTeacher>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TaskTeacher");

            entity.Property(e => e.Задание).HasMaxLength(70);
            entity.Property(e => e.Описание).HasMaxLength(70);
            entity.Property(e => e.ОтветУченика)
                .HasMaxLength(200)
                .HasColumnName("Ответ ученика");
            entity.Property(e => e.Преподаватель).HasMaxLength(31);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.IdTeacher).HasName("PK__Teacher__99ED4E10A22B9693");

            entity.ToTable("Teacher");

            entity.Property(e => e.IdTeacher).HasColumnName("ID_Teacher");
            entity.Property(e => e.IdUser).HasColumnName("ID_User");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Teacher__ID_User__276EDEB3");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PK__User__ED4DE442CECCF78B");

            entity.ToTable("User", tb => tb.HasTrigger("triggerUser"));

            entity.Property(e => e.IdUser).HasColumnName("ID_User");
            entity.Property(e => e.EmailAdress)
                .HasMaxLength(40)
                .HasColumnName("Email adress");
            entity.Property(e => e.Name).HasMaxLength(15);
            entity.Property(e => e.Password).HasMaxLength(20);
            entity.Property(e => e.Surname).HasMaxLength(15);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

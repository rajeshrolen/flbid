using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Bigbot.Core.DBModels;

public partial class BigbotContext : DbContext
{
    public BigbotContext(DbContextOptions<BigbotContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActiveProject> ActiveProjects { get; set; }

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

    public virtual DbSet<ApiRateLimit> ApiRateLimits { get; set; }

    public virtual DbSet<Bid> Bids { get; set; }

    public virtual DbSet<Biddraft> Biddrafts { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<EmailQueue> EmailQueues { get; set; }

    public virtual DbSet<Freelancerauthtoken> Freelancerauthtokens { get; set; }

    public virtual DbSet<Freelancerproject> Freelancerprojects { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<PaymentTransaction> PaymentTransactions { get; set; }

    public virtual DbSet<ProfessionalTitle> ProfessionalTitles { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<SavedProject> SavedProjects { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserSetting> UserSettings { get; set; }

    public virtual DbSet<UserStatistic> UserStatistics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<ActiveProject>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("active_projects");

            entity.Property(e => e.AverageBid)
                .HasPrecision(10, 2)
                .HasColumnName("average_bid");
            entity.Property(e => e.BidCount).HasColumnName("bid_count");
            entity.Property(e => e.ClientCountry)
                .HasMaxLength(1)
                .HasColumnName("client_country")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.ClientName)
                .HasMaxLength(1)
                .HasColumnName("client_name")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.ClientRating)
                .HasPrecision(3, 2)
                .HasColumnName("client_rating");
            entity.Property(e => e.ClientReviewCount).HasColumnName("client_review_count");
            entity.Property(e => e.ClientTotalSpent)
                .HasPrecision(10, 2)
                .HasColumnName("client_total_spent");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(1)
                .HasColumnName("currency")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.ExternalProjectId)
                .HasMaxLength(1)
                .HasColumnName("external_project_id")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsClientPaymentVerified).HasColumnName("is_client_payment_verified");
            entity.Property(e => e.MatchScore).HasColumnName("match_score");
            entity.Property(e => e.MatchesFilters).HasColumnName("matches_filters");
            entity.Property(e => e.MaxBudget)
                .HasPrecision(10, 2)
                .HasColumnName("max_budget");
            entity.Property(e => e.MinBudget)
                .HasPrecision(10, 2)
                .HasColumnName("min_budget");
            entity.Property(e => e.PostedDate)
                .HasColumnType("datetime")
                .HasColumnName("posted_date");
            entity.Property(e => e.ProjectType)
                .HasMaxLength(1)
                .HasColumnName("project_type")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.RequiredSkills)
                .HasColumnName("required_skills")
                .UseCollation("utf8mb4_bin");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasColumnName("status")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.Title)
                .HasMaxLength(1)
                .HasColumnName("title")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.TotalBidsPlaced).HasColumnName("total_bids_placed");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("activity_logs")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.ActivityType, "idx_activity_type");

            entity.HasIndex(e => e.CreatedAt, "idx_created_at");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActivityType)
                .HasMaxLength(100)
                .HasColumnName("activity_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.IpAddress)
                .HasMaxLength(50)
                .HasColumnName("ip_address");
            entity.Property(e => e.Metadata)
                .HasColumnName("metadata")
                .UseCollation("utf8mb4_bin");
            entity.Property(e => e.UserAgent)
                .HasColumnType("text")
                .HasColumnName("user_agent");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.ActivityLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("activity_logs_ibfk_1");
        });

        modelBuilder.Entity<ApiRateLimit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("api_rate_limits")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.ResetAt, "idx_reset_at");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Endpoint)
                .HasMaxLength(200)
                .HasColumnName("endpoint");
            entity.Property(e => e.LastRequestAt)
                .HasColumnType("datetime")
                .HasColumnName("last_request_at");
            entity.Property(e => e.RequestCount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("request_count");
            entity.Property(e => e.ResetAt)
                .HasColumnType("datetime")
                .HasColumnName("reset_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.ApiRateLimits)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("api_rate_limits_ibfk_1");
        });

        modelBuilder.Entity<Bid>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("bids")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => new { e.ProjectId, e.Status }, "idx_bids_project_status");

            entity.HasIndex(e => new { e.UserId, e.Status }, "idx_bids_user_status");

            entity.HasIndex(e => e.ExternalBidId, "idx_external_bid_id");

            entity.HasIndex(e => e.IsAutoBid, "idx_is_auto_bid");

            entity.HasIndex(e => e.ProjectId, "idx_project_id");

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => e.SubmittedAt, "idx_submitted_at");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BidAmount)
                .HasPrecision(10, 2)
                .HasColumnName("bid_amount");
            entity.Property(e => e.ClientFeedback)
                .HasColumnType("text")
                .HasColumnName("client_feedback");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValueSql("'USD'")
                .HasColumnName("currency");
            entity.Property(e => e.DeliveryDays).HasColumnName("delivery_days");
            entity.Property(e => e.ExternalBidId)
                .HasMaxLength(100)
                .HasColumnName("external_bid_id");
            entity.Property(e => e.IsAiGenerated)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_ai_generated");
            entity.Property(e => e.IsAutoBid)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_auto_bid");
            entity.Property(e => e.IsSealed)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_sealed");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.Proposal)
                .HasColumnType("text")
                .HasColumnName("proposal");
            entity.Property(e => e.RespondedAt)
                .HasColumnType("datetime")
                .HasColumnName("responded_at");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Pending'")
                .HasColumnName("status");
            entity.Property(e => e.SubmittedAt)
                .HasColumnType("datetime")
                .HasColumnName("submitted_at");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Project).WithMany(p => p.Bids)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("bids_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.Bids)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("bids_ibfk_1");
        });

        modelBuilder.Entity<Biddraft>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("biddrafts")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => new { e.Status, e.CreatedAtUtc }, "IX_BidDrafts_Status_CreatedAt");

            entity.HasIndex(e => e.ProjectId, "UX_BidDrafts_ProjectId").IsUnique();

            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.CreatedAtUtc)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.LastError).HasMaxLength(2048);
            entity.Property(e => e.MilestonePercentage).HasDefaultValueSql("'100'");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("countries")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.DisplayOrder, "idx_display_order");

            entity.HasIndex(e => e.IsActive, "idx_is_active");

            entity.HasIndex(e => e.Name, "unique_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(3)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValueSql("'0'")
                .HasColumnName("display_order");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<EmailQueue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("email_queue")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.CreatedAt, "idx_created_at");

            entity.HasIndex(e => e.EmailType, "idx_email_type");

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Attempts)
                .HasDefaultValueSql("'0'")
                .HasColumnName("attempts");
            entity.Property(e => e.Body)
                .HasColumnType("text")
                .HasColumnName("body");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.EmailType)
                .HasMaxLength(50)
                .HasColumnName("email_type");
            entity.Property(e => e.ErrorMessage)
                .HasColumnType("text")
                .HasColumnName("error_message");
            entity.Property(e => e.LastAttemptAt)
                .HasColumnType("datetime")
                .HasColumnName("last_attempt_at");
            entity.Property(e => e.SentAt)
                .HasColumnType("datetime")
                .HasColumnName("sent_at");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'pending'")
                .HasColumnName("status");
            entity.Property(e => e.Subject)
                .HasMaxLength(500)
                .HasColumnName("subject");
            entity.Property(e => e.ToEmail)
                .HasMaxLength(255)
                .HasColumnName("to_email");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.EmailQueues)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("email_queue_ibfk_1");
        });

        modelBuilder.Entity<Freelancerauthtoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("freelancerauthtokens")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.AppUserId, "UX_FreelancerAuthTokens_AppUserId").IsUnique();

            entity.Property(e => e.AccessToken).HasMaxLength(2048);
            entity.Property(e => e.AppUserId)
                .HasMaxLength(128)
                .HasDefaultValueSql("'default'");
            entity.Property(e => e.CreatedAtUtc)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.ExpiresAtUtc).HasColumnType("datetime");
            entity.Property(e => e.RefreshToken).HasMaxLength(2048);
            entity.Property(e => e.UpdatedAtUtc)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
        });

        modelBuilder.Entity<Freelancerproject>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PRIMARY");

            entity
                .ToTable("freelancerprojects")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.LastSeenUtc, "IX_FreelancerProjects_LastSeenUtc");

            entity.Property(e => e.ProjectId).ValueGeneratedNever();
            entity.Property(e => e.BudgetMax).HasPrecision(18, 2);
            entity.Property(e => e.BudgetMin).HasPrecision(18, 2);
            entity.Property(e => e.CurrencyCode).HasMaxLength(16);
            entity.Property(e => e.LastSeenUtc)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.SeoUrl).HasMaxLength(1024);
            entity.Property(e => e.Title).HasMaxLength(512);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("notifications")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.CreatedAt, "idx_created_at");

            entity.HasIndex(e => e.IsRead, "idx_is_read");

            entity.HasIndex(e => e.NotificationType, "idx_notification_type");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsRead)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_read");
            entity.Property(e => e.Link)
                .HasMaxLength(500)
                .HasColumnName("link");
            entity.Property(e => e.Message)
                .HasColumnType("text")
                .HasColumnName("message");
            entity.Property(e => e.NotificationType)
                .HasMaxLength(50)
                .HasColumnName("notification_type");
            entity.Property(e => e.ReadAt)
                .HasColumnType("datetime")
                .HasColumnName("read_at");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("notifications_ibfk_1");
        });

        modelBuilder.Entity<PaymentTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("payment_transactions")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.CreatedAt, "idx_created_at");

            entity.HasIndex(e => e.PaymentStatus, "idx_payment_status");

            entity.HasIndex(e => e.TransactionType, "idx_transaction_type");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValueSql("'USD'")
                .HasColumnName("currency");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.GatewayResponse)
                .HasColumnType("text")
                .HasColumnName("gateway_response");
            entity.Property(e => e.Metadata)
                .HasColumnName("metadata")
                .UseCollation("utf8mb4_bin");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .HasColumnName("payment_method");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(50)
                .HasDefaultValueSql("'pending'")
                .HasColumnName("payment_status");
            entity.Property(e => e.TransactionId)
                .HasMaxLength(200)
                .HasColumnName("transaction_id");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(50)
                .HasColumnName("transaction_type");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.PaymentTransactions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("payment_transactions_ibfk_1");
        });

        modelBuilder.Entity<ProfessionalTitle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("professional_titles")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Category, "idx_category");

            entity.HasIndex(e => e.DisplayOrder, "idx_display_order");

            entity.HasIndex(e => e.IsActive, "idx_is_active");

            entity.HasIndex(e => e.Title, "unique_title").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("category");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder)
                .HasDefaultValueSql("'0'")
                .HasColumnName("display_order");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("projects")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.ExternalProjectId, "external_project_id").IsUnique();

            entity.HasIndex(e => e.ClientRating, "idx_client_rating");

            entity.HasIndex(e => e.MatchScore, "idx_match_score");

            entity.HasIndex(e => e.MatchesFilters, "idx_matches_filters");

            entity.HasIndex(e => e.PostedDate, "idx_posted_date");

            entity.HasIndex(e => new { e.Status, e.PostedDate }, "idx_projects_status_date");

            entity.HasIndex(e => e.Status, "idx_status");

            entity.HasIndex(e => new { e.Title, e.Description }, "idx_title_description").HasAnnotation("MySql:FullTextIndex", true);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AverageBid)
                .HasPrecision(10, 2)
                .HasColumnName("average_bid");
            entity.Property(e => e.BidCount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("bid_count");
            entity.Property(e => e.ClientCountry)
                .HasMaxLength(100)
                .HasColumnName("client_country");
            entity.Property(e => e.ClientName)
                .HasMaxLength(200)
                .HasColumnName("client_name");
            entity.Property(e => e.ClientRating)
                .HasPrecision(3, 2)
                .HasColumnName("client_rating");
            entity.Property(e => e.ClientReviewCount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("client_review_count");
            entity.Property(e => e.ClientTotalSpent)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("client_total_spent");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValueSql("'USD'")
                .HasColumnName("currency");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.ExternalProjectId)
                .HasMaxLength(100)
                .HasColumnName("external_project_id");
            entity.Property(e => e.IsClientPaymentVerified)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_client_payment_verified");
            entity.Property(e => e.MatchScore)
                .HasDefaultValueSql("'0'")
                .HasColumnName("match_score");
            entity.Property(e => e.MatchesFilters)
                .HasDefaultValueSql("'0'")
                .HasColumnName("matches_filters");
            entity.Property(e => e.MaxBudget)
                .HasPrecision(10, 2)
                .HasColumnName("max_budget");
            entity.Property(e => e.MinBudget)
                .HasPrecision(10, 2)
                .HasColumnName("min_budget");
            entity.Property(e => e.PostedDate)
                .HasColumnType("datetime")
                .HasColumnName("posted_date");
            entity.Property(e => e.ProjectType)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Fixed'")
                .HasColumnName("project_type");
            entity.Property(e => e.RequiredSkills)
                .HasColumnName("required_skills")
                .UseCollation("utf8mb4_bin");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Open'")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(500)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<SavedProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("saved_projects")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.ProjectId, "idx_project_id");

            entity.HasIndex(e => e.SavedAt, "idx_saved_at");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.HasIndex(e => new { e.UserId, e.ProjectId }, "unique_user_project").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Notes)
                .HasColumnType("text")
                .HasColumnName("notes");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");
            entity.Property(e => e.SavedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("saved_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Project).WithMany(p => p.SavedProjects)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("saved_projects_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.SavedProjects)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("saved_projects_ibfk_1");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("skills")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.IsEnabled, "idx_is_enabled");

            entity.HasIndex(e => e.Priority, "idx_priority");

            entity.HasIndex(e => e.SkillName, "idx_skill_name");

            entity.HasIndex(e => e.UserId, "idx_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.IsEnabled)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_enabled");
            entity.Property(e => e.Priority)
                .HasDefaultValueSql("'0'")
                .HasColumnName("priority");
            entity.Property(e => e.SkillName)
                .HasMaxLength(200)
                .HasColumnName("skill_name");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Skills)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("skills_ibfk_1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("users")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.HasIndex(e => e.CreatedAt, "idx_created_at");

            entity.HasIndex(e => e.FreelancerUsername, "idx_freelancer_username");

            entity.HasIndex(e => e.SubscriptionPlan, "idx_subscription_plan");

            entity.HasIndex(e => new { e.SubscriptionPlan, e.SubscriptionExpiryDate }, "idx_users_subscription");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AiCreditsRemaining)
                .HasDefaultValueSql("'0'")
                .HasColumnName("ai_credits_remaining");
            entity.Property(e => e.AutoBiddingEnabled)
                .HasDefaultValueSql("'0'")
                .HasColumnName("auto_bidding_enabled");
            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasColumnName("country");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.FreelancerApiKey)
                .HasMaxLength(500)
                .HasColumnName("freelancer_api_key");
            entity.Property(e => e.FreelancerOauthToken)
                .HasColumnType("text")
                .HasColumnName("freelancer_oauth_token");
            entity.Property(e => e.FreelancerUsername)
                .HasMaxLength(100)
                .HasColumnName("freelancer_username");
            entity.Property(e => e.HourlyRate)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("hourly_rate");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasColumnName("last_name");
            entity.Property(e => e.LastSyncDate)
                .HasColumnType("datetime")
                .HasColumnName("last_sync_date");
            entity.Property(e => e.MaxBidsPerDay)
                .HasDefaultValueSql("'50'")
                .HasColumnName("max_bids_per_day");
            entity.Property(e => e.MaxBidsPerHour)
                .HasDefaultValueSql("'10'")
                .HasColumnName("max_bids_per_hour");
            entity.Property(e => e.MinTimeBetweenBids)
                .HasDefaultValueSql("'30'")
                .HasColumnName("min_time_between_bids");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("phone_number");
            entity.Property(e => e.ProfessionalTitle)
                .HasMaxLength(200)
                .HasColumnName("professional_title");
            entity.Property(e => e.SubscriptionExpiryDate)
                .HasColumnType("datetime")
                .HasColumnName("subscription_expiry_date");
            entity.Property(e => e.SubscriptionPlan)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Free'")
                .HasColumnName("subscription_plan");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UseAiGeneratedBids)
                .HasDefaultValueSql("'0'")
                .HasColumnName("use_ai_generated_bids");
            entity.Property(e => e.UseSealedBids)
                .HasDefaultValueSql("'0'")
                .HasColumnName("use_sealed_bids");
            entity.Property(e => e.YearsOfExperience)
                .HasDefaultValueSql("'0'")
                .HasColumnName("years_of_experience");
        });

        modelBuilder.Entity<UserSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("user_settings")
                .UseCollation("utf8mb4_unicode_ci");

            entity.HasIndex(e => e.UserId, "idx_user_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActiveDays)
                .HasColumnName("active_days")
                .UseCollation("utf8mb4_bin");
            entity.Property(e => e.ActiveHoursEnd)
                .HasColumnType("time")
                .HasColumnName("active_hours_end");
            entity.Property(e => e.ActiveHoursStart)
                .HasColumnType("time")
                .HasColumnName("active_hours_start");
            entity.Property(e => e.AiModel)
                .HasMaxLength(50)
                .HasDefaultValueSql("'gpt-4'")
                .HasColumnName("ai_model");
            entity.Property(e => e.BidStatusUpdates)
                .HasDefaultValueSql("'1'")
                .HasColumnName("bid_status_updates");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomAiInstructions)
                .HasColumnType("text")
                .HasColumnName("custom_ai_instructions");
            entity.Property(e => e.EmailNotifications)
                .HasDefaultValueSql("'1'")
                .HasColumnName("email_notifications");
            entity.Property(e => e.ExcludedKeywords)
                .HasColumnType("text")
                .HasColumnName("excluded_keywords");
            entity.Property(e => e.ExperienceSummary)
                .HasColumnType("text")
                .HasColumnName("experience_summary");
            entity.Property(e => e.IncludedKeywords)
                .HasColumnType("text")
                .HasColumnName("included_keywords");
            entity.Property(e => e.MarketingEmails)
                .HasDefaultValueSql("'0'")
                .HasColumnName("marketing_emails");
            entity.Property(e => e.MaxBudget)
                .HasPrecision(10, 2)
                .HasColumnName("max_budget");
            entity.Property(e => e.MinBudget)
                .HasPrecision(10, 2)
                .HasColumnName("min_budget");
            entity.Property(e => e.MinClientRating)
                .HasPrecision(3, 2)
                .HasColumnName("min_client_rating");
            entity.Property(e => e.MinClientReviews).HasColumnName("min_client_reviews");
            entity.Property(e => e.NewProjectAlerts)
                .HasDefaultValueSql("'1'")
                .HasColumnName("new_project_alerts");
            entity.Property(e => e.OnlyPaymentVerified)
                .HasDefaultValueSql("'0'")
                .HasColumnName("only_payment_verified");
            entity.Property(e => e.PortfolioLinks)
                .HasColumnType("text")
                .HasColumnName("portfolio_links");
            entity.Property(e => e.PreferredCountries)
                .HasColumnType("text")
                .HasColumnName("preferred_countries");
            entity.Property(e => e.ProjectTypes)
                .HasColumnName("project_types")
                .UseCollation("utf8mb4_bin");
            entity.Property(e => e.ProposalTone)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Professional'")
                .HasColumnName("proposal_tone");
            entity.Property(e => e.RequiredSkills)
                .HasColumnType("text")
                .HasColumnName("required_skills");
            entity.Property(e => e.Timezone)
                .HasMaxLength(100)
                .HasDefaultValueSql("'UTC'")
                .HasColumnName("timezone");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WeeklyReports)
                .HasDefaultValueSql("'0'")
                .HasColumnName("weekly_reports");

            entity.HasOne(d => d.User).WithOne(p => p.UserSetting)
                .HasForeignKey<UserSetting>(d => d.UserId)
                .HasConstraintName("user_settings_ibfk_1");
        });

        modelBuilder.Entity<UserStatistic>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("user_statistics");

            entity.Property(e => e.BidsAccepted).HasColumnName("bids_accepted");
            entity.Property(e => e.BidsPending).HasColumnName("bids_pending");
            entity.Property(e => e.BidsRejected).HasColumnName("bids_rejected");
            entity.Property(e => e.Email)
                .HasMaxLength(1)
                .HasColumnName("email")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.FirstName)
                .HasMaxLength(1)
                .HasColumnName("first_name")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.LastName)
                .HasMaxLength(1)
                .HasColumnName("last_name")
                .UseCollation("utf8mb4_unicode_ci");
            entity.Property(e => e.TotalBids).HasColumnName("total_bids");
            entity.Property(e => e.TotalEarnings)
                .HasPrecision(32, 2)
                .HasColumnName("total_earnings");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WinRatePercentage)
                .HasPrecision(26, 2)
                .HasColumnName("win_rate_percentage");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

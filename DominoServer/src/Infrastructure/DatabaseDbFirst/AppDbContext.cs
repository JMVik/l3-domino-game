using Infrastructure.DatabaseDbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DatabaseDbFirst;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ban> Bans { get; set; }

    public virtual DbSet<Chat> Chats { get; set; }

    public virtual DbSet<Domino> Dominos { get; set; }

    public virtual DbSet<Friendship> Friendships { get; set; }

    public virtual DbSet<GameEntity> Games { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Move> Moves { get; set; }

    public virtual DbSet<Nationality> Nationalities { get; set; }

    public virtual DbSet<Piece> Pieces { get; set; }

    public virtual DbSet<Player> Players { get; set; }

    public virtual DbSet<Rank> Ranks { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Score> Scores { get; set; }

    public virtual DbSet<Tourney> Tourneys { get; set; }

    public virtual DbSet<Tourneysignup> Tourneysignups { get; set; }

    public virtual DbSet<UserEntity> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<Versioninfo> Versioninfos { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Ban>(entity =>
        {
            entity.HasKey(e => e.BanId).HasName("PRIMARY");

            entity.ToTable("Bans");

            entity.HasIndex(e => e.UserId, "FK_Bans_UserId");

            entity.Property(e => e.BanId).HasColumnName("ban_id");
            entity.Property(e => e.EndBan).HasColumnName("end_ban");
            entity.Property(e => e.StartBan).HasColumnName("start_ban");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Bans)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bans_UserId");
        });

        modelBuilder.Entity<Chat>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PRIMARY");

            entity.ToTable("Chat");

            entity.HasIndex(e => e.RecipientId, "FK_Chat_RecipientId");

            entity.HasIndex(e => e.UserId, "FK_Chat_UserId");

            entity.Property(e => e.MessageId).HasColumnName("message_id");
            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.MessageText)
                .HasMaxLength(255)
                .HasColumnName("message_text")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.MessageTime)
                .HasColumnType("datetime")
                .HasColumnName("message_time");
            entity.Property(e => e.MessageType)
                .HasMaxLength(255)
                .HasColumnName("message_type")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.RecipientId).HasColumnName("recipient_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Recipient).WithMany(p => p.ChatRecipients)
                .HasForeignKey(d => d.RecipientId)
                .HasConstraintName("FK_Chat_RecipientId");

            entity.HasOne(d => d.User).WithMany(p => p.ChatUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chat_UserId");
        });

        modelBuilder.Entity<Domino>(entity =>
        {
            entity.HasKey(e => e.DomId).HasName("PRIMARY");

            entity.ToTable("Dominos");

            entity.Property(e => e.DomId).HasColumnName("dom_id");
            entity.Property(e => e.DomType)
                .HasMaxLength(255)
                .HasColumnName("dom_type")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
        });

        modelBuilder.Entity<Friendship>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.FriendId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("Friendship");

            entity.HasIndex(e => e.FriendId, "FK_Friendship_FriendId");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.FriendId).HasColumnName("friend_id");
            entity.Property(e => e.DateEnd)
                .HasColumnType("datetime")
                .HasColumnName("date_end");
            entity.Property(e => e.DateStart)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("date_start");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");

            entity.HasOne(d => d.Friend).WithMany(p => p.FriendshipFriends)
                .HasForeignKey(d => d.FriendId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Friendship_FriendId");

            entity.HasOne(d => d.User).WithMany(p => p.FriendshipUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Friendship_UserId");
        });

        modelBuilder.Entity<GameEntity>(entity =>
        {
            entity.HasKey(e => e.GameId).HasName("PRIMARY");

            entity.ToTable("Games");

            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.GameMode)
                .HasMaxLength(255)
                .HasColumnName("game_mode")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Logins");

            entity.HasIndex(e => e.UserId, "FK_Logins_user_id_Users_user_id");

            entity.Property(e => e.DateLogin)
                .HasColumnType("datetime")
                .HasColumnName("date_login");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Logins_user_id_Users_user_id");
        });

        modelBuilder.Entity<Move>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Moves");

            entity.HasIndex(e => e.GameId, "FK_Moves_GameId");

            entity.HasIndex(e => e.PlayerId, "FK_Moves_player_id_Players_player_id");

            entity.Property(e => e.DomType)
                .HasMaxLength(255)
                .HasColumnName("dom_type")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.MoveTime)
                .HasColumnType("datetime")
                .HasColumnName("move_time");
            entity.Property(e => e.MoveType)
                .HasMaxLength(255)
                .HasColumnName("move_type")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.MoverId).HasColumnName("mover_id");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");

            entity.HasOne(d => d.Game).WithMany()
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Moves_GameId");
        });

        modelBuilder.Entity<Nationality>(entity =>
        {
            entity.HasKey(e => e.NationalityId).HasName("PRIMARY");

            entity.ToTable("Nationality");

            entity.Property(e => e.NationalityId).HasColumnName("nationality_id");
            entity.Property(e => e.Country)
                .HasMaxLength(255)
                .HasColumnName("country")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
        });

        modelBuilder.Entity<Piece>(entity =>
        {
            entity.HasKey(e => new { e.GameId, e.PlayerId, e.PieceId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity.ToTable("Pieces");

            entity.HasIndex(e => e.DomId, "FK_Pieces_DomId");

            entity.HasIndex(e => e.PlayerId, "FK_Pieces_PlayerId");

            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.PieceId).HasColumnName("piece_id");
            entity.Property(e => e.DomId).HasColumnName("dom_id");

            entity.HasOne(d => d.Dom).WithMany(p => p.Pieces)
                .HasForeignKey(d => d.DomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pieces_DomId");

            entity.HasOne(d => d.Game).WithMany(p => p.Pieces)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pieces_GameId");
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(e => new { e.GameId, e.PlayerId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("Players");

            entity.HasIndex(e => e.UserId, "FK_Players_UserId");

            entity.HasIndex(e => e.PlayerId, "IX_Players_player_id");

            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            entity.Property(e => e.Points).HasColumnName("points");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Game).WithMany(p => p.Players)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Players_GameId");

            entity.HasOne(d => d.User).WithMany(p => p.Players)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Players_UserId");
        });

        modelBuilder.Entity<Rank>(entity =>
        {
            entity.HasKey(e => e.RankId).HasName("PRIMARY");

            entity.ToTable("Ranks");

            entity.Property(e => e.RankId).HasColumnName("rank_id");
            entity.Property(e => e.MinPoints).HasColumnName("min_points");
            entity.Property(e => e.RankName)
                .HasMaxLength(255)
                .HasColumnName("rank_name")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.RepId).HasName("PRIMARY");

            entity.ToTable("Reports");

            entity.Property(e => e.RepId).HasColumnName("rep_id");
            entity.Property(e => e.CombinantId).HasColumnName("combinant_id");
            entity.Property(e => e.DateReport)
                .HasColumnType("datetime")
                .HasColumnName("date_report");
            entity.Property(e => e.OffenderId).HasColumnName("offender_id");
            entity.Property(e => e.Reason)
                .HasMaxLength(255)
                .HasColumnName("reason")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PRIMARY");

            entity.ToTable("Roles");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(255)
                .HasColumnName("role_name")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
        });

        modelBuilder.Entity<Score>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("Score");

            entity.HasIndex(e => e.RankId, "FK_Score_rank_id_Ranks_rank_id");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.PointsTotal).HasColumnName("points_total");
            entity.Property(e => e.RankId).HasColumnName("rank_id");

            entity.HasOne(d => d.Rank).WithMany(p => p.Scores)
                .HasForeignKey(d => d.RankId)
                .HasConstraintName("FK_Score_rank_id_Ranks_rank_id");

            entity.HasOne(d => d.User).WithOne(p => p.Score)
                .HasForeignKey<Score>(d => d.UserId)
                .HasConstraintName("FK_Score_user_id_Users_user_id");
        });

        modelBuilder.Entity<Tourney>(entity =>
        {
            entity.HasKey(e => e.TourneyId).HasName("PRIMARY");

            entity.ToTable("Tourneys");

            entity.Property(e => e.TourneyId).HasColumnName("tourney_id");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.OtherDetails)
                .HasMaxLength(255)
                .HasColumnName("other_details")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.StartDate)
                .HasColumnType("datetime")
                .HasColumnName("start_date");
            entity.Property(e => e.TourneyName)
                .HasMaxLength(255)
                .HasColumnName("tourney_name")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
        });

        modelBuilder.Entity<Tourneysignup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Tourneysignup");

            entity.HasIndex(e => e.TourneyId, "FK_TourneySignup_tourney_id_Tourneys_tourney_id");

            entity.HasIndex(e => e.UserId, "FK_TourneySignup_user_id_Users_user_id");

            entity.Property(e => e.TourneyId).HasColumnName("tourney_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Tourney).WithMany()
                .HasForeignKey(d => d.TourneyId)
                .HasConstraintName("FK_TourneySignup_tourney_id_Tourneys_tourney_id");

            entity.HasOne(d => d.User).WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_TourneySignup_user_id_Users_user_id");
        });

        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("Users");

            entity.HasIndex(e => e.NationalityId, "FK_Users_Nationality_Id_Nationality_Id");

            entity.HasIndex(e => e.Email, "IX_Users_email").IsUnique();

            entity.HasIndex(e => e.Login, "IX_Users_login").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Birthday).HasColumnName("birthday");
            entity.Property(e => e.DateDeletion)
                .HasColumnType("datetime")
                .HasColumnName("date_deletion");
            entity.Property(e => e.DateSignup)
                .HasColumnType("datetime")
                .HasColumnName("date_signup");
            entity.Property(e => e.Email)
                .HasColumnName("email")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.Login)
                .HasColumnName("login")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.NationalityId).HasColumnName("nationality_id");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
            entity.Property(e => e.UserAvatar)
                .HasMaxLength(255)
                .HasColumnName("user_avatar")
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");

            entity.HasOne(d => d.Nationality).WithMany(p => p.Users)
                .HasForeignKey(d => d.NationalityId)
                .HasConstraintName("FK_Users_Nationality_Id_Nationality_Id");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("User_role");

            entity.HasIndex(e => e.RoleId, "FK_User_role_role_id");

            entity.HasIndex(e => new { e.UserId, e.RoleId }, "UC_User_role").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleEnd)
                .HasColumnType("datetime")
                .HasColumnName("role_end");
            entity.Property(e => e.RoleIsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("role_is_active");
            entity.Property(e => e.RoleStart)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("role_start");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_role_role_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_role_user_id");
        });

        modelBuilder.Entity<Versioninfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Versioninfo");

            entity.HasIndex(e => e.Version, "UC_Version").IsUnique();

            entity.Property(e => e.AppliedOn).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(1024)
                .UseCollation("utf8mb3_general_ci")
                .HasCharSet("utf8mb3");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using FluentMigrator;

[Migration(2024030307)]
public class CreateBansTable : Migration
{
    public override void Up()
    {
        Create.Table("Bans")
            .WithColumn("ban_id").AsInt64().PrimaryKey().Identity()
            .WithColumn("start_ban").AsDate().Nullable()
            .WithColumn("end_ban").AsDate().Nullable()
            .WithColumn("user_id").AsInt64().NotNullable();

        Create.ForeignKey("FK_Bans_UserId").FromTable("Bans").ForeignColumn("user_id").ToTable("Users").PrimaryColumn("user_id");
    }

    public override void Down()
    {
        Delete.Table("Bans");
    }
}

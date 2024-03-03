using FluentMigrator;

[Migration(202203011203)]
public class CreateBansTable : Migration
{
    public override void Up()
    {
        Create.Table("Bans")
            .WithColumn("ban_id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("start_banActive").AsDate().Nullable()
            .WithColumn("end_banActive").AsDate().Nullable()
            .WithColumn("user_id").AsInt32().NotNullable();

        Create.ForeignKey("FK_Bans_UserId")
            .FromTable("Bans").ForeignColumn("user_id")
            .ToTable("Users").PrimaryColumn("user_id");
    }

    public override void Down()
    {
        Delete.Table("Bans");
    }
}

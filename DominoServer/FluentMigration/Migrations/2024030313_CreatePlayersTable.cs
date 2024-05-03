using FluentMigrator;

[Migration(2024030313)]
public class CreatePlayersTable : Migration
{
    public override void Up()
    {
        Create.Table("Players")
            .WithColumn("player_id").AsInt64().NotNullable().PrimaryKey()
            .WithColumn("game_id").AsInt64().NotNullable()
            .WithColumn("user_id").AsInt64().NotNullable()
            .WithColumn("end_time").AsDateTime().NotNullable()
            .WithColumn("status").AsInt32().NotNullable()
            .WithColumn("points").AsInt32().NotNullable();

        Create.ForeignKey("FK_Players_GameId").FromTable("Players").ForeignColumn("game_id").ToTable("Games").PrimaryColumn("game_id");
        Create.ForeignKey("FK_Players_UserId").FromTable("Players").ForeignColumn("user_id").ToTable("Users").PrimaryColumn("user_id");
    }

    public override void Down()
    {
        Delete.Table("Players");
    }
}

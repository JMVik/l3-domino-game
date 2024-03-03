using FluentMigrator;

[Migration(202203011202)]
public class CreatePlayersTable : Migration
{
    public override void Up()
    {
        Create.Table("Players")
            .WithColumn("game_id").AsInt32().NotNullable()
            .WithColumn("player_id").AsInt32().NotNullable()
            .WithColumn("user_id").AsInt32().NotNullable()
            .WithColumn("end_time").AsDateTime().NotNullable()
            .WithColumn("status").AsInt32().NotNullable()
            .WithColumn("points").AsInt32().NotNullable();

        Create.PrimaryKey("PK_Players").OnTable("Players").Columns("game_id", "player_id");

        Create.ForeignKey("FK_Players_GameId")
            .FromTable("Players").ForeignColumn("game_id")
            .ToTable("Games").PrimaryColumn("game_id");

        Create.ForeignKey("FK_Players_UserId")
            .FromTable("Players").ForeignColumn("user_id")
            .ToTable("Users").PrimaryColumn("user_id");
    }

    public override void Down()
    {
        Delete.Table("Players");
    }
}

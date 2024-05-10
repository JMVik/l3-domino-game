using FluentMigrator;

[Migration(2024030314)]
public class CreateMovesTable : Migration
{
    public override void Up()
    {
        Create.Table("Moves")
            .WithColumn("game_id").AsInt64().NotNullable()
            .WithColumn("mover_id").AsInt64().NotNullable()
            .WithColumn("player_id").AsInt64().NotNullable().ForeignKey("Players", "player_id")
            .WithColumn("dom_type").AsString().NotNullable()
            .WithColumn("move_time").AsDateTime().NotNullable()
            .WithColumn("move_type").AsString().Nullable();

        Create.ForeignKey("FK_Moves_GameId").FromTable("Moves").ForeignColumn("game_id").ToTable("Games").PrimaryColumn("game_id");
    }

    public override void Down()
    {
        Delete.Table("Moves");
    }
}

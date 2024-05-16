using FluentMigrator;

[Migration(2024030314)]
public class CreateMovesTable : Migration
{
    public override void Up()
    {
        Create.Table("Moves")
            .WithColumn("id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("row").AsInt16().NotNullable()
            .WithColumn("col").AsInt16().NotNullable()
            .WithColumn("orientation").AsString().NotNullable()
            .WithColumn("domino_id").AsInt32().NotNullable().ForeignKey("Domino", "id")
            .WithColumn("player_id").AsInt64().NotNullable().ForeignKey("Users", "id")
            .WithColumn("replay_id").AsInt64().NotNullable().ForeignKey("Replays", "id");
    }

    public override void Down()
    {
        Delete.Table("Moves");
    }
}

using FluentMigrator;

[Migration(2024030304)]
public class CreateGamesTable : Migration
{
    public override void Up()
    {
        Create.Table("Games")
            .WithColumn("id").AsInt64().NotNullable().PrimaryKey().Identity()
            .WithColumn("start_time").AsDateTime().NotNullable()
            .WithColumn("end_time").AsDateTime().NotNullable()
            .WithColumn("mode").AsInt32().NotNullable().ForeignKey("GameModes", "id")
            .WithColumn("bet").AsInt16().Nullable()
            .WithColumn("game_duration").AsInt16().NotNullable()
            .WithColumn("turn_duration").AsInt16().NotNullable()
            .WithColumn("replay").AsInt64().NotNullable().ForeignKey("Replays", "id");
    }

    public override void Down()
    {
        Delete.Table("Games");
    }
}

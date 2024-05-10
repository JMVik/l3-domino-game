using FluentMigrator;

[Migration(2024030304)]
public class CreateGamesTable : Migration
{
    public override void Up()
    {
        Create.Table("Games")
            .WithColumn("game_id").AsInt64().NotNullable().PrimaryKey().Identity()
            .WithColumn("start_time").AsDateTime().NotNullable()
            .WithColumn("game_mode").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Games");
    }
}

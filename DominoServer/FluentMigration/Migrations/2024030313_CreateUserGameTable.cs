using FluentMigrator;

[Migration(2024030313)]
public class CreateUserGameTable : Migration
{
    public override void Up()
    {
        Create.Table("UserGame")
            .WithColumn("user_id").AsInt64().NotNullable().PrimaryKey().ForeignKey("Users", "id")
            .WithColumn("game_id").AsInt64().NotNullable().PrimaryKey().ForeignKey("Games", "id")
            .WithColumn("score_update").AsInt16().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("UserGame");
    }
}

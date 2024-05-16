using FluentMigrator;

[Migration(2024030204)]
public class CreateGameModesTable : Migration
{
    public override void Up()
    {
        Create.Table("GameModes")
            .WithColumn("id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("name").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("GameModes");
    }
}

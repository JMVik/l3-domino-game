using FluentMigrator;

[Migration(2024030203)]
public class CreateReplaysTable : Migration
{
    public override void Up()
    {
        Create.Table("Replays")
            .WithColumn("id").AsInt64().NotNullable().PrimaryKey().Identity()
            .WithColumn("order").AsInt16().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Replays");
    }
}

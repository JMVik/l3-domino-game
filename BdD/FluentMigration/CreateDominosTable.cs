using FluentMigrator;

[Migration(202203011208)]
public class CreateDominosTable : Migration
{
    public override void Up()
    {
        Create.Table("Dominos")
            .WithColumn("dom_id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("dom_type").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Dominos");
    }
}

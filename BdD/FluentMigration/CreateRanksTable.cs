using FluentMigrator;

[Migration(202203011213)]
public class CreateRanksTable : Migration
{
    public override void Up()
    {
        Create.Table("Ranks")
            .WithColumn("rank_id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("rank_name").AsString().NotNullable()
            .WithColumn("min_points").AsInt32().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Ranks");
    }
}

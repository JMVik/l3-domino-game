using FluentMigrator;

[Migration(202203011210)]
public class CreateTourneysTable : Migration
{
    public override void Up()
    {
        Create.Table("Tourneys")
            .WithColumn("tourney_id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("tourney_name").AsString().NotNullable()
            .WithColumn("start_date").AsDateTime().NotNullable()
            .WithColumn("end_date").AsDateTime().NotNullable()
            .WithColumn("other_details").AsString().Nullable();
    }

    public override void Down()
    {
        Delete.Table("Tourneys");
    }
}

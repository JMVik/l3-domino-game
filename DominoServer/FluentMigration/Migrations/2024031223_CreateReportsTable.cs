using FluentMigrator;

[Migration(2024031223)]
public class CreateReportsTable : Migration
{
    public override void Up()
    {
        Create.Table("Reports")
            .WithColumn("rep_id").AsInt64().NotNullable().PrimaryKey().Identity()
            .WithColumn("combinant_id").AsInt64().NotNullable()
            .WithColumn("offender_id").AsInt64().NotNullable()
            .WithColumn("date_report").AsDateTime().NotNullable()
            .WithColumn("reason").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Reports");
    }
}

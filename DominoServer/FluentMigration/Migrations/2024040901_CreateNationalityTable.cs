using FluentMigrator;

[Migration(2024040901)]
public class CreateNationalityTable : Migration
{
    public override void Uo()
    {
        Create.Table("Nationality")
            .WithColumn("nationality_id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("country").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Nationality");
    }
}





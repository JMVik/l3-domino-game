using FluentMigrator;

[Migration(2024040201)]
public class AddColumnToUsersTable : Migration
{
    public override void Up()
    {
        Alter.Table("Users")
            .AddColumn("Nationality").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Column("Nationality").FromTable("Users");
    }
}

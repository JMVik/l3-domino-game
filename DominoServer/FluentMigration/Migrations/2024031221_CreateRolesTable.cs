using FluentMigrator;

[Migration(2024031221)]
public class CreateRolesTable : Migration
{
    public override void Up()
    {
        Create.Table("Roles")
            .WithColumn("role_id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("role_name").AsString(255).NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Roles");
    }
}

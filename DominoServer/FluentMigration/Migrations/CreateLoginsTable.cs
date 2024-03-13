using FluentMigrator;

[Migration(2024030308)]
public class CreateLoginsTable : Migration
{
    public override void Up()
    {
        Create.Table("Logins")
            .WithColumn("user_id").AsInt32().NotNullable().ForeignKey("Users", "user_id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("date_login").AsDateTime().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Logins");
    }
}

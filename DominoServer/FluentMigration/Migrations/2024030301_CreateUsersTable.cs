using FluentMigrator;

[Migration(2024030301)]
public class CreateUsersTable : Migration
{
    public override void Up()
    {
        Create.Table("Users")
            .WithColumn("user_id").AsInt64().NotNullable().PrimaryKey().Identity()
            .WithColumn("login").AsString().NotNullable().Unique()
            .WithColumn("password").AsString().NotNullable()
            .WithColumn("email").AsString().NotNullable().Unique()
            .WithColumn("date_signup").AsDateTime().NotNullable()
            .WithColumn("user_avatar").AsString().Nullable()
            .WithColumn("birthday").AsDate().NotNullable()
            .WithColumn("date_deletion").AsDateTime().Nullable();
    }

    public override void Down()
    {
        Delete.Table("Users");
    }
}

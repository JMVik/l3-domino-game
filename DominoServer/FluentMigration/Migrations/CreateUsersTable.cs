using FluentMigrator;

[Migration(2024030301)]
public class CreateUsersTable : Migration
{
    public override void Up()
    {
        Create.Table("Users")
            .WithColumn("user_id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("login").AsString().NotNullable().Unique()
            .WithColumn("password").AsString().NotNullable().Unique()
            .WithColumn("email").AsString().NotNullable().Unique()
            .WithColumn("date_inscription").AsDateTime().NotNullable()
            .WithColumn("user_avatar").AsString().Nullable()
            .WithColumn("date_nais").AsDate().NotNullable()
            .WithColumn("date_deletion").AsDateTime().Nullable();

        //Create.Index("IX_Users_Login").OnTable("Users").OnColumn("login").Unique();
        //Create.Index("IX_Users_Password").OnTable("Users").OnColumn("password").Unique();
        //Create.Index("IX_Users_Email").OnTable("Users").OnColumn("email").Unique();
    }

    public override void Down()
    {
        Delete.Table("Users");
    }
}

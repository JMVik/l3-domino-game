using FluentMigrator;

namespace FluentMigration.Migrations;

[Migration(2024051301)]
public class CreateFriendRequestTable : Migration
{
    public override void Up()
    {
        Create.Table("FriendRequests")
            .WithColumn("user_id_applicant").AsInt64().PrimaryKey().ForeignKey("Users", "user_id")
            .WithColumn("user_id_asked").AsInt64().PrimaryKey().ForeignKey("Users", "user_id");
    }

    public override void Down()
    {
        Delete.Table("FriendRequests");
    }
}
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

[Migration(2024051302)]
public class ChangeFriendshipTable : Migration
{
    public override void Up()
    {
        if (Schema.Table("Friendship").Column("is_active").Exists())
        {
            Delete.Column("is_active").FromTable("Friendship");
        }

        if (Schema.Table("Friendship").Column("date_end").Exists())
        {
            Delete.Column("date_end").FromTable("Friendship");
        }
    }

    public override void Down()
    {
        
    }
}
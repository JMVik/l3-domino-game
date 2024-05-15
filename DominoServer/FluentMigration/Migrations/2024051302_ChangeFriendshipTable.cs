using FluentMigrator;

namespace FluentMigration.Migrations;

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
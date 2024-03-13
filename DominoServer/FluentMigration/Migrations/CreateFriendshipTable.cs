using FluentMigrator;

[Migration(2024031212)]
public class CreateFriendshipTable : Migration
{
    public override void Up()
    {
        Create.Table("Friendship")
            .WithColumn("user_id").AsInt32().NotNullable().PrimaryKey()
            .WithColumn("friend_id").AsInt32().NotNullable().PrimaryKey()
            .WithColumn("date_start").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
            .WithColumn("date_end").AsDateTime().Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true);

        Create.ForeignKey("FK_Friendship_UserId")
            .FromTable("Friendship").ForeignColumn("user_id")
            .ToTable("Users").PrimaryColumn("user_id");

        Create.ForeignKey("FK_Friendship_FriendId")
            .FromTable("Friendship").ForeignColumn("friend_id")
            .ToTable("Users").PrimaryColumn("user_id");
    }

    public override void Down()
    {
        Delete.Table("Friendship");
    }
}

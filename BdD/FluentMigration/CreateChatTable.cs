using FluentMigrator;

[Migration(202203011201)]
public class CreateChatTable : Migration
{
    public override void Up()
    {
        Create.Table("Chat")
            .WithColumn("message_id").AsInt32().NotNullable().PrimaryKey().Identity()
            .WithColumn("game_id").AsInt32().NotNullable()
            .WithColumn("user_id").AsInt32().NotNullable()
            .WithColumn("message_text").AsString().NotNullable()
            .WithColumn("message_time").AsDateTime().NotNullable()
            .WithColumn("message_type").AsString(255).NotNullable()
            .WithColumn("recipient_id").AsInt32().Nullable();

        Create.ForeignKey("FK_Chat_UserId")
            .FromTable("Chat").ForeignColumn("user_id")
            .ToTable("Users").PrimaryColumn("user_id");

        Create.ForeignKey("FK_Chat_RecipientId")
            .FromTable("Chat").ForeignColumn("recipient_id")
            .ToTable("Users").PrimaryColumn("user_id");
    }

    public override void Down()
    {
        Delete.Table("Chat");
    }
}

using FluentMigrator;

[Migration(20240303010)]
public class CreateSpectatorsTable : Migration
{
    public override void Up()
    {
        Create.Table("Spectators")
            .WithColumn("game_id").AsInt32().NotNullable().ForeignKey("Games", "game_id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("spect_id").AsInt32().NotNullable()
            .WithColumn("user_id").AsInt32().NotNullable().ForeignKey("Users", "user_id").OnDelete(System.Data.Rule.Cascade);
    }

    public override void Down()
    {
        Delete.Table("Spectators");
    }
}

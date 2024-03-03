using FluentMigrator;

[Migration(202203011214)]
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

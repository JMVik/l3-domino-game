using FluentMigrator;

[Migration(2024030309)]
public class CreateTourneySignup : Migration
{
    public override void Up()
    {
        Create.Table("TourneySignup")
            .WithColumn("tourney_id").AsInt32().NotNullable().ForeignKey("Tourneys", "tourney_id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("user_id").AsInt64().NotNullable().ForeignKey("Users", "user_id").OnDelete(System.Data.Rule.Cascade);
    }

    public override void Down()
    {
        Delete.Table("TourneySignup");
    }
}

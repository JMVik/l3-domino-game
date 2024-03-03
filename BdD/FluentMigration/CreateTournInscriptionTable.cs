using FluentMigrator;

[Migration(202203011207)]
public class CreateTournInscriptionTable : Migration
{
    public override void Up()
    {
        Create.Table("Tourn_inscription")
            .WithColumn("tourney_id").AsInt32().NotNullable().ForeignKey("Tourneys", "tourney_id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("user_id").AsInt32().NotNullable().ForeignKey("Users", "user_id").OnDelete(System.Data.Rule.Cascade);
    }

    public override void Down()
    {
        Delete.Table("Tourn_inscription");
    }
}

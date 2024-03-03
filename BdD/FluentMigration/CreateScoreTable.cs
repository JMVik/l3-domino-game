using FluentMigrator;

[Migration(202203011206)]
public class CreateScoreTable : Migration
{
    public override void Up()
    {
        Create.Table("Score")
            .WithColumn("user_id").AsInt32().NotNullable().PrimaryKey().ForeignKey("Users", "user_id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("points_total").AsInt32().NotNullable()
            .WithColumn("rank_id").AsInt32().NotNullable().ForeignKey("Ranks", "rank_id").OnDelete(System.Data.Rule.Cascade);
    }

    public override void Down()
    {
        Delete.Table("Score");
    }
}

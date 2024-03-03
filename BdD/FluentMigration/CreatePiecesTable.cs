using FluentMigrator;

[Migration(202203011204)]
public class CreatePiecesTable : Migration
{
    public override void Up()
    {
        Create.Table("Pieces")
            .WithColumn("game_id").AsInt32().NotNullable()
            .WithColumn("player_id").AsInt32().NotNullable()
            .WithColumn("piece_id").AsInt32().NotNullable()
            .WithColumn("dom_id").AsInt32().NotNullable();

        Create.PrimaryKey("PK_Pieces").OnTable("Pieces").Columns("game_id", "player_id", "piece_id");

        Create.ForeignKey("FK_Pieces_GameId")
            .FromTable("Pieces").ForeignColumn("game_id")
            .ToTable("Games").PrimaryColumn("game_id");

        Create.ForeignKey("FK_Pieces_PlayerId")
            .FromTable("Pieces").ForeignColumn("player_id")
            .ToTable("Players").PrimaryColumn("player_id");

        Create.ForeignKey("FK_Pieces_DomId")
            .FromTable("Pieces").ForeignColumn("dom_id")
            .ToTable("Dominos").PrimaryColumn("dom_id");
    }

    public override void Down()
    {
        Delete.Table("Pieces");
    }
}

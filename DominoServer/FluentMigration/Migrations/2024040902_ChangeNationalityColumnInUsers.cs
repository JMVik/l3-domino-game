using FluentMigrator;

[Migration(2024040902)]
public class ChangeNationalityColumnInUsersTable : Migration
{
    public override void Up()
    {
        Rename.Column("Nationality").OnTable("Users").To("nationality_id");
        Alter.Column("nationality_id").OnTable("Users").AsInt32().Nullable();

        Create.ForeignKey("FK_Users_Nationality_Id_Nationality_Id")
            .FromTable("Users").ForeignColumn("nationality_id")
            .ToTable("Nationality").PrimaryColumn("nationality_id");
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_Users_Nationality_Id_Nationality_Id");

        Alter.Column("nationality_Id").OnTable("Users").AsString().Nullable();
        Rename.Column("nationality_Id").OnTable("Users").To("Nationality");
    }
}
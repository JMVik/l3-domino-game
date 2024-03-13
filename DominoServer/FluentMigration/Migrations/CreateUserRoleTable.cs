using FluentMigrator;

[Migration(2024031222)]
public class CreateUserRoleTable : Migration
{
    public override void Up()
    {
        Create.Table("User_role")
            .WithColumn("user_id").AsInt32().NotNullable()
            .WithColumn("role_id").AsInt32().NotNullable()
            .WithColumn("role_start").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
            .WithColumn("role_end").AsDateTime().Nullable()
            .WithColumn("role_is_active").AsBoolean().NotNullable().WithDefaultValue(true);

        Create.PrimaryKey("PK_User_role").OnTable("User_role").Columns("user_id", "role_id");
        Create.UniqueConstraint("UC_User_role").OnTable("User_role").Columns("user_id", "role_id");

        Create.ForeignKey("FK_User_role_user_id")
            .FromTable("User_role").ForeignColumn("user_id")
            .ToTable("Users").PrimaryColumn("user_id");

        Create.ForeignKey("FK_User_role_role_id")
            .FromTable("User_role").ForeignColumn("role_id")
            .ToTable("Roles").PrimaryColumn("role_id");
    }

    public override void Down()
    {
        Delete.Table("User_role");
    }
}

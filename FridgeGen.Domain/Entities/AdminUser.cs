namespace FridgeGen.Domain.Entities;

[Flags]
public enum AdminPermission
{
    None = 0,
    PublishRecipes = 1,
    EditContent = 2,
    ModerateProfiles = 4,
    ManageAdmins = 8,
    FullAccess = PublishRecipes | EditContent | ModerateProfiles | ManageAdmins
}

public class AdminUser
{
    public Guid Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public AdminPermission Permissions { get; set; }
    public DateTime CreatedAt { get; set; }
}

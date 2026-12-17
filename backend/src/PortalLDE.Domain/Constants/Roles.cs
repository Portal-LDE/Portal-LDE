namespace PortalLDE.Domain.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Student = "Aluno";
    public const string Teacher = "Professor";
    
    public static readonly string[] AllRoles = { Admin, Student, Teacher };
}
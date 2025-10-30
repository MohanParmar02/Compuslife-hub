namespace CampusLifeHub.Models.Extensions;

public static class StudentExtensions
{
    public static string GetFullName(this Student student)
    {
        if (!string.IsNullOrEmpty(student.MiddleName))
        {
            return $"{student.FirstName} {student.MiddleName} {student.LastName}";
        }
        return $"{student.FirstName} {student.LastName}";
    }
}
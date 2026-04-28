using System;
using System.Text;

public class CitizenProfile
{
    public string FullName { get; set; }
    public string IDNumber { get; set; }
    public int Age { get; set; }
    public string CitizenshipStatus { get; set; }
    public string ValidationMessage { get; set; }

    public CitizenProfile(string name, string id, string status)
    {
        FullName = name;
        IDNumber = id;
        CitizenshipStatus = status;

        Age = CalculateAge(IDNumber);
        ValidationMessage = ValidateID();
    }

    private int CalculateAge(string id)
    {
        if (id.Length < 6)
            return 0;

        string dob = id.Substring(0, 6);

        int year = int.Parse(dob.Substring(0, 2));
        int month = int.Parse(dob.Substring(2, 2));
        int day = int.Parse(dob.Substring(4, 2));

        int currentYear = DateTime.Now.Year % 100;
        int fullYear = (year <= currentYear) ? 2000 + year : 1900 + year;

        DateTime birthDate = new DateTime(fullYear, month, day);

        int age = DateTime.Now.Year - birthDate.Year;

        if (DateTime.Now < birthDate.AddYears(age))
            age--;

        return age;
    }

    public string ValidateID()
    {
        if (string.IsNullOrWhiteSpace(IDNumber))
            return "Invalid: ID cannot be empty";

        if (IDNumber.Length != 13)
            return "Invalid: ID must be exactly 13 digits";

        if (!long.TryParse(IDNumber, out _))
            return "Invalid: ID must contain only numbers";

        if (Age <= 0 || Age > 120)
            return "Invalid: Age calculation failed";

        return "Valid ID Number ✔";
    }

    public string GenerateProfile()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("=== CITIZEN PROFILE ===");
        sb.AppendLine("Full Name: " + FullName);
        sb.AppendLine("ID Number: " + IDNumber);
        sb.AppendLine("Age: " + Age);
        sb.AppendLine("Citizenship Status: " + CitizenshipStatus);
        sb.AppendLine("Validation: " + ValidationMessage);
        sb.AppendLine("Processed On: " + DateTime.Now);

        return sb.ToString();
    }
}
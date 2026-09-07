namespace OpsPilotNext.Domain.Companies;

public static class CompanyErrors
{
    public const string NameRequired = "Company name is required.";

    public const string NameTooLong =
        "Company name cannot exceed 200 characters.";

    public const string InvalidEmail =
        "Company email address is invalid.";
}
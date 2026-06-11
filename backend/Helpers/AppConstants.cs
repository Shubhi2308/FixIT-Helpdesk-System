namespace FixIt.Api.Helpers;

public static class AppRoles
{
    public const string Employee = "Employee";
    public const string Agent = "Agent";
    public const string Supervisor = "Supervisor";

    public static readonly string[] All = [Employee, Agent, Supervisor];
}

public static class AppPolicies
{
    public const string EmployeePolicy = "EmployeePolicy";
    public const string AgentPolicy = "AgentPolicy";
    public const string SupervisorPolicy = "SupervisorPolicy";
}

public static class AppUsers
{
    public const string SystemEmail = "system@fixit.internal";
}

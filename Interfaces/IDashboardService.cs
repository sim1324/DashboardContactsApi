namespace DashboardContactsApi.Interfaces;

public interface IDashboardService
{
   Task<int> GetActiveUserCount();
   Task<int> GetOrganizationCount();
    
}
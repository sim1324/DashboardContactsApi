namespace DashboardContactsApi.Interfaces;

public interface IDashboardRepository
{
   Task<int> GetActiveUserCountBySql();
   Task<int> GetOrganizationCountBySql();
   Task<int> GetActiveUserCountByFunction();
   Task<int> GetOrganizationCountByFunction();
}
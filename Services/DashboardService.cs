using DashboardContactsApi.Interfaces;

namespace DashboardContactsApi.Services;

public class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository=dashboardRepository;
    public async Task<int> GetActiveUserCount()
    {
        return await _dashboardRepository.GetActiveUserCountBySql();
    }

    public async Task<int> GetOrganizationCount()
    {
        return await _dashboardRepository.GetOrganizationCountBySql();
    }

}
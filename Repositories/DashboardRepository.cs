using DashboardContactsApi.Interfaces;
using Npgsql;

namespace DashboardContactsApi.Repositories;

public class DashboardRepository([FromKeyedServices("Dashboard")]NpgsqlDataSource dataSource, ILogger<DashboardRepository> logger) : IDashboardRepository
{
    private readonly NpgsqlDataSource _dataSource = dataSource;    // NpgsqlDataSource, connection manager/pool, contains the connection string config 

    private readonly ILogger<DashboardRepository> _logger = logger;

    /// <summary>
    /// Get values using raw sql 
    /// </summary>
    /// <returns></returns>

    public async Task<int> GetActiveUserCountBySql()
    {
        try{
            await using var connection = await _dataSource.OpenConnectionAsync();   //asking for an OPENED connection from the Data Source

            await using var command=connection.CreateCommand();

            command.CommandText="""
            SELECT COUNT(*) FROM public."Contacts" 
            WHERE "IsOrganization"=FALSE
            AND "IsDeleted"=FALSE
            AND "IsArchived"=FALSE
            AND "IsLead"=FALSE
            AND "IsBlocked"=FALSE
            AND "IsSystem"=FALSE
            """;

            var count = await command.ExecuteScalarAsync(); 

            return Convert.ToInt32(count);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while fetching active user count");
                throw;
            }
    }

    public async Task<int> GetOrganizationCountBySql()
    {
        try{
            await using var connection = await _dataSource.OpenConnectionAsync();

            await using var command=connection.CreateCommand();

            command.CommandText="""
            SELECT COUNT(*) FROM public."Contacts" 
            WHERE "IsOrganization"=TRUE
            AND "IsDeleted"=FALSE
            AND "IsArchived"=FALSE
            """;

            var count = await command.ExecuteScalarAsync(); 

            return Convert.ToInt32(count);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error while fetching organization count");
            throw;
        }

    }

    /// <summary>
    /// Get values using sql functions
    /// </summary>
    /// <returns></returns>

    public async Task<int> GetActiveUserCountByFunction()
    {
        try{
            await using var connection = await _dataSource.OpenConnectionAsync();

            await using var command=connection.CreateCommand();

            command.CommandText="""
            SELECT public.func_get_active_user_count()
            """;

            var count = await command.ExecuteScalarAsync(); 

            return Convert.ToInt32(count);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error while fetching active user count");
            throw;
        }
    }

    public async Task<int> GetOrganizationCountByFunction()
    {
        try{
            await using var connection = await _dataSource.OpenConnectionAsync();

            await using var command=connection.CreateCommand();

            command.CommandText="""
            SELECT public.func_get_organization_count()
            """;

            var count = await command.ExecuteScalarAsync(); 

            return Convert.ToInt32(count);
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error while fetching organization count");
            throw;
        }

    }

}
using System.Text.Json;
using CloudPBX.Application.DTOs;
using CloudPBX.Application.Interfaces;
using CloudPBX.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace CloudPBX.CrmIntegration.Services;

public class CrmService : ICrmService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<CrmService> _logger;
    private readonly List<CrmIntegrationDto> _integrations = new(); // In production: use DB

    public CrmService(IHttpClientFactory httpClientFactory, ILogger<CrmService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<CrmLookupResult> LookupContactAsync(CrmLookupRequest request, CancellationToken ct = default)
    {
        var integrations = await GetIntegrationsAsync(request.TenantId, ct);

        foreach (var integration in integrations.Where(i => i.IsActive))
        {
            try
            {
                var contact = await LookupInProviderAsync(integration, request.PhoneNumber, ct);
                if (contact is not null)
                {
                    _logger.LogInformation("CRM contact found for {Phone} in {Provider}", request.PhoneNumber, integration.Provider);
                    return new CrmLookupResult(true, contact, integration.Provider);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CRM lookup failed for provider {Provider}", integration.Provider);
            }
        }

        return new CrmLookupResult(false, null, null);
    }

    public async Task LogCallAsync(Guid tenantId, CrmCallLogRequest request, CancellationToken ct = default)
    {
        var integrations = await GetIntegrationsAsync(tenantId, ct);

        foreach (var integration in integrations.Where(i => i.IsActive))
        {
            try
            {
                await LogCallInProviderAsync(integration, request, ct);
                _logger.LogInformation("Call {CallId} logged in {Provider}", request.CallId, integration.Provider);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log call in {Provider}", integration.Provider);
            }
        }
    }

    public Task<IEnumerable<CrmIntegrationDto>> GetIntegrationsAsync(Guid tenantId, CancellationToken ct = default)
    {
        var result = _integrations.Where(i => i.TenantId == tenantId);
        return Task.FromResult(result);
    }

    public Task<CrmIntegrationDto> CreateIntegrationAsync(Guid tenantId, CreateCrmIntegrationRequest request, CancellationToken ct = default)
    {
        var integration = new CrmIntegrationDto(
            Guid.NewGuid(), tenantId, request.Provider,
            request.InstanceUrl, true, null, DateTime.UtcNow
        );
        _integrations.Add(integration);
        _logger.LogInformation("CRM integration created for tenant {TenantId}: {Provider}", tenantId, request.Provider);
        return Task.FromResult(integration);
    }

    public Task DeleteIntegrationAsync(Guid id, CancellationToken ct = default)
    {
        var integration = _integrations.FirstOrDefault(i => i.Id == id);
        if (integration is not null)
            _integrations.Remove(integration);
        return Task.CompletedTask;
    }

    public async Task<bool> TestConnectionAsync(Guid integrationId, CancellationToken ct = default)
    {
        var integration = _integrations.FirstOrDefault(i => i.Id == integrationId);
        if (integration is null) return false;

        try
        {
            var client = _httpClientFactory.CreateClient("crm");
            var response = await client.GetAsync(integration.InstanceUrl + "/api/health", ct);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private async Task<CrmContactDto?> LookupInProviderAsync(CrmIntegrationDto integration, string phone, CancellationToken ct)
    {
        return integration.Provider switch
        {
            CrmProvider.HubSpot => await LookupHubSpotAsync(integration, phone, ct),
            CrmProvider.Salesforce => await LookupSalesforceAsync(integration, phone, ct),
            CrmProvider.ZohoCrm => await LookupZohoAsync(integration, phone, ct),
            _ => null
        };
    }

    private async Task<CrmContactDto?> LookupHubSpotAsync(CrmIntegrationDto integration, string phone, CancellationToken ct)
    {
        // In production: call HubSpot Contacts API
        // GET https://api.hubapi.com/crm/v3/objects/contacts/search
        await Task.Delay(10, ct);
        return null; // Placeholder
    }

    private async Task<CrmContactDto?> LookupSalesforceAsync(CrmIntegrationDto integration, string phone, CancellationToken ct)
    {
        // In production: call Salesforce REST API
        // GET /services/data/v57.0/query?q=SELECT+Id,Name+FROM+Contact+WHERE+Phone='{phone}'
        await Task.Delay(10, ct);
        return null; // Placeholder
    }

    private async Task<CrmContactDto?> LookupZohoAsync(CrmIntegrationDto integration, string phone, CancellationToken ct)
    {
        // In production: call Zoho CRM API
        await Task.Delay(10, ct);
        return null; // Placeholder
    }

    private async Task LogCallInProviderAsync(CrmIntegrationDto integration, CrmCallLogRequest request, CancellationToken ct)
    {
        // In production: create call activity/note in CRM
        await Task.Delay(10, ct);
    }
}

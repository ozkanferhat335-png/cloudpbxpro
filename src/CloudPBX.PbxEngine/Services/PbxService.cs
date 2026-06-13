using CloudPBX.Application.DTOs;
using CloudPBX.Domain.Entities;
using CloudPBX.Domain.Enums;
using CloudPBX.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace CloudPBX.PbxEngine.Services;

/// <summary>
/// High-level PBX service for managing IVR menus, ring groups, queues, and DIDs.
/// </summary>
public class PbxService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<PbxService> _logger;

    public PbxService(IUnitOfWork uow, ILogger<PbxService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    // ─── IVR Menu ────────────────────────────────────────────────────────────

    public async Task<IvrMenuDto> GetIvrMenuAsync(Guid id, CancellationToken ct = default)
    {
        var menu = await _uow.IvrMenus.GetWithOptionsAsync(id, ct)
            ?? throw new KeyNotFoundException($"IVR menu {id} not found.");
        return MapIvrToDto(menu);
    }

    public async Task<IEnumerable<IvrMenuDto>> GetIvrMenusByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        var menus = await _uow.IvrMenus.GetByTenantAsync(tenantId, ct);
        return menus.Select(m => MapIvrToDto(m));
    }

    public async Task<IvrMenuDto> CreateIvrMenuAsync(Guid tenantId, CreateIvrMenuRequest request, CancellationToken ct = default)
    {
        var menu = IvrMenu.Create(tenantId, request.Name, request.Description);
        menu.Update(request.Name, request.Description, request.Timeout, request.MaxRetries);
        if (request.UseTts)
            menu.SetAudio(null, request.WelcomeText, true, request.TtsVoice);

        await _uow.IvrMenus.AddAsync(menu, ct);
        await _uow.SaveChangesAsync(ct);
        return MapIvrToDto(menu);
    }

    public async Task<IvrMenuDto> UpdateIvrMenuAsync(Guid id, UpdateIvrMenuRequest request, CancellationToken ct = default)
    {
        var menu = await _uow.IvrMenus.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"IVR menu {id} not found.");
        menu.Update(request.Name, request.Description, request.Timeout, request.MaxRetries);
        _uow.IvrMenus.Update(menu);
        await _uow.SaveChangesAsync(ct);
        return MapIvrToDto(menu);
    }

    public async Task AddIvrOptionAsync(Guid menuId, AddIvrOptionRequest request, CancellationToken ct = default)
    {
        var menu = await _uow.IvrMenus.GetByIdAsync(menuId, ct)
            ?? throw new KeyNotFoundException($"IVR menu {menuId} not found.");

        var option = IvrOption.Create(menu.TenantId, menuId, request.Digit,
            request.DestinationType, request.DestinationId, request.Description);
        await _uow.IvrMenus.AddAsync(option as IvrMenu ?? throw new InvalidOperationException(), ct);
        // Note: In production, use a dedicated IvrOption repository
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteIvrMenuAsync(Guid id, CancellationToken ct = default)
    {
        var menu = await _uow.IvrMenus.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"IVR menu {id} not found.");
        menu.SoftDelete();
        _uow.IvrMenus.Update(menu);
        await _uow.SaveChangesAsync(ct);
    }

    // ─── Ring Group ──────────────────────────────────────────────────────────

    public async Task<RingGroupDto> GetRingGroupAsync(Guid id, CancellationToken ct = default)
    {
        var group = await _uow.RingGroups.GetWithMembersAsync(id, ct)
            ?? throw new KeyNotFoundException($"Ring group {id} not found.");
        return MapRingGroupToDto(group);
    }

    public async Task<IEnumerable<RingGroupDto>> GetRingGroupsByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        var groups = await _uow.RingGroups.GetByTenantAsync(tenantId, ct);
        return groups.Select(g => MapRingGroupToDto(g));
    }

    public async Task<RingGroupDto> CreateRingGroupAsync(Guid tenantId, CreateRingGroupRequest request, CancellationToken ct = default)
    {
        if (await _uow.RingGroups.AnyAsync(g => g.TenantId == tenantId && g.Extension == request.Extension, ct))
            throw new InvalidOperationException($"Extension {request.Extension} already used by another ring group.");

        var group = RingGroup.Create(tenantId, request.Name, request.Extension, request.Strategy);
        group.Update(request.Name, request.Description, request.Strategy, request.Timeout);
        await _uow.RingGroups.AddAsync(group, ct);
        await _uow.SaveChangesAsync(ct);
        return MapRingGroupToDto(group);
    }

    public async Task<RingGroupDto> UpdateRingGroupAsync(Guid id, UpdateRingGroupRequest request, CancellationToken ct = default)
    {
        var group = await _uow.RingGroups.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Ring group {id} not found.");
        group.Update(request.Name, request.Description, request.Strategy, request.Timeout);
        _uow.RingGroups.Update(group);
        await _uow.SaveChangesAsync(ct);
        return MapRingGroupToDto(group);
    }

    public async Task AddRingGroupMemberAsync(Guid ringGroupId, AddRingGroupMemberRequest request, CancellationToken ct = default)
    {
        var group = await _uow.RingGroups.GetByIdAsync(ringGroupId, ct)
            ?? throw new KeyNotFoundException($"Ring group {ringGroupId} not found.");
        var member = RingGroupMember.Create(group.TenantId, ringGroupId, request.ExtensionId, request.SortOrder);
        await _uow.RingGroups.AddAsync(group, ct); // In production: use dedicated member repo
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteRingGroupAsync(Guid id, CancellationToken ct = default)
    {
        var group = await _uow.RingGroups.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Ring group {id} not found.");
        group.SoftDelete();
        _uow.RingGroups.Update(group);
        await _uow.SaveChangesAsync(ct);
    }

    // ─── Call Queue ──────────────────────────────────────────────────────────

    public async Task<CallQueueDto> GetQueueAsync(Guid id, CancellationToken ct = default)
    {
        var queue = await _uow.CallQueues.GetWithAgentsAsync(id, ct)
            ?? throw new KeyNotFoundException($"Queue {id} not found.");
        return MapQueueToDto(queue);
    }

    public async Task<IEnumerable<CallQueueDto>> GetQueuesByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        var queues = await _uow.CallQueues.GetByTenantAsync(tenantId, ct);
        return queues.Select(q => MapQueueToDto(q));
    }

    public async Task<CallQueueDto> CreateQueueAsync(Guid tenantId, CreateCallQueueRequest request, CancellationToken ct = default)
    {
        if (await _uow.CallQueues.AnyAsync(q => q.TenantId == tenantId && q.Extension == request.Extension, ct))
            throw new InvalidOperationException($"Extension {request.Extension} already used by another queue.");

        var queue = CallQueue.Create(tenantId, request.Name, request.Extension, request.Strategy);
        queue.Update(request.Name, request.Description, request.Strategy,
            request.MaxWaitTime, request.MaxQueueSize, request.AgentTimeout);
        await _uow.CallQueues.AddAsync(queue, ct);
        await _uow.SaveChangesAsync(ct);
        return MapQueueToDto(queue);
    }

    public async Task<CallQueueDto> UpdateQueueAsync(Guid id, UpdateCallQueueRequest request, CancellationToken ct = default)
    {
        var queue = await _uow.CallQueues.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Queue {id} not found.");
        queue.Update(request.Name, request.Description, request.Strategy,
            request.MaxWaitTime, request.MaxQueueSize, request.AgentTimeout);
        _uow.CallQueues.Update(queue);
        await _uow.SaveChangesAsync(ct);
        return MapQueueToDto(queue);
    }

    public async Task DeleteQueueAsync(Guid id, CancellationToken ct = default)
    {
        var queue = await _uow.CallQueues.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Queue {id} not found.");
        queue.SoftDelete();
        _uow.CallQueues.Update(queue);
        await _uow.SaveChangesAsync(ct);
    }

    // ─── DID ─────────────────────────────────────────────────────────────────

    public async Task<DidDto> GetDidAsync(Guid id, CancellationToken ct = default)
    {
        var did = await _uow.Dids.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"DID {id} not found.");
        return MapDidToDto(did);
    }

    public async Task<IEnumerable<DidDto>> GetDidsByTenantAsync(Guid tenantId, CancellationToken ct = default)
    {
        var dids = await _uow.Dids.GetByTenantAsync(tenantId, ct);
        return dids.Select(MapDidToDto);
    }

    public async Task<DidDto> CreateDidAsync(Guid tenantId, CreateDidRequest request, CancellationToken ct = default)
    {
        if (await _uow.Dids.NumberExistsAsync(request.Number, ct))
            throw new InvalidOperationException($"DID number {request.Number} already exists.");

        var did = Did.Create(tenantId, request.Number, request.Description);
        did.SetProvider(request.Provider ?? string.Empty, null);
        did.SetCost(request.MonthlyCost);
        await _uow.Dids.AddAsync(did, ct);
        await _uow.SaveChangesAsync(ct);
        return MapDidToDto(did);
    }

    public async Task SetDidDestinationAsync(Guid id, SetDidDestinationRequest request, CancellationToken ct = default)
    {
        var did = await _uow.Dids.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"DID {id} not found.");
        did.SetDestination(request.DestinationType, request.DestinationId, request.DestinationNumber);
        _uow.Dids.Update(did);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteDidAsync(Guid id, CancellationToken ct = default)
    {
        var did = await _uow.Dids.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"DID {id} not found.");
        did.SoftDelete();
        _uow.Dids.Update(did);
        await _uow.SaveChangesAsync(ct);
    }

    // ─── Mappers ─────────────────────────────────────────────────────────────

    private static IvrMenuDto MapIvrToDto(IvrMenu m) => new(
        m.Id, m.TenantId, m.Name, m.Description, m.WelcomeAudioPath, m.WelcomeText,
        m.UseTts, m.TtsVoice, m.Timeout, m.MaxRetries, m.TimeoutDestination,
        m.InvalidDestination, m.IsActive, m.DesignerJson,
        m.Options.Select(o => new IvrOptionDto(o.Id, o.Digit, o.Description,
            o.DestinationType, o.DestinationId, o.DestinationNumber, o.SortOrder))
    );

    private static RingGroupDto MapRingGroupToDto(RingGroup g) => new(
        g.Id, g.TenantId, g.Name, g.Description, g.Extension, g.Strategy,
        g.Timeout, g.NoAnswerDestination, g.IsActive, g.RecordingEnabled,
        g.Members.Select(m => new RingGroupMemberDto(
            m.Id, m.ExtensionId,
            m.Extension?.Number ?? string.Empty,
            m.Extension?.DisplayName ?? string.Empty,
            m.SortOrder, m.IsActive))
    );

    private static CallQueueDto MapQueueToDto(CallQueue q) => new(
        q.Id, q.TenantId, q.Name, q.Description, q.Extension, q.Strategy,
        q.MaxWaitTime, q.MaxQueueSize, q.AgentTimeout, q.IsActive,
        q.RecordingEnabled, q.ServiceLevel, q.ServiceLevelThreshold,
        q.Agents.Select(a => new QueueAgentDto(
            a.Id, a.ExtensionId,
            a.Extension?.Number ?? string.Empty,
            a.Extension?.DisplayName ?? string.Empty,
            a.Priority, a.Status, a.LoginTime,
            a.TotalCalls, a.AnsweredCalls, a.TalkTime, a.IsActive))
    );

    private static DidDto MapDidToDto(Did d) => new(
        d.Id, d.TenantId, d.Number, d.Description, d.DestinationType,
        d.DestinationId, d.DestinationNumber, d.IsActive, d.Provider,
        d.Country, d.City, d.MonthlyCost
    );
}

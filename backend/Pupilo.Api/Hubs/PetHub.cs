using Microsoft.AspNetCore.SignalR;

namespace Pupilo.Api.Hubs;

public class PetHub : Hub
{
    public static string Group(Guid petId) => $"pet-{petId}";

    // shortcut: any client can subscribe to any pet id (no auth yet), restrict to the owner when login lands (Sprint 2).
    public Task Subscribe(Guid petId) => Groups.AddToGroupAsync(Context.ConnectionId, Group(petId));
}

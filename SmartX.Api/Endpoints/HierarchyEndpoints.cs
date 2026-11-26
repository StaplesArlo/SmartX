using SmartX.Api.Data;
using SmartX.Api.Models;
using SmartX.Api.Services;

namespace SmartX.Api.Endpoints;

public static class HierarchyEndpoints
{
    public static void MapHierarchyEndpoints(this WebApplication app)
    {
        app.MapGet("/api/hierarchy/tree", () =>
        {
            var root = new Node("Facility A", NodeType.Home);

            var zone1 = new Node("Zone 1", NodeType.Zone, root);
            var zone2 = new Node("Zone 2", NodeType.Zone, root);

            var subZoneB = new Node("SubZone B", NodeType.Room, zone1);
            new Node("NODE-01", NodeType.Device, subZoneB);
            new Node("NODE-02", NodeType.Device, subZoneB);

            new Node("NODE-03", NodeType.Device, zone2);

            return Results.Ok(root);
        });

        app.MapGet("/api/hierarchy/validate", (HierarchyValidator validator) =>
        {
            var leaf = HierarchyValidator.BuildFakeTree();
            var isValid = validator.Validate(leaf);

            return Results.Ok(new
            {
                node = leaf.Name,
                valid = isValid,
                batches = validator.RawBatches.Length,
                message = isValid
                    ? "Node is safely configured."
                    : "Validation failed."
            });
        });
    }
}
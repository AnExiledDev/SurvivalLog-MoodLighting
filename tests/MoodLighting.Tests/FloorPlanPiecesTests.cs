using System.Reflection;
using MoodLighting.Core;
using Xunit;

namespace MoodLighting.Tests;

// Floor Plan finds the class by name and reads ids and surfaces from it, so its name and shape must not change.
public class FloorPlanPiecesTests
{
    [Fact]
    public void Floor_Plan_can_find_the_list_by_name()
    {
        var type = Assert.Single(typeof(PieceRows).Assembly.GetTypes(), type => type.Name == "FloorPlanPieces");
        var pieces = type.GetMethod("Pieces", BindingFlags.Public | BindingFlags.Static, Type.EmptyTypes);

        Assert.True(type.IsPublic && type.IsAbstract && type.IsSealed);
        Assert.NotNull(pieces);
        Assert.True(typeof(IEnumerable<KeyValuePair<int, string>>).IsAssignableFrom(pieces.ReturnType));
    }

    [Fact]
    public void Every_light_is_marked_with_where_it_goes()
    {
        var marked = FloorPlanPieces.Pieces().ToDictionary(piece => piece.Key, piece => piece.Value);

        Assert.Equal(PieceRows.All.Select(kind => kind.Ids.Furniture), marked.Keys);
        Assert.Equal("ceiling", marked[Pieces.Named("StarLantern").Ids.Furniture]);
        Assert.Equal("wall", marked[Pieces.Named("Fairy").Ids.Furniture]);
        Assert.Equal("floor", marked[Pieces.Named("Birch").Ids.Furniture]);
        Assert.Equal("floor+top", marked[Pieces.Named("Jars").Ids.Furniture]);
    }
}

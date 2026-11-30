using UnityEngine;

public interface IBoxGeneratorService : IService
{
    public Box Generate(string type, string letter, ItemType load);
    public Box[] Generate(MapBox[] mapboxes, ItemType load);
    public Box[] Generate(ItemType loadedWith, int count);
}

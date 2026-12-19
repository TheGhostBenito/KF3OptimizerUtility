namespace UE5MultiGameOptimizer.Games;

/// <summary>
/// Registro central de juegos soportados. Añadir un juego = crear su perfil y agregarlo aquí.
/// </summary>
public static class GameProfileRegistry
{
    private static readonly IReadOnlyList<IGameProfile> Profiles = new IGameProfile[]
    {
        new KillingFloor3Profile(),
        new Payday3Profile(),
        new MarvelRivalsProfile(),
        new CustomUe5Profile()
    };

    public static IReadOnlyList<IGameProfile> All => Profiles;

    public static IGameProfile Default => Profiles[0];

    public static IGameProfile? FindById(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        return Profiles.FirstOrDefault(profile => profile.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }
}

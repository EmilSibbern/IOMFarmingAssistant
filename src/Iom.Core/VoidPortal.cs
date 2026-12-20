namespace Iom.Core;

internal sealed class VoidPortal(FarmingProfile profile)
{
    public double RawChance => profile.Imported || profile.World >= 2 && profile.Enabled("is_drone_void_equipped")
        ? profile.Value("void_portal_chance") / 100 : 0;

    public double Multiplier => RawChance == 0 ? 0 : Yield();

    public bool Recommend(double off, double on) => RawChance > 0 ? on > off
        : on > 0 && (profile.Imported ? profile.Enabled("drones_suit_owned_array[7]") : profile.World >= 2);

    private double Multi(string key) => profile.Value(key, 1);
    private static double Expected(double chance, double multiplier) => 1 - chance + chance * multiplier;

    // Best Ore V20 and V65:V71, Best Veins V15 and V45:V51. The exported multiplier includes upgrades.
    private double NormalPortal()
    {
        if (profile.Imported)
            return profile.Has("is_drone_void_equipped_and_fueled") && !profile.Enabled("is_drone_void_equipped_and_fueled")
                ? 1 : Multi("void_portal_multi");

        if (!profile.Enabled("is_drone_void_equipped_and_fueled")) return 1;
        var normal = 3 + profile.Value("void_fuel_grade");
        if (profile.World < 4) return normal;
        if (profile.Enabled("is_drone_minotaur_equipped") && profile.Enabled("is_drone_minotaur_equipped_and_fueled"))
            normal *= 1 + 0.0025 * (1 + profile.Value("minotaur_fuel_grade"));

        return normal * (1 + 0.005 * profile.Value("manual_coal"))
                      * (1 + 0.001 * profile.Value("manual_upgrade"))
                      * (1 + 0.02 * profile.Value("manual_omni"))
                      * (1 + 0.004 * profile.Value("manual_contract"))
                      * (1 + 0.005 * profile.Value("manual_exchange"))
                      * (1 + 0.0075 * profile.Value("manual_hydra"));
    }

    // Equivalent to the sum of mutually exclusive normal through galactic outcomes.
    private double Yield()
    {
        var galactic = Expected(profile.Chance("galactic_void_portal_chance", 4), Multi("galactic_void_portal_multi"));
        var rainbow = Expected(profile.Chance("rainbow_void_portal_chance", 3), Multi("rainbow_void_portal_multi") * galactic);
        var golden = Expected(profile.Chance("golden_void_portal_chance", 3), Multi("golden_void_portal_multi") * rainbow);
        return NormalPortal() * Multi("void_portal_base_multi") * golden;
    }
}

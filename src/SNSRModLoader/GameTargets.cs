using System;

namespace SNSRModLoader
{
    // Numeric values are baked into plugin attributes. Never renumber them.
    public enum GameVersion
    {
        Unknown = 0,
        September2018 = 1, December2021 = 2, March2023 = 3, October2025 = 4,
        BelowZeroAugust2021 = 5, BelowZeroOctober2025 = 6,
        Any = 100, AnySubnautica = 101, AnyBelowZero = 102,
        UnregisteredSubnautica = 200, UnregisteredBelowZero = 201
    }

    internal static class GameTargets
    {
        internal static bool IsBuild(GameVersion value)
        {
            return value >= GameVersion.September2018 && value <= GameVersion.BelowZeroOctober2025;
        }

        internal static bool Valid(GameVersion value)
        {
            return IsBuild(value) || value == GameVersion.Any ||
                value == GameVersion.AnySubnautica || value == GameVersion.AnyBelowZero;
        }

        internal static GameVersion Parse(string name)
        {
            foreach (GameVersion value in Enum.GetValues(typeof(GameVersion)))
                if (string.Equals(name, value.ToString(), StringComparison.OrdinalIgnoreCase)) return value;
            return GameVersion.Unknown;
        }

        internal static bool RunningGame(GameVersion game)
        {
            return IsBuild(game) || game == GameVersion.UnregisteredSubnautica || game == GameVersion.UnregisteredBelowZero;
        }

        internal static bool BelowZero(GameVersion game)
        {
            return game == GameVersion.BelowZeroAugust2021 || game == GameVersion.BelowZeroOctober2025 ||
                game == GameVersion.UnregisteredBelowZero;
        }

        internal static bool Matches(GameVersion target, GameVersion game)
        {
            if (!RunningGame(game)) return false;
            if (target == GameVersion.Any) return true;
            if (target == GameVersion.AnyBelowZero) return BelowZero(game);
            if (target == GameVersion.AnySubnautica) return !BelowZero(game);
            return IsBuild(target) && target == game;
        }
    }
}

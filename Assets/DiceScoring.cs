using System;
using System.Collections.Generic;
using System.Linq;

namespace Loaded
{
    public sealed class ScoreGroup
    {
        public readonly string Rule;
        public readonly int Points;
        public readonly IReadOnlyList<int> Dice;

        internal ScoreGroup(string rule, int points, int[] dice)
        {
            Rule = rule;
            Points = points;
            Dice = Array.AsReadOnly(dice);
        }
    }

    public sealed class Score
    {
        public readonly IReadOnlyList<ScoreGroup> Groups;
        public readonly int Points;
        public bool Legal { get { return Points > 0; } }

        internal Score(params ScoreGroup[] groups)
        {
            Groups = Array.AsReadOnly(groups);
            Points = groups.Sum(g => g.Points);
        }
    }

    public static class DiceScoring
    {
        private static readonly Score Invalid = new Score();

        // A die's identity is its zero-based slot in this roll.
        public static Score Evaluate(int[] roll, params int[] selected)
        {
            if (roll == null || roll.Length > 6 || roll.Any(f => f < 1 || f > 6)
                || selected == null || selected.Length == 0 || selected.Length > roll.Length)
                return Invalid;

            int mask = 0;
            foreach (int slot in selected)
            {
                if (slot < 0 || slot >= roll.Length || (mask & (1 << slot)) != 0)
                    return Invalid;
                mask |= 1 << slot;
            }
            return Partition(roll, mask);
        }

        private static Score Partition(int[] roll, int mask)
        {
            Score best = Invalid;
            // Anchor each partition on the first remaining die to skip group permutations.
            int first = mask & -mask;
            for (int part = mask; part != 0; part = (part - 1) & mask)
            {
                if ((part & first) == 0) continue;
                int[] slots = Enumerable.Range(0, roll.Length)
                    .Where(i => (part & (1 << i)) != 0).ToArray();
                ScoreGroup group = Match(roll, slots);
                if (group == null) continue;

                Score rest = part == mask ? Invalid : Partition(roll, mask ^ part);
                if (part != mask && !rest.Legal) continue;
                if (group.Points + rest.Points > best.Points)
                    best = new Score(new[] { group }.Concat(rest.Groups).ToArray());
            }
            return best;
        }

        private static ScoreGroup Match(int[] roll, int[] slots)
        {
            int[] counts = slots.GroupBy(i => roll[i]).Select(g => g.Count()).ToArray();
            if (counts.Length == 1)
            {
                int face = roll[slots[0]];
                switch (slots.Length)
                {
                    case 1:
                        if (face == 1 || face == 5)
                            return new ScoreGroup("Single", face == 1 ? 100 : 50, slots);
                        break;
                    case 3: return new ScoreGroup("Triple", face == 1 ? 1000 : face * 100, slots);
                    case 4: return new ScoreGroup("Four of a kind", 1000, slots);
                    case 5: return new ScoreGroup("Five of a kind", 2000, slots);
                    case 6: return new ScoreGroup("Six of a kind", 3000, slots);
                }
            }
            if (slots.Length == 6)
            {
                if (counts.Length == 6) return new ScoreGroup("Straight", 1500, slots);
                if (counts.All(n => n == 2)) return new ScoreGroup("Three pairs", 750, slots);
                if (counts.All(n => n == 3)) return new ScoreGroup("Two triplets", 1500, slots);
            }
            return null;
        }
    }
}

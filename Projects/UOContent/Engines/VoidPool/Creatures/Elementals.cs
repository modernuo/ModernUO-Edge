// Source: ServUO Scripts/Services/Dungeons/CovetousVoidSpawn/Creatures/Elementals.cs
using ModernUO.Serialization;

namespace Server.Mobiles;

[CorpseName("an earth elemental corpse")]
[SerializationGenerator(0)]
public partial class CovetousEarthElemental : CovetousCreature
{
    public override string DefaultName => "an earth elemental";

    [Constructible]
    public CovetousEarthElemental(int level, bool voidSpawn = false)
        : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 14;
        BaseSoundID = 268;
    }
}

[CorpseName("a water elemental corpse")]
[SerializationGenerator(0)]
public partial class CovetousWaterElemental : CovetousCreature
{
    public override string DefaultName => "a water elemental";

    [Constructible]
    public CovetousWaterElemental(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 16;
        BaseSoundID = 278;
    }
}

[CorpseName("a vortex elemental corpse")]
[SerializationGenerator(0)]
public partial class VortexElemental : CovetousCreature
{
    public override string DefaultName => "a vortex elemental";

    [Constructible]
    public VortexElemental(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 13;
        Hue = 0x4001;
        BaseSoundID = 655;
    }
}

[CorpseName("a searing elemental corpse")]
[SerializationGenerator(0)]
public partial class SearingElemental : CovetousCreature
{
    public override string DefaultName => "a searing elemental";

    [Constructible]
    public SearingElemental(int level, bool voidSpawn = false) : base(AIType.AI_Mage, level, voidSpawn)
    {
        Body = 15;
        BaseSoundID = 838;
    }
}

[CorpseName("a venom elemental corpse")]
[SerializationGenerator(0)]
public partial class VenomElemental : CovetousCreature
{
    public override string DefaultName => "a venom elemental";

    [Constructible]
    public VenomElemental(int level, bool voidSpawn = false) : base(AIType.AI_Mage, level, voidSpawn)
    {
        Body = 162;
        BaseSoundID = 263;
    }

    public override bool BleedImmune => true;
    public override Poison PoisonImmune => Poison.Lethal;
    public override Poison HitPoison => Poison.Lethal;
    public override double HitPoisonChance => 0.75;
    public override int TreasureMapLevel => 5;
}

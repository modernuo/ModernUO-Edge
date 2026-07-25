// Source: ServUO Scripts/Services/Dungeons/CovetousVoidSpawn/Creatures/Repond.cs
using ModernUO.Serialization;

namespace Server.Mobiles;

[CorpseName("a lizardman corpse")]
[SerializationGenerator(0)]
public partial class LizardmanWitchdoctor : CovetousCreature
{
    public override string DefaultName => "a lizardman witchdoctor";

    [Constructible]
    public LizardmanWitchdoctor(int level, bool voidSpawn = false)
        : base(AIType.AI_Mage, level, voidSpawn)
    {
        Body = Utility.Random(35, 2);
        BaseSoundID = 417;
    }
}

[CorpseName("an orcish corpse")]
[SerializationGenerator(0)]
public partial class OrcFootSoldier : CovetousCreature
{
    public override string DefaultName => "an orc foot solider";

    [Constructible]
    public OrcFootSoldier(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 17;
        BaseSoundID = 0x45A;
    }
}

[CorpseName("a ratman corpse")]
[SerializationGenerator(0)]
public partial class RatmanAssassin : CovetousCreature
{
    public override string DefaultName => "ratman assassin";

    [Constructible]
    public RatmanAssassin(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 42;
        BaseSoundID = 437;
    }
}

[CorpseName("an ogre corpse")]
[SerializationGenerator(0)]
public partial class OgreBoneCrusher : CovetousCreature
{
    public override string DefaultName => "an ogre bone crusher";

    [Constructible]
    public OgreBoneCrusher(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 1;
        BaseSoundID = 427;
    }
}

[CorpseName("a titan corpse")]
[SerializationGenerator(0)]
public partial class TitanRockHunter : CovetousCreature
{
    public override string DefaultName => "a titan rockhurler";

    [Constructible]
    public TitanRockHunter(int level, bool voidSpawn = false) : base(AIType.AI_Mage, level, voidSpawn)
    {
        Body = 76;
        BaseSoundID = 609;
    }
}

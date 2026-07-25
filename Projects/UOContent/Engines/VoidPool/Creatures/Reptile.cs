// Source: ServUO Scripts/Services/Dungeons/CovetousVoidSpawn/Creatures/Reptile.cs
using ModernUO.Serialization;

namespace Server.Mobiles;

[CorpseName("an alligator corpse")]
[SerializationGenerator(0)]
public partial class WarAlligator : CovetousCreature
{
    public override string DefaultName => "a war alligator";

    [Constructible]
    public WarAlligator(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 0xCA;
        BaseSoundID = 660;
    }
}

[CorpseName("a magma lizard corpse")]
[SerializationGenerator(0)]
public partial class MagmaLizard : CovetousCreature
{
    public override string DefaultName => "a magma lizard";

    [Constructible]
    public MagmaLizard(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 0xCE;
        Hue = Utility.RandomList(0x647, 0x650, 0x659, 0x662, 0x66B, 0x674);
        BaseSoundID = 0x5A;
    }
}

[CorpseName("a drake corpse")]
[SerializationGenerator(0)]
public partial class ViciousDrake : CovetousCreature
{
    public override string DefaultName => "a vicious drake";

    [Constructible]
    public ViciousDrake(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = Utility.Random(60, 2);
        BaseSoundID = 362;
    }
}

[CorpseName("a wyvern corpse")]
[SerializationGenerator(0)]
public partial class CorruptedWyvern : CovetousCreature
{
    public override string DefaultName => "a corrupted wyvern";

    [Constructible]
    public CorruptedWyvern(int level, bool voidSpawn) : base(AIType.AI_Mage, level, voidSpawn)
    {
        Body = 62;
        BaseSoundID = 362;
    }
}

[CorpseName("a covetous wyrm corpse")]
[SerializationGenerator(0)]
public partial class CovetousWyrm : CovetousCreature
{
    public override string DefaultName => "a covetous wyrm";

    // VP-MAP: AI_Necro → AI_Mage (AI_Necro not in Edge)
    [Constructible]
    public CovetousWyrm(int level, bool voidSpawn = false) : base(AIType.AI_Mage, level, voidSpawn)
    {
        Body = 106;
        BaseSoundID = 362;
    }
}

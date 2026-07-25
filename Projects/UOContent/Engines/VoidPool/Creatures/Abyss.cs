// Source: ServUO Scripts/Services/Dungeons/CovetousVoidSpawn/Creatures/Abyss.cs
using ModernUO.Serialization;

namespace Server.Mobiles;

[CorpseName("a mongbat corpse")]
[SerializationGenerator(0)]
public partial class DaemonMongbat : CovetousCreature
{
    public override string DefaultName => "a daemon mongbat";

    [Constructible]
    public DaemonMongbat(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 39;
        BaseSoundID = 422;
    }
}

[CorpseName("a gargoyle corpse")]
[SerializationGenerator(0)]
public partial class GargoyleAssassin : CovetousCreature
{
    public override string DefaultName => "a gargoyle assassin";

    [Constructible]
    public GargoyleAssassin(int level, bool voidSpawn = false) : base(AIType.AI_Mage, level, voidSpawn)
    {
        Body = 0x4;
        BaseSoundID = 0x174;
    }
}

[CorpseName("a doppleganger corpse")]
[SerializationGenerator(0)]
public partial class CovetousDoppleganger : CovetousCreature
{
    public override string DefaultName => "a doppleganger";

    [Constructible]
    public CovetousDoppleganger(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 0x309;
        BaseSoundID = 0x451;
    }
}

[CorpseName("an oni corpse")]
[SerializationGenerator(0)]
public partial class LesserOni : CovetousCreature
{
    public override string DefaultName => "a lesser oni";

    [Constructible]
    public LesserOni(int level, bool voidSpawn = false) : base(AIType.AI_Mage, level, voidSpawn) => Body = 241;

    // VP-DEFER: SpecialAbility.AngryFire not in Edge (backlog)
    public override int GetAngerSound() => 0x4E3;
    public override int GetIdleSound() => 0x4E2;
    public override int GetAttackSound() => 0x4E1;
    public override int GetHurtSound() => 0x4E4;
    public override int GetDeathSound() => 0x4E0;
}

[CorpseName("a fire daemon corpse")]
[SerializationGenerator(0)]
public partial class CovetousFireDaemon : CovetousCreature
{
    public override string DefaultName => "a fire daemon";

    [Constructible]
    public CovetousFireDaemon(int level, bool voidSpawn = false) : base(AIType.AI_Mage, level, voidSpawn)
    {
        Body = 9;
        BaseSoundID = 357;
    }
}

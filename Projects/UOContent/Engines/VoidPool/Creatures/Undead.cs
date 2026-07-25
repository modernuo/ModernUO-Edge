// Source: ServUO Scripts/Services/Dungeons/CovetousVoidSpawn/Creatures/Undead.cs
using ModernUO.Serialization;
using Server.Items;

namespace Server.Mobiles;

[CorpseName("an angered spirit corpse")]
[SerializationGenerator(0)]
public partial class AngeredSpirit : CovetousCreature
{
    public override string DefaultName => "an angered spirit";

    [Constructible]
    public AngeredSpirit(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 3;
        BaseSoundID = 471;
    }
}

[CorpseName("a bone swordslinger corpse")]
[SerializationGenerator(0)]
public partial class BoneSwordSlinger : CovetousCreature
{
    public override string DefaultName => "a bone swordslinger";

    [Constructible]
    public BoneSwordSlinger(int level, bool voidSpawn) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 147;
        BaseSoundID = 451;
    }
}

[CorpseName("a vile cadaver")]
[SerializationGenerator(0)]
public partial class VileCadaver : CovetousCreature
{
    public override string DefaultName => "a vile cadaver";

    [Constructible]
    public VileCadaver(int level, bool voidSpawn) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 154;
        BaseSoundID = 471;
    }
}

[CorpseName("a liche's corpse")]
[SerializationGenerator(0)]
public partial class DiseasedLich : CovetousCreature
{
    public override string DefaultName => "a diseased lich";

    [Constructible]
    public DiseasedLich(int level, bool voidSpawn = false) : base(AIType.AI_Melee, level, voidSpawn)
    {
        Body = 24;
        BaseSoundID = 0x3E9;
    }
}

[CorpseName("a revenant corpse")]
[SerializationGenerator(0)]
public partial class CovetousRevenant : CovetousCreature
{
    public override string DefaultName => "a covetous revenant";

    [Constructible]
    public CovetousRevenant(bool isMage, int level, bool voidSpawn = false)
        : base(isMage ? AIType.AI_Mage : AIType.AI_Melee, level, voidSpawn)
    {
        Body = 400;
        if (isMage)
        {
            Hue = 0x847E;

            // VP-ADAPT: ServUO used SetWearable (not in Edge); using AddItem instead.
            var shroud = new Robe
            {
                ItemID = 0x2683,
                Hue = 0x4001,
                Movable = false
            };
            AddItem(shroud);

            var boots = new Boots
            {
                Hue = 0x4001,
                Movable = false
            };
            AddItem(boots);
        }
        else
        {
            // BaseSoundID intentionally omitted (ServUO TODO comment)
        }

    }

    public override bool AlwaysMurderer => true;
}

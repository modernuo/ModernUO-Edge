using ModernUO.Serialization;
using Server.Items;

namespace Server.Engines.VoidPool;

[SerializationGenerator(0)]
public partial class VoidPoolStatic : Static
{
    public override string DefaultName => "Void Pool";

    [Constructible]
    public VoidPoolStatic(int itemID) : base(itemID) => Hue = itemID is >= 8511 and <= 8517 ? 0 : 1954;
}

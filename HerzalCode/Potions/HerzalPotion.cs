using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Herzal.HerzalCode.Character;
using Herzal.HerzalCode.Extensions;

namespace Herzal.HerzalCode.Potions;

[Pool(typeof(HerzalPotionPool))]
public abstract class HerzalPotion : CustomPotionModel
{
    public override string CustomPackedImagePath  => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
    public override string CustomPackedOutlinePath  => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
}
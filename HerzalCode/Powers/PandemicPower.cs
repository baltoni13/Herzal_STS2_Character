using BaseLib.Abstracts;
using BaseLib.Extensions;
using Herzal.HerzalCode.Cards;
using Herzal.HerzalCode.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Herzal.HerzalCode.Powers;

public class PandemicPower() : TemporaryStrengthPower, ICustomPower
{
    public override AbstractModel OriginModel => ModelDb.Card<Pandemic>();
    
    protected override bool IsPositive => false;
    
    string? ICustomPower.CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    string? ICustomPower.CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}
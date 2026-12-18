using BaseLib.Abstracts;
using Herzal.HerzalCode.Extensions;
using Godot;

namespace Herzal.HerzalCode.Character;

public class HerzalPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Herzal.Colour;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}
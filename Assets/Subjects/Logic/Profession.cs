using System;

public enum Profession
{
    Unemployed = 0,
    Farmer = 1,
    Lumberjack = 2
}

public static class ProfessionExtensions
{
    
    public static ProfessionBehaviour CreateBehaviour(this Profession p, LegionSubject subject) => p switch
    {
        Profession.Unemployed => new UnemployedBehaviour(subject),
        Profession.Farmer => new FarmerBehaviour(subject),
        Profession.Lumberjack => new LumberjackBehaviour(subject),
        _ => throw new ArgumentOutOfRangeException(nameof(p), p, null)
    };
}
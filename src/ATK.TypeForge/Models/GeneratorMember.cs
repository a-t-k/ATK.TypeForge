using System;

namespace ATK.TypeForge.Models;

public class GeneratorMember
{
    public string Name { get; set; }
    public Type Type { get; set; }
    public string PropertyTypeName { get; set; }
    public string PropertyDocTypeName { get; set; }
    public bool IsNullable { get; set; }

    public override string ToString() =>
        $"{this.Name}-{this.PropertyTypeName}";
}

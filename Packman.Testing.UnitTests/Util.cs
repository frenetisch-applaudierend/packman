using System;

namespace Packman.Testing.UnitTests;

public static class LengthExtensions
{
#pragma warning disable IDE1006 // Naming Styles

    public static Length cm(this int centimeters)
    {
        return Length.FromCentimeters(centimeters);
    }

    public static Length mm(this int millimeters)
    {
        return Length.FromMillimeters(millimeters);
    }

#pragma warning restore IDE1006 // Naming Styles
}

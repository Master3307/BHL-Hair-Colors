using System;

/// <summary>
/// The colours and where the hair is in each picture. All shades were measured in the game's own
/// portraits and head textures: outline or root, shadow, base colour, highlight.
/// </summary>
public static class Hair
{
    private class Colour
    {
        public string Name;
        public int[] Drawn, Worn;
    }

    private class Style
    {
        // The colour the game already has.
        public int Original;
        public Dye[] Portrait;
        public Dye Head;
    }

    // This is the order in the customizer. Saves count through it, so once the mod is out, a new colour
    // may only go at the end of the list and needs its own numbers there.
    private static readonly Colour[] Colours =
    {
        new Colour { Name = "Black", Drawn = new[] { 0x15141E, 0x212031, 0x36324A, 0x5A5580 }, Worn = new[] { 0x151518, 0x23252B, 0x31343C, 0x525363 } },
        new Colour { Name = "Brown", Drawn = new[] { 0x2E1E0D, 0x473215, 0x654618, 0xA9792B }, Worn = new[] { 0x311600, 0x4C2700, 0x744412, 0x8F5A1E } },
        new Colour { Name = "Red", Drawn = new[] { 0x42190A, 0x8A2C10, 0xE1411B, 0xFF7A3A }, Worn = new[] { 0x311005, 0x65220A, 0xA53C00, 0xCE4D18 } },
        new Colour { Name = "Ginger", Drawn = new[] { 0x391800, 0x894108, 0xCE6310, 0xF29A32 }, Worn = new[] { 0x311600, 0x542602, 0x813C05, 0xC35B08 } },
        new Colour { Name = "Blonde", Drawn = new[] { 0x4A360D, 0x9C6D00, 0xE4AB26, 0xFAE040 }, Worn = new[] { 0x362602, 0x604208, 0xB27B0C, 0xD69818 } },
        new Colour { Name = "White", Drawn = new[] { 0x3A4248, 0x849296, 0xC4D2DA, 0xECFFFF }, Worn = new[] { 0x4A5257, 0x849296, 0xADC3D0, 0xECFFFF } },
        new Colour { Name = "Pink", Drawn = new[] { 0x521126, 0xA5204A, 0xD63D6D, 0xEF65B5 }, Worn = new[] { 0x3C101E, 0x842C4A, 0xD64B7E, 0xF16D9C } },
        new Colour { Name = "Purple", Drawn = new[] { 0x2A0F28, 0x4A1A44, 0x7B2D6D, 0xB455A2 }, Worn = new[] { 0x180918, 0x31102E, 0x541D4C, 0x7B2D6D } },
    };

    // Same order as the game's own list of heads.
    private static readonly Style[] Styles =
    {
        // Short, brown
        new Style
        {
            Original = 1,
            Portrait = new[]
            {
                new Dye { HueFrom = 25, HueTo = 48, MinSaturation = .55f, MaxValue = .72f, From = new[] { .17f, .28f, .40f, .62f }, Only = new[] { new[] { .09f, .30f, .15f, .16f, .27f, .08f, .56f, .02f, .89f, .04f, .87f, .12f, .93f, .22f, .88f, .29f, .885f, .38f, .825f, .515f, .764f, .435f, .734f, .5f, .70f, .47f, .416f, .4f, .34f, .51f, .325f, .65f, .245f, .53f, .14f, .52f, .10f, .34f }, new[] { .37f, .46f, .57f, .49f, .565f, .555f, .37f, .55f }, new[] { .65f, .466f, .775f, .466f, .76f, .54f, .645f, .54f } },
                    // The outline of the face between fringe and brow has the colour of the hair.
                    Skip = new[] { new[] { .7435f, .419f, .7635f, .431f, .7635f, .4805f, .7435f, .4805f } } }
            },
            Head = new Dye
            {
                HueFrom = 20, HueTo = 40, MinSaturation = .72f, From = new[] { .19f, .30f, .45f, .55f },
                Skip = new[] { new[] { .47f, .75f, .66f, .75f, .66f, .97f, .47f, .97f } }
            }
        },
        // Long, red
        new Style
        {
            Original = 2,
            Portrait = new[]
            {
                new Dye { HueFrom = 345, HueTo = 21, MinSaturation = .5f, From = new[] { .24f, .54f, .88f, .97f } }
            },
            Head = new Dye { HueFrom = 345, HueTo = 24, MinSaturation = .5f, From = new[] { .16f, .31f, .59f, .78f } }
        },
        // Magus, black
        new Style
        {
            Original = 0,
            Portrait = new[]
            {
                new Dye { MaxValue = .2f, From = new[] { .11f, .19f, .29f, .47f }, Skip = new[] { new[] { .03f, 1f, .07f, .945f, .17f, .80f, .32f, .775f, .375f, .87f, .545f, .945f, .68f, .96f, .735f, .84f, .765f, .75f, .91f, .81f, 1f, .92f, 1f, 1f }, new[] { .38f, .40f, .44f, .31f, .60f, .32f, .66f, .38f, .74f, .31f, .81f, .42f, .80f, .75f, .70f, .92f, .38f, .80f } } },
                new Dye { HueFrom = 220, HueTo = 265, MinSaturation = .2f, From = new[] { .11f, .19f, .29f, .47f }, Skip = new[] { new[] { .03f, 1f, .07f, .945f, .17f, .80f, .32f, .775f, .375f, .87f, .545f, .945f, .68f, .96f, .735f, .84f, .765f, .75f, .91f, .81f, 1f, .92f, 1f, 1f } } }
            },
            Head = new Dye { HueFrom = 200, HueTo = 270, MinSaturation = .05f, From = new[] { .08f, .15f, .24f, .42f } }
        },
        // Bearded, red
        new Style
        {
            Original = 2,
            Portrait = new[]
            {
                new Dye { HueFrom = 345, HueTo = 22, MinSaturation = .5f, From = new[] { .26f, .50f, .76f, .88f } },
                new Dye { HueFrom = 18, HueTo = 33, MinSaturation = .5f, MinValue = .7f, From = new[] { .26f, .50f, .76f, .88f }, Only = new[] { new[] { .45f, .05f, .85f, .05f, .85f, .33f, .72f, .27f, .45f, .27f }, new[] { .70f, .45f, .82f, .45f, .82f, .55f, .70f, .55f }, new[] { .45f, .78f, .85f, .72f, .85f, 1f, .45f, 1f }, new[] { .04f, .06f, .27f, .02f, .27f, .13f, .13f, .24f, .04f, .18f } } }
            },
            Head = new Dye
            {
                HueFrom = 345, HueTo = 25, MinSaturation = .4f, From = new[] { .28f, .45f, .65f, .84f },
                Skip = new[] { new[] { .37f, .02f, .83f, .02f, .83f, .255f, .37f, .255f }, new[] { .82f, 0f, 1f, 0f, 1f, .49f, .82f, .49f } }
            }
        },
        // Rogue, blonde
        new Style
        {
            Original = 4,
            Portrait = new[]
            {
                new Dye { HueFrom = 5, HueTo = 60, MinSaturation = .6f, MaxValue = .64f, From = new[] { .29f, .55f, .89f, .98f }, Only = new[] { new[] { .12f, .39f, .2f, .23f, .42f, .13f, .57f, 0f, .87f, .15f, .84f, .3f, .76f, .42f, .6f, .35f, .45f, .38f, .33f, .5f, .34f, .6f, .41f, .75f, .28f, .72f, .25f, .56f, .15f, .54f }, new[] { .01f, 1f, .03f, .79f, .12f, .72f, .22f, .75f, .2f, .85f, .1f, .92f } } },
                new Dye { HueFrom = 38, HueTo = 60, MinSaturation = .72f, From = new[] { .29f, .55f, .89f, .98f } }
            },
            Head = new Dye
            {
                HueFrom = 37, HueTo = 60, MinSaturation = .6f, From = new[] { .21f, .38f, .70f, .86f },
                Skip = new[] { new[] { .37f, .02f, .83f, .02f, .83f, .255f, .37f, .255f }, new[] { .82f, 0f, 1f, 0f, 1f, .49f, .82f, .49f } }
            }
        },
        // Long, black
        new Style
        {
            Original = 0,
            Portrait = new[]
            {
                new Dye { MaxValue = .2f, From = new[] { .11f, .19f, .29f, .47f }, Skip = new[] { new[] { .06f, 1f, .11f, .87f, .16f, .84f, .26f, .81f, .305f, 1f }, new[] { .377f, 1f, .36f, .88f, .41f, .93f, .69f, .93f, .714f, 1f }, new[] { .764f, 1f, .755f, .83f, .85f, .87f, 1f, 1f }, new[] { .38f, .52f, .52f, .42f, .72f, .30f, .77f, .40f, .765f, .66f, .72f, .80f, .62f, .84f, .40f, .72f } } },
                new Dye { HueFrom = 220, HueTo = 265, MinSaturation = .2f, From = new[] { .11f, .19f, .29f, .47f }, Skip = new[] { new[] { .06f, 1f, .11f, .87f, .16f, .84f, .26f, .81f, .305f, 1f }, new[] { .377f, 1f, .36f, .88f, .41f, .93f, .69f, .93f, .714f, 1f }, new[] { .764f, 1f, .755f, .83f, .85f, .87f, 1f, 1f } } }
            },
            Head = new Dye { HueFrom = 220, HueTo = 268, MinSaturation = .15f, From = new[] { .09f, .17f, .28f, .46f } }
        },
        // Braid, ginger
        new Style
        {
            Original = 3,
            Portrait = new[]
            {
                new Dye { HueFrom = 17, HueTo = 45, MinSaturation = .75f, From = new[] { .22f, .50f, .81f, .95f }, Skip = new[] { new[] { .43f, .5f, .48f, .42f, .63f, .41f, .76f, .41f, .81f, .35f, .81f, .55f, .77f, .73f, .63f, .81f, .61f, .95f, .46f, .95f, .43f, .76f }, new[] { .2f, .5f, .25f, .46f, .32f, .55f, .31f, .69f, .25f, .68f } } }
            },
            Head = new Dye
            {
                HueFrom = 14, HueTo = 32, MinSaturation = .6f, From = new[] { .18f, .30f, .51f, .80f },
                Skip = new[] { new[] { .82f, 0f, 1f, 0f, 1f, .49f, .82f, .49f }, new[] { 0f, .48f, .47f, .48f, .47f, .7f, 0f, .7f } }
            }
        },
        // Pigtails, pink
        new Style
        {
            Original = 6,
            Portrait = new[]
            {
                new Dye { HueFrom = 310, HueTo = 12, MinSaturation = .42f, From = new[] { .32f, .56f, .84f, .95f } }
            },
            Head = new Dye { HueFrom = 310, HueTo = 355, MinSaturation = .4f, From = new[] { .22f, .50f, .82f, .97f } }
        },
    };

    /// <summary>Every style in every colour, without the ones the game already has.</summary>
    public static readonly int Count = Styles.Length * (Colours.Length - 1);

    public static int StyleOf(int hair) { return Find(hair) / Colours.Length; }
    public static string ColourName(int hair) { return Colours[Find(hair) % Colours.Length].Name; }
    public static Dye[] PortraitDyes(int hair) { return Array.ConvertAll(Styles[StyleOf(hair)].Portrait, area => With(area, Colours[Find(hair) % Colours.Length].Drawn)); }
    public static Dye HeadDye(int hair) { return With(Styles[StyleOf(hair)].Head, Colours[Find(hair) % Colours.Length].Worn); }

    /// <summary>All heads by index, style after style with the colours in the same order, originals included.</summary>
    public static int[] InOrder(int vanillaHeads)
    {
        var order = new int[Styles.Length * Colours.Length];
        var hair = vanillaHeads;
        for (var i = 0; i < order.Length; i++)
        {
            var style = i / Colours.Length;
            order[i] = i % Colours.Length == Styles[style].Original ? style : hair++;
        }
        return order;
    }

    // Position in the full table of styles and colours, skipping the originals.
    private static int Find(int hair)
    {
        for (var i = 0; ; i++)
            if (i % Colours.Length != Styles[i / Colours.Length].Original && hair-- == 0)
                return i;
    }

    private static Dye With(Dye area, int[] shades)
    {
        return new Dye
        {
            HueFrom = area.HueFrom, HueTo = area.HueTo, MinSaturation = area.MinSaturation, MaxSaturation = area.MaxSaturation,
            MinValue = area.MinValue, MaxValue = area.MaxValue, Skip = area.Skip, Only = area.Only, From = area.From, To = shades
        };
    }
}

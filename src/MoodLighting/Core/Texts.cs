using ExiledToolkit.Kit;

namespace MoodLighting.Core;

/// <summary>Every line the mod shows a player, in English and Chinese.</summary>
public static class Texts
{
    /// <summary>A piece's package. {0} is the piece's name.</summary>
    public static readonly Phrase Package = new("{0} Package", "{0}包裹");

    // The unpack lines of a package. {0} is the package's name.
    public static readonly Phrase Unpack = new("Unpack {0}", "拆封 {0}");
    public static readonly Phrase Unpacking = new("Unpacking {0}...", "拆封 {0}中…");

    public static readonly PieceText Fairy = new(
        new Phrase("Fairy Lights", "小灯串"),
        new Phrase("Tiny bulbs on a thin wire, hung in loops along the wall.", "细铜线上的小灯泡，一圈圈挂在墙上。"));

    public static readonly PieceText Globe = new(
        new Phrase("Globe String Lights", "圆球灯串"),
        new Phrase("Round glass bulbs on a cord, like the ones over a patio.", "电线上挂着圆形玻璃灯泡，像露台上常见的那种。"));

    public static readonly PieceText Edison = new(
        new Phrase("Cafe Bulbs", "咖啡馆灯泡"),
        new Phrase("Old-style bulbs with a glowing wire inside, in brass sockets.", "老式灯泡，能看见里面发光的灯丝，配黄铜灯座。"));

    public static readonly PieceText Classic = new(
        new Phrase("Classic Holiday Lights", "经典节日彩灯"),
        new Phrase("Big colored bulbs on a green cord. The colors take turns.", "绿色电线上的大彩灯，几种颜色轮流亮。"));

    public static readonly PieceText Lanterns = new(
        new Phrase("Paper Lantern String", "纸灯笼串"),
        new Phrase("A row of round paper lanterns with tassels.", "一排带流苏的圆形纸灯笼。"));

    public static readonly PieceText Icicle = new(
        new Phrase("Icicle Lights", "冰柱灯"),
        new Phrase("Strings of cold white bulbs that hang down like icicles.", "一条条冷白色的小灯垂下来，像冰柱一样。"));

    public static readonly PieceText Curtain = new(
        new Phrase("Curtain Lights", "窗帘灯"),
        new Phrase("A rod with many thin strings of lights that hang to cover the wall.", "一根横杆上垂下许多细灯串，铺满一面墙。"));

    public static readonly PieceText Net = new(
        new Phrase("Net Lights", "网灯"),
        new Phrase("A net of cord with a colored bulb at every knot.", "电线织成的网，每个结上都有一颗彩灯。"));

    public static readonly PieceText Stars = new(
        new Phrase("Star String Lights", "星星灯串"),
        new Phrase("Small glowing stars on a cord.", "电线上挂着一颗颗发光的小星星。"));

    public static readonly PieceText Chili = new(
        new Phrase("Chili Pepper Lights", "辣椒灯串"),
        new Phrase("A string of red chili peppers that light up.", "一串会发光的红辣椒。"));

    public static readonly PieceText Photos = new(
        new Phrase("Photo Clip Lights", "照片夹灯串"),
        new Phrase("Little photos clipped to a wire of warm bulbs.", "暖光小灯串上夹着几张小照片。"));

    public static readonly PieceText Ivy = new(
        new Phrase("Ivy Garland Lights", "常春藤灯串"),
        new Phrase("A leafy vine with small lights between the leaves.", "叶子间藏着小灯的常春藤。"));

    public static readonly PieceText Strip = new(
        new Phrase("LED Strip", "LED 灯带"),
        new Phrase("A straight LED bar with colors that move along it.", "一条直的 LED 灯带，颜色会沿着它流动。"));

    public static readonly PieceText Infinity = new(
        new Phrase("Infinity Mirror", "无限镜"),
        new Phrase("A framed mirror with rings of light that seem to go on forever.", "带框的镜子，里面一圈圈的光好像没有尽头。"));

    public static readonly PieceText Hex = new(
        new Phrase("Hex Light Panels", "六边形灯板"),
        new Phrase("Six-sided panels that glow, set together like a honeycomb.", "会发光的六边形灯板，像蜂窝一样拼在一起。"));

    public static readonly PieceText Halo = new(
        new Phrase("Halo Rings", "光环灯"),
        new Phrase("Three rings of light in different sizes.", "三个大小不同的发光圆环。"));

    public static readonly PieceText Rope = new(
        new Phrase("Rope Light Wave", "波浪灯管"),
        new Phrase("A bendy light tube pinned to the wall in a wave.", "软灯管弯成波浪形固定在墙上。"));

    public static readonly PieceText Bar = new(
        new Phrase("Corner Light Bar", "落地灯条"),
        new Phrase("A tall thin light bar on a stand. Good for a corner.", "细高的立式灯条，适合放在墙角。"));

    public static readonly PieceText Heart = new(
        new Phrase("Neon Heart", "霓虹爱心"),
        new Phrase("A neon sign of a heart inside a heart.", "大爱心套小爱心的霓虹灯牌。"));

    public static readonly PieceText Moon = new(
        new Phrase("Neon Moon and Cloud", "霓虹月亮和云"),
        new Phrase("A neon sign of a crescent moon with a cloud and stars.", "弯月、云朵和星星的霓虹灯牌。"));

    public static readonly PieceText Bolt = new(
        new Phrase("Neon Lightning", "霓虹闪电"),
        new Phrase("A neon sign of a lightning bolt.", "闪电形状的霓虹灯牌。"));

    public static readonly PieceText Cat = new(
        new Phrase("Neon Cat", "霓虹猫咪"),
        new Phrase("A neon sign of a cat.", "猫咪形状的霓虹灯牌。"));

    public static readonly PieceText Ramen = new(
        new Phrase("Neon Noodle Bowl", "霓虹面碗"),
        new Phrase("A neon sign of a hot bowl of noodles with chopsticks.", "一碗热腾腾的面和一双筷子的霓虹灯牌。"));

    public static readonly PieceText Arrow = new(
        new Phrase("Marquee Arrow", "灯泡箭头招牌"),
        new Phrase("A metal arrow lined with bulbs that light up one after another.", "镶着一圈灯泡的金属箭头，灯泡会依次亮起。"));

    public static readonly PieceText Birch = new(
        new Phrase("Birch Twig Tree", "白桦树灯"),
        new Phrase("A small birch tree in a pot with a light on every twig.", "花盆里的小白桦树，每根枝条上都有小灯。"));

    public static readonly PieceText Jars = new(
        new Phrase("Firefly Jars", "萤火虫罐"),
        new Phrase("Glass jars on a crate, with small lights inside like fireflies.", "木箱上放着几个玻璃罐，里面的小灯像萤火虫。"));

    public static readonly PieceText MoonLamp = new(
        new Phrase("Moon Lamp", "月球灯"),
        new Phrase("A glowing moon on a wooden stand.", "木架上的一颗发光的月球。"));

    public static readonly PieceText Lava = new(
        new Phrase("Floor Lava Lamp", "落地熔岩灯"),
        new Phrase("A tall lava lamp. The blobs rise and sink slowly.", "高高的熔岩灯，里面的蜡团慢慢浮起又落下。"));

    public static readonly PieceText Paper = new(
        new Phrase("Paper Floor Lamp", "落地纸灯"),
        new Phrase("A tall paper lamp in a wooden frame with a soft light.", "木框的高纸灯，光线柔和。"));

    public static readonly PieceText StarLantern = new(
        new Phrase("Star Lantern", "星星吊灯"),
        new Phrase("A glass star that hangs from the ceiling. You need the Floor Plan mod to put it there.", "挂在天花板上的玻璃星星灯。需要 Floor Plan 模组才能挂上去。"));

    public static readonly PieceText StarHook = new(
        new Phrase("Star Wall Lantern", "星星壁灯"),
        new Phrase("A glass star that hangs from a hook on the wall.", "挂在墙上挂钩下的玻璃星星灯。"));

    /// <summary>The parts of a light the player can color, as the color picker names them.</summary>
    public static class Parts
    {
        public static readonly Phrase Wire = new("Wire", "灯线");
        public static readonly Phrase Cord = new("Cord", "电线");
        public static readonly Phrase Sockets = new("Sockets", "灯座");
        public static readonly Phrase CapsAndTassels = new("Caps and tassels", "盖子和流苏");
        public static readonly Phrase Rod = new("Rod", "横杆");
        public static readonly Phrase Net = new("Net", "网线");
        public static readonly Phrase Stems = new("Stems", "辣椒蒂");
        public static readonly Phrase PhotoFrames = new("Photo frames", "相框");
        public static readonly Phrase Vine = new("Vine", "藤条");
        public static readonly Phrase Leaves = new("Leaves", "叶子");
        public static readonly Phrase EndCaps = new("End caps", "端盖");
        public static readonly Phrase Channel = new("Channel", "灯槽");
        public static readonly Phrase Frame = new("Frame", "边框");
        public static readonly Phrase Edges = new("Edges", "边缘");
        public static readonly Phrase Rings = new("Rings", "圆环");
        public static readonly Phrase Clips = new("Clips", "卡扣");
        public static readonly Phrase Cable = new("Cable", "电线");
        public static readonly Phrase Stand = new("Stand", "支架");
        public static readonly Phrase Backboard = new("Backboard", "背板");
        public static readonly Phrase Rim = new("Rim", "边框");
        public static readonly Phrase Face = new("Face", "正面");
        public static readonly Phrase Bark = new("Bark", "树皮");
        public static readonly Phrase Pot = new("Pot", "花盆");
        public static readonly Phrase Lids = new("Lids", "盖子");
        public static readonly Phrase Crate = new("Crate", "木箱");
        public static readonly Phrase BaseAndCap = new("Base and cap", "底座和顶盖");
        public static readonly Phrase Fittings = new("Fittings", "金属配件");
    }

    /// <summary>Why a list of item id:count pairs cannot be read. Each fills a slot in a line below.</summary>
    public static class ListProblems
    {
        public static readonly Phrase Empty = new("it lists no materials", "清单里没有材料");

        /// <summary>{0} is the pair as written.</summary>
        public static readonly Phrase NotAPair = new("'{0}' is not written as item id:count", "「{0}」没有写成「物品编号:数量」");

        /// <summary>{0} is the pair as written, {1} the most of one material.</summary>
        public static readonly Phrase OutOfRange = new("'{0}' needs an item id above 0 and a count from 1 to {1}", "「{0}」的物品编号要大于 0，数量要在 1 到 {1} 之间");

        /// <summary>{0} is the item id, {1} how many the list has in all, {2} the most of one material.</summary>
        public static readonly Phrase TooManyOfOne = new("item {0} is listed {1} times, more than {2}", "物品 {0} 一共列了 {1} 个，超过了 {2} 个");

        /// <summary>{0} is how many different materials the list has, {1} the most a recipe can show.</summary>
        public static readonly Phrase TooManyKinds = new("it lists {0} different materials, more than the {1} a recipe can show", "清单里有 {0} 种材料，超过了配方能显示的 {1} 种");
    }

    /// <summary>Mod Manager's notes on a piece's Materials setting when the piece can't use the list.</summary>
    public static class MaterialsNotes
    {
        public static readonly Phrase Empty = new("The list is empty, so the piece keeps its default materials.", "材料清单是空的，这件灯饰会改用默认材料。");

        /// <summary>{0} is why, from <see cref="ListProblems"/>.</summary>
        public static readonly Phrase Unreadable = new("The list cannot be read ({0}), so the piece keeps its default materials.", "这份清单无法读取（{0}），这件灯饰会改用默认材料。");

        /// <summary>{0} is the item id.</summary>
        public static readonly Phrase NoSuchItem = new("The game has no item {0}, so the piece keeps its default materials.", "游戏里没有物品 {0}，这件灯饰会改用默认材料。");

        /// <summary>{0} is what the other recipe makes.</summary>
        public static readonly Phrase RecipeUses = new(
            "The game's {0} recipe takes exactly these materials. Two recipes cannot take the same materials, so this piece keeps its default materials.",
            "游戏里{0}的配方用的正是这些材料。两个配方不能用完全相同的材料，这件灯饰会改用默认材料。");

        public static readonly Phrase SomeRecipeUses = new(
            "A recipe the game already has takes exactly these materials. Two recipes cannot take the same materials, so this piece keeps its default materials.",
            "游戏里已有配方用的正是这些材料。两个配方不能用完全相同的材料，这件灯饰会改用默认材料。");

        /// <summary>{0} is the other piece.</summary>
        public static readonly Phrase OtherDefault = new(
            "These are the {0}'s default materials, which it keeps in case its own list cannot be used. Two recipes cannot take the same materials, so this piece keeps its default materials.",
            "这是{0}的默认材料，要留给它备用。两个配方不能用完全相同的材料，这件灯饰会改用默认材料。");

        /// <summary>{0} is the other piece.</summary>
        public static readonly Phrase OtherUses = new(
            "The {0} already takes exactly these materials. Two recipes cannot take the same materials, so this piece keeps its default materials.",
            "{0}已经用了完全相同的材料。两个配方不能用完全相同的材料，这件灯饰会改用默认材料。");
    }

    /// <summary>Mod Manager's notes on a piece's Returns setting.</summary>
    public static class ReturnsNotes
    {
        /// <summary>{0} is why, from <see cref="ListProblems"/>.</summary>
        public static readonly Phrase Unreadable = new("The list cannot be read ({0}), so taking the piece down gives back its Return percent share.", "这份清单无法读取（{0}），拆除时改按「Return percent」返还。");

        /// <summary>{0} is the item id.</summary>
        public static readonly Phrase NoSuchItem = new("The game has no item {0}, so taking the piece down gives back its Return percent share.", "游戏里没有物品 {0}，拆除时改按「Return percent」返还。");

        /// <summary>Under a blank Returns. {0} is the Return percent.</summary>
        public static readonly Phrase Blank = new("Follows Return percent: {0}% of the materials.", "按「Return percent」返还材料的 {0}%。");
    }
}

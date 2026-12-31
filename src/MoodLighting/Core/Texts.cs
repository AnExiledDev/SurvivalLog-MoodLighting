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

    public static class Fairy
    {
        public static readonly Phrase Name = new("Fairy Lights", "小灯串");
        public static readonly Phrase Description = new("Tiny bulbs on a thin wire, hung in loops along the wall.", "细铜线上的小灯泡，一圈圈挂在墙上。");
    }

    public static class Globe
    {
        public static readonly Phrase Name = new("Globe String Lights", "圆球灯串");
        public static readonly Phrase Description = new("Round glass bulbs on a cord, like the ones over a patio.", "电线上挂着圆形玻璃灯泡，像露台上常见的那种。");
    }

    public static class Edison
    {
        public static readonly Phrase Name = new("Cafe Bulbs", "咖啡馆灯泡");
        public static readonly Phrase Description = new("Old-style bulbs with a glowing wire inside, in brass sockets.", "老式灯泡，能看见里面发光的灯丝，配黄铜灯座。");
    }

    public static class Classic
    {
        public static readonly Phrase Name = new("Classic Holiday Lights", "经典节日彩灯");
        public static readonly Phrase Description = new("Big colored bulbs on a green cord. The colors take turns.", "绿色电线上的大彩灯，几种颜色轮流亮。");
    }

    public static class Lanterns
    {
        public static readonly Phrase Name = new("Paper Lantern String", "纸灯笼串");
        public static readonly Phrase Description = new("A row of round paper lanterns with tassels.", "一排带流苏的圆形纸灯笼。");
    }

    public static class Icicle
    {
        public static readonly Phrase Name = new("Icicle Lights", "冰柱灯");
        public static readonly Phrase Description = new("Strings of cold white bulbs that hang down like icicles.", "一条条冷白色的小灯垂下来，像冰柱一样。");
    }

    public static class Curtain
    {
        public static readonly Phrase Name = new("Curtain Lights", "窗帘灯");
        public static readonly Phrase Description = new("A rod with many thin strings of lights that hang to cover the wall.", "一根横杆上垂下许多细灯串，铺满一面墙。");
    }

    public static class Net
    {
        public static readonly Phrase Name = new("Net Lights", "网灯");
        public static readonly Phrase Description = new("A net of cord with a colored bulb at every knot.", "电线织成的网，每个结上都有一颗彩灯。");
    }

    public static class Stars
    {
        public static readonly Phrase Name = new("Star String Lights", "星星灯串");
        public static readonly Phrase Description = new("Small glowing stars on a cord.", "电线上挂着一颗颗发光的小星星。");
    }

    public static class Chili
    {
        public static readonly Phrase Name = new("Chili Pepper Lights", "辣椒灯串");
        public static readonly Phrase Description = new("A string of red chili peppers that light up.", "一串会发光的红辣椒。");
    }

    public static class Photos
    {
        public static readonly Phrase Name = new("Photo Clip Lights", "照片夹灯串");
        public static readonly Phrase Description = new("Little photos clipped to a wire of warm bulbs.", "暖光小灯串上夹着几张小照片。");
    }

    public static class Ivy
    {
        public static readonly Phrase Name = new("Ivy Garland Lights", "常春藤灯串");
        public static readonly Phrase Description = new("A leafy vine with small lights between the leaves.", "叶子间藏着小灯的常春藤。");
    }

    public static class Strip
    {
        public static readonly Phrase Name = new("LED Strip", "LED 灯带");
        public static readonly Phrase Description = new("A straight LED bar with colors that move along it.", "一条直的 LED 灯带，颜色会沿着它流动。");
    }

    public static class Infinity
    {
        public static readonly Phrase Name = new("Infinity Mirror", "无限镜");
        public static readonly Phrase Description = new("A framed mirror with rings of light that seem to go on forever.", "带框的镜子，里面一圈圈的光好像没有尽头。");
    }

    public static class Hex
    {
        public static readonly Phrase Name = new("Hex Light Panels", "六边形灯板");
        public static readonly Phrase Description = new("Six-sided panels that glow, set together like a honeycomb.", "会发光的六边形灯板，像蜂窝一样拼在一起。");
    }

    public static class Halo
    {
        public static readonly Phrase Name = new("Halo Rings", "光环灯");
        public static readonly Phrase Description = new("Two rings of light, one big and one small.", "一大一小两个发光圆环。");
    }

    public static class Rope
    {
        public static readonly Phrase Name = new("Rope Light Wave", "波浪灯管");
        public static readonly Phrase Description = new("A bendy light tube pinned to the wall in a wave.", "软灯管弯成波浪形固定在墙上。");
    }

    public static class Bar
    {
        public static readonly Phrase Name = new("Corner Light Bar", "落地灯条");
        public static readonly Phrase Description = new("A tall thin light bar on a stand. Good for a corner.", "细高的立式灯条，适合放在墙角。");
    }

    public static class Heart
    {
        public static readonly Phrase Name = new("Neon Heart", "霓虹爱心");
        public static readonly Phrase Description = new("A neon sign of a heart inside a heart.", "大爱心套小爱心的霓虹灯牌。");
    }

    public static class Moon
    {
        public static readonly Phrase Name = new("Neon Moon and Cloud", "霓虹月亮和云");
        public static readonly Phrase Description = new("A neon sign of a crescent moon with a cloud and stars.", "弯月、云朵和星星的霓虹灯牌。");
    }

    public static class Bolt
    {
        public static readonly Phrase Name = new("Neon Lightning", "霓虹闪电");
        public static readonly Phrase Description = new("A neon sign of a lightning bolt.", "闪电形状的霓虹灯牌。");
    }

    public static class Cat
    {
        public static readonly Phrase Name = new("Neon Cat", "霓虹猫咪");
        public static readonly Phrase Description = new("A neon sign of a cat.", "猫咪形状的霓虹灯牌。");
    }

    public static class Ramen
    {
        public static readonly Phrase Name = new("Neon Noodle Bowl", "霓虹面碗");
        public static readonly Phrase Description = new("A neon sign of a hot bowl of noodles with chopsticks.", "一碗热腾腾的面和一双筷子的霓虹灯牌。");
    }

    public static class Arrow
    {
        public static readonly Phrase Name = new("Marquee Arrow", "灯泡箭头招牌");
        public static readonly Phrase Description = new("A metal arrow lined with bulbs that light up one after another.", "镶着一圈灯泡的金属箭头，灯泡会依次亮起。");
    }

    public static class Birch
    {
        public static readonly Phrase Name = new("Birch Twig Tree", "白桦树灯");
        public static readonly Phrase Description = new("A small birch tree in a pot with a light on every twig.", "花盆里的小白桦树，每根枝条上都有小灯。");
    }

    public static class Jars
    {
        public static readonly Phrase Name = new("Firefly Jars", "萤火虫罐");
        public static readonly Phrase Description = new("Glass jars on a crate, with small lights inside like fireflies.", "木箱上放着几个玻璃罐，里面的小灯像萤火虫。");
    }

    public static class MoonLamp
    {
        public static readonly Phrase Name = new("Moon Lamp", "月球灯");
        public static readonly Phrase Description = new("A glowing moon on a wooden stand.", "木架上的一颗发光的月球。");
    }

    public static class Lava
    {
        public static readonly Phrase Name = new("Floor Lava Lamp", "落地熔岩灯");
        public static readonly Phrase Description = new("A tall lava lamp. The blobs rise and sink slowly.", "高高的熔岩灯，里面的蜡团慢慢浮起又落下。");
    }

    public static class Paper
    {
        public static readonly Phrase Name = new("Paper Floor Lamp", "落地纸灯");
        public static readonly Phrase Description = new("A tall paper lamp in a wooden frame with a soft light.", "木框的高纸灯，光线柔和。");
    }

    public static class StarLantern
    {
        public static readonly Phrase Name = new("Star Lantern", "星星吊灯");
        public static readonly Phrase Description = new("A glass star that hangs from the ceiling. You need the Floor Plan mod to put it there.", "挂在天花板上的玻璃星星灯。需要 Floor Plan 模组才能挂上去。");
    }

    public static class StarHook
    {
        public static readonly Phrase Name = new("Star Wall Lantern", "星星壁灯");
        public static readonly Phrase Description = new("A glass star that hangs from a hook on the wall.", "挂在墙上挂钩下的玻璃星星灯。");
    }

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

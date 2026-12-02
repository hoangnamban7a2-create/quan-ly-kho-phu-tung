namespace AutoPartsManagement.Data.Seed;

/// <summary>
/// Ảnh của phụ tùng mẫu (file nằm trong web/wwwroot/uploads/products, đã có trong git).
/// Dùng khi tạo database mới (vd trên hosting): phụ tùng nào chưa có ảnh thì gắn ảnh theo mã phụ tùng.
/// </summary>
internal static class ProductImages
{
    public static readonly IReadOnlyDictionary<string, string> ByPartNumber = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["04465-0D020"] = "/uploads/products/ab3fdb03798447df8d98af04d641ead2.png",
        ["09.A968.11"] = "/uploads/products/5a0b2994723544c28748af4081ac1d18.png",
        ["104210-3470"] = "/uploads/products/eb10ad759a5e47938c28bbdb798edb84.jpg",
        ["12342 XV"] = "/uploads/products/1f685b16a6dd4b9395388dfeca563c61.jpg",
        ["185/60R15 88H XM2+"] = "/uploads/products/7c329d5d0fbc4916a64bc8853e862d25.png",
        ["333338-KYB"] = "/uploads/products/12dddd9afcf54811991e85949fb34803.png",
        ["344455-KYB"] = "/uploads/products/c9166ef72e2a4b9cadd779cd2d3f7b52.png",
        ["48632-26010"] = "/uploads/products/5dfabfc9c89d40fe8559c7c612d726a2.png",
        ["5408450PK"] = "/uploads/products/d34ce6e3a4654444b5683298e86fd799.png",
        ["55D23L"] = "/uploads/products/7fd52c07895c4b3086136cb35a6675f8.png",
        ["56101-0D380"] = "/uploads/products/bc3f2401a228454ca7874b4aacf8c25d.png",
        ["665021JAPAN"] = "/uploads/products/86feae348f544a39b3e11575de9a4497.png",
        ["81551-0D430"] = "/uploads/products/93c7aec04f864ffb92c27e9c570bb78e.png",
        ["81730-52100"] = "/uploads/products/7c0a95c338474c8797a9eb60497811de.png",
        ["87910-0D740"] = "/uploads/products/23c548f1eec148bca6b8c031ba26f1bd.png",
        ["90915-YZZE1"] = "/uploads/products/861afe4c77d44a4f8699616fa149d597.png",
        ["ADEAZ-4004"] = "/uploads/products/21a067dda58f4c9aa3d774d4810c29a5.jpg",
        ["AR24U"] = "/uploads/products/fcbd75c640e1494a87dcc6e39c4d5bec.png",
        ["ATFDVI4S"] = "/uploads/products/2611696533524a119eef993a039a7bfa.png",
        ["BJS7-34-156A"] = "/uploads/products/ef4056f0eacb4e0c99752d413c85089e.jpg",
        ["CTX-106A"] = "/uploads/products/d7b6f28017f04af18dc8d275f5af6448.png",
        ["CTX-160A"] = "/uploads/products/ce2542846eef400ab157b73c4662da0b.png",
        ["CTX-175A"] = "/uploads/products/dce006cfb503400e83b8eaec24c43225.png",
        ["D-0034"] = "/uploads/products/e7365e8596d44bb3822deb22265961c9.png",
        ["D-2228"] = "/uploads/products/d3a6efa1993a40baa1c50da56fd9ea74.png",
        ["D-6161"] = "/uploads/products/4e677cf4fe2b4551a356c10077b1ff24.png",
        ["D-6168"] = "/uploads/products/16caf8205a5546e296f7d89436222c0c.png",
        ["DTX-136"] = "/uploads/products/09ccdbb3cb5a452e922abf7e0f3b50db.webp",
        ["EMTT-0015"] = "/uploads/products/f2398786de1d437699af734e3bb1524b.png",
        ["F026400358"] = "/uploads/products/b2457d6cb7804eb3972c8a6a957f89dc.png",
        ["GSL57594P"] = "/uploads/products/40f0085345d5496bbcaa63ae03db458d.png",
        ["HUBT-0004A"] = "/uploads/products/ffc9b25e061e4b279076a71d0753b147.png",
        ["IK20TT"] = "/uploads/products/b60af50623134193925c882e069b889a.png",
        ["ILKAR7B11"] = "/uploads/products/8f49698485794a7289f0393d5f3adb3d.jpg",
        ["JRST-4003"] = "/uploads/products/421b3f4e82ad414b8fabdcc54f53b677.png",
        ["LCPM20A4LG"] = "/uploads/products/3cd007462d78405a9a3825519989a933.png",
        ["S4-005"] = "/uploads/products/83fa1995280340ee97fad1b20953f1e7.webp",
        ["SCPM50A1LB"] = "/uploads/products/a27b673462474c5ca96caefa5f726bf3.png",
        ["SCPM50A1LPK"] = "/uploads/products/60fef3f5d4684c4a87fbee2eb6f7bed6.png",
        ["VGH-5001"] = "/uploads/products/82c3570e8e974065a4bb44b26d4696ae.png",
        ["WPT-111V"] = "/uploads/products/bb8d4a887bde43cdb3f071ca359c774d.jpg",
        ["WPT-190"] = "/uploads/products/0bca05c6c28e4ab7afd5c54bb6b754a4.jpg",
    };
}

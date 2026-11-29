namespace VeBinhCoThach.Gameplay
{
    public static class DefenderRoster
    {
        public static string Id(DefenderKind kind)=>kind==DefenderKind.Archer?"archer":(int)kind==1?"hoatinh":(int)kind==2?"frost":"lightning";
        public static string Name(DefenderKind kind)=>kind==DefenderKind.Archer?"Cung thủ Gió":(int)kind==1?"Hỏa Tinh":(int)kind==2?"Băng Lam":"Lôi Vũ";
        public static string Skill(DefenderKind kind)=>kind==DefenderKind.Archer?"Liên Xạ trên không":(int)kind==1?"Hỏa Tâm Bộc Phá":(int)kind==2?"Bão Tuyết Xoáy":"Lôi Vân";
    }
}

using ModShardLauncher;
using ModShardLauncher.Mods;
namespace StoneshardMarathon
{
    public class StoneshardMarathon : Mod
    {
        public override string Author => "olih";
        public override string Name => "marathon";
        public override string Description => "Stoneshard as a marathon, not as a sprint";
        public override string Version => "1.0.0.0";
        public override string TargetVersion => "0.8.2.10";

        public override void PatchMod()
        {
            XpDistribution();
            EquipementPrice();
            DungeonResetTime();
            SecretRoomChance();
        }

        public static void EquipementPrice()
        {
            // Thanks to the discord 
            Msl.LoadGML("gml_Object_o_NPC_Create_0")
                .MatchFrom("Weapon_SP_Mod")
                .ReplaceBy("Weapon_SP_Mod = 4;")
                .Save();
            Msl.LoadGML("gml_Object_o_NPC_Create_0")
                .MatchFrom("Armor_SP_Mod")
                .ReplaceBy("Armor_SP_Mod = 4;")
                .Save();
            Msl.LoadGML("gml_Object_o_NPC_Create_0")
                .MatchFrom("Jewelry_SP_Mod")
                .ReplaceBy("Jewelry_SP_Mod = 4;")
                .Save();
        }
        static private void DungeonResetTime()
        {
            // Stolen from speedshard
            Msl.LoadGML("gml_GlobalScript_scr_dungeon_reset_time")
                .MatchFrom("var resetTime =")
                .InsertBelow("var resetTime = 3 * resetTime;")
                .Save();
        }
        static private void SecretRoomChance()
        {
            Msl.LoadGML("gml_GlobalScript_scr_dungeonHasSecretRoom")
                .MatchAll()
                .ReplaceBy(@"function scr_dungeonHasSecretRoom(arg0)
                                {
                                    if (global.forceSecret)
                                        return true;
   
                                    return bool(scr_chance_value(15));
                                }")
                .Save();
        }

        public static void XpDistribution()
        {
            // Got the code location from speedshard, then I was helped
            // by Gemini
            Msl.LoadAssemblyAsString("gml_Object_o_player_Step_0")
                .MatchFromUntil("pushi.e 250", "pop.v.v self.max_xp")
                .ReplaceBy(
                    "pushloc.v local._lvl\n" +
                    "pushi.e 11\n" +
                    "add.i.v\n" +
                    "pushi.e 25\n" +
                    "mul.i.v\n" +
                    "pushloc.v local._lvl\n" +
                    "mul.v.v\n" +
                    "pop.v.v self.max_xp"
                )
                .Save();
        }
    }
}

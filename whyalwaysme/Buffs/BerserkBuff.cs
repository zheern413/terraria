using Terraria;
using Terraria.ModLoader;

namespace whyalwaysme.Buffs
{
    public class BerserkBuff : ModBuff
    {
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetAttackSpeed(DamageClass.Melee) += 0.35f;

            var modPlayer = player.GetModPlayer<Players.RagePlayer>();
            modPlayer.berserk = true;
        }
    }
}

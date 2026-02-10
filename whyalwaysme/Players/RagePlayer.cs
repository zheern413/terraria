
using Terraria;
using Terraria.ModLoader;

namespace whyalwaysme.Players
{
    public class RagePlayer : ModPlayer
    {
        public int rage = 0;
        public const int MaxRage = 100;

        public int rageCooldown = 0;
        public bool berserk = false;

        public override void ResetEffects()
        {
            if (rageCooldown > 0)
                rageCooldown--;
        }

        public void AddRage(int amount)
        {
            if (berserk || rageCooldown > 0)
                return;

            rage += amount;

            if (rage > MaxRage)
                rage = MaxRage;

            if (rage >= MaxRage)
            {
                rage = 0;
                berserk = true;

                Player.AddBuff(
                    ModContent.BuffType<Buffs.BerserkBuff>(),
                    15 * 60
                );
            }
        }

        public override void UpdateDead()
        {
            berserk = false;
            rage = 0;
            rageCooldown = 0;
        }

        public override void PostUpdate()
        {
            if (!Player.HasBuff(ModContent.BuffType<Buffs.BerserkBuff>()))
            {
                if (berserk)
                {
                    berserk = false;
                    rageCooldown = 30 * 60;
                }
            }
        }
    }
}

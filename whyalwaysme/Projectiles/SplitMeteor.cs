using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace whyalwaysme.Projectiles
{
    public class SplitMeteor : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;

            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            Projectile.rotation += 0.3f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            int colorType = (int)Projectile.ai[0];

            switch (colorType)
            {
                case 0: // 红
                    target.AddBuff(BuffID.Daybreak, 240);
                    break;

                case 1: // 绿
                    int heal = (int)(damageDone * 0.075f);
                    player.statLife += heal;
                    player.HealEffect(heal);
                    break;

                case 2: // 蓝
                    target.AddBuff(BuffID.Frostburn, 180);
                    break;
            }
        }

        // 不同贴图绘制
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = null;
            int type = (int)Projectile.ai[0];

            if (type == 0)
                texture = ModContent.Request<Texture2D>("whyalwaysme/Projectiles/SplitMeteor_Red").Value;

            if (type == 1)
                texture = ModContent.Request<Texture2D>("whyalwaysme/Projectiles/SplitMeteor_Green").Value;

            if (type == 2)
                texture = ModContent.Request<Texture2D>("whyalwaysme/Projectiles/SplitMeteor_Blue").Value;

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor,
                Projectile.rotation,
                texture.Size() / 2,
                1f,
                SpriteEffects.None,
                0
            );

            return false;
        }
    }
}

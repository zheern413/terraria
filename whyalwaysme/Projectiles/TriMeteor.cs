using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using whyalwaysme.Players;

namespace whyalwaysme.Projectiles
{
    public class TriMeteor : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;

            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = true;
        }

        public override void AI()
        {
            // 旋转效果
            Projectile.rotation += 0.2f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            RagePlayer ragePlayer = player.GetModPlayer<RagePlayer>();

            int colorType = (int)Projectile.ai[0];

            // 10% 回怒气
            if (Main.rand.NextBool(10))
                ragePlayer.AddRage(Main.rand.Next(1, 3));

            // 不同颜色效果
            switch (colorType)
            {
                case 0: // 红
                    target.AddBuff(BuffID.OnFire, 180);
                    break;

                case 1: // 绿
                    int heal = damageDone / 12;
                    player.statLife += heal;
                    player.HealEffect(heal);
                    break;

                case 2: // 蓝
                    target.AddBuff(BuffID.Frostburn, 180);
                    break;
            }
        }

        public override void Kill(int timeLeft)
        {
            // 分裂8个子流星
            for (int i = 0; i < 8; i++)
            {
                Vector2 velocity = new Vector2(
                    Main.rand.NextFloat(-4, 4),
                    Main.rand.NextFloat(-4, 4)
                );

                Projectile.NewProjectile(
                    Projectile.GetSource_Death(),
                    Projectile.Center,
                    velocity,
                    ModContent.ProjectileType<SplitMeteor>(),
                    Projectile.damage / 2,
                    0,
                    Projectile.owner,
                    Projectile.ai[0] // 继承颜色
                );
            }

            // 爆炸粒子
            for (int i = 0; i < 20; i++)
            {
                Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Torch,
                    Main.rand.NextFloat(-3, 3),
                    Main.rand.NextFloat(-3, 3)
                );
            }
        }

        // 根据颜色绘制不同贴图
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = null;
            int type = (int)Projectile.ai[0];

            if (type == 0)
                texture = ModContent.Request<Texture2D>("whyalwaysme/Projectiles/TriMeteor_Red").Value;

            if (type == 1)
                texture = ModContent.Request<Texture2D>("whyalwaysme/Projectiles/TriMeteor_Green").Value;

            if (type == 2)
                texture = ModContent.Request<Texture2D>("whyalwaysme/Projectiles/TriMeteor_Blue").Value;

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

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;

using whyalwaysme.Players;
using whyalwaysme.Projectiles;

namespace whyalwaysme.Items.Weapons
{
    public class FirstBlade : ModItem
    {
        public override void SetStaticDefaults()
        {
            // 注册13帧动画
            Main.RegisterItemAnimation(
                Item.type,
                new DrawAnimationVertical(4, 14)
            );

            // 允许世界中动画
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 170;
            Item.DamageType = DamageClass.Melee;

            Item.width = 60;
            Item.height = 60;

            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;

            Item.knockBack = 9.5f;
            Item.crit = 5;

            Item.value = Item.buyPrice(0, 5);
            Item.rare = ItemRarityID.Yellow;

            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            Item.noMelee = false;
            Item.noUseGraphic = false;
        }

        // 控制是否播放动画
        public override void UpdateInventory(Player player)
        {
            RagePlayer ragePlayer = player.GetModPlayer<RagePlayer>();

            // 普通状态：锁定在第0帧
            if (!ragePlayer.berserk)
            {
                Main.itemAnimations[Item.type].Frame = 1;
                Main.itemAnimations[Item.type].FrameCounter = 1;
            }
        }

        // 使用时召唤流星
        public override bool? UseItem(Player player)
        {
            Vector2 targetPos = Main.MouseWorld;

            for (int i = 0; i < 3; i++)
            {
                float spawnX = targetPos.X + Main.rand.Next(-500, 500);
                float spawnY = targetPos.Y - Main.rand.Next(600, 800);

                Vector2 spawnPos = new Vector2(spawnX, spawnY);

                Vector2 finalTarget = targetPos + new Vector2(
                    Main.rand.Next(-60, 60),
                    Main.rand.Next(-60, 60)
                );

                Vector2 direction = finalTarget - spawnPos;

                if (direction.Length() < 1f)
                    direction = Vector2.UnitY;

                direction.Normalize();
                direction *= Main.rand.NextFloat(12f, 16f);

                int colorType = Main.rand.Next(3);

                Projectile.NewProjectile(
                    player.GetSource_ItemUse(Item),
                    spawnPos,
                    direction,
                    ModContent.ProjectileType<TriMeteor>(),
                    Main.rand.Next(10, 50),
                    0,
                    player.whoAmI,
                    colorType
                );
            }

            return true;
        }

        // 剑命中效果
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            RagePlayer ragePlayer = player.GetModPlayer<RagePlayer>();

            target.defense = Math.Max(0, target.defense - 1);

            ragePlayer.AddRage(1);

            if (!ragePlayer.berserk)
            {
                int heal = Main.rand.Next(1, 71);
                player.statLife += heal;
                player.HealEffect(heal);
            }
        }
    }
}

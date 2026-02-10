using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.GameContent;

using whyalwaysme.Players;

namespace whyalwaysme.UI
{
    public class RageBarUI : ModSystem
    {
        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            if (player == null || !player.active)
                return;

            RagePlayer ragePlayer = player.GetModPlayer<RagePlayer>();

            // 测试用：如果没有怒气也显示（方便调试）
            int rage = ragePlayer.rage;
            int maxRage = 100;  // 先写死，确保UI能显示

            float percent = rage / (float)maxRage;
            percent = MathHelper.Clamp(percent, 0f, 1f);

            // UI位置（屏幕左上）
            Vector2 position = new Vector2(300, 100);

            int width = 200;
            int height = 20;

            // 背景
            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                new Rectangle((int)position.X, (int)position.Y, width, height),
                Color.Black * 0.6f
            );

            // 怒气条
            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                new Rectangle((int)position.X, (int)position.Y, (int)(width * percent), height),
                Color.Red
            );

            // 文字
            string text = $"Rage: {rage}/{maxRage}";
            Vector2 textSize = FontAssets.MouseText.Value.MeasureString(text);

            Vector2 textPos = new Vector2(
                position.X + width / 2 - textSize.X / 2,
                position.Y - 22
            );

            Utils.DrawBorderString(spriteBatch, text, textPos, Color.White);
        }
    }
}

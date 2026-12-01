using System;
using System.Linq;
using Terraria;
using Terraria.Enums;
using Terraria.DataStructures;
using Terraria.ObjectData;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaCells.Common.Configs;

namespace TerrariaCells.Common.GlobalTiles
{
    public class VanillaReworksGlobalTile : GlobalTile
    {
        public override void SetStaticDefaults()
        {
            TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.Timers, 0));
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.None, 0, 0);
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.AnchorInvalidTiles = null;
            TileObjectData.addTile(TileID.Timers);
        }
        public override void Load()
        {
            On_Projectile.ExplodeTiles += On_Projectile_ExplodeTiles;
        	On_WorldGen.Check1x1 += On_WorldGen_Check1x1;
        }

        public override void Unload()
		{
			On_Projectile.ExplodeTiles -= On_Projectile_ExplodeTiles;
            On_WorldGen.Check1x1 -= On_WorldGen_Check1x1;
		}

        private static void On_WorldGen_Check1x1(On_WorldGen.orig_Check1x1 orig, int x, int y, int type)
        {
            //Something something bad practice
            //Look for some reason tile FRAMING can KILL TILES, INDEPENDANTLY of their assigned tile anchors
            //This has been driving me crazy for the past HOUR
            if(type == TileID.Timers) return;
            orig.Invoke(x, y, type);
        }

		// Prevent explosions from destroying tiles
		private void On_Projectile_ExplodeTiles(On_Projectile.orig_ExplodeTiles orig, Projectile self, Vector2 compareSpot, int radius, int minI, int maxI, int minJ, int maxJ, bool wallSplode)
        {
			if (!DevConfig.Instance.PreventExplosionDamage)
			{
				orig.Invoke(self, compareSpot, radius, minI, maxI, minJ, maxJ, wallSplode);
			}
        }

		// Stop tiles from dropping any items when destroyed
		public override bool CanDrop(int i, int j, int type)
        {
			if (DevConfig.Instance.BuilderMode)
			{
				return base.CanDrop(i, j, type);
			}

            return false;
        }

		public override bool CanPlace(int i, int j, int type)
		{
			if (DevConfig.Instance.BuilderMode)
			{
				return base.CanPlace(i, j, type);
			}

			return false;
		}

		public override void KillTile(int i, int j, int typeT, ref bool fail, ref bool effectOnly, ref bool noItem)
		{
            if (TileID.Sets.CrackedBricks[typeT])
            {
                noItem = true;
                Tile tile2 = Framing.GetTileSafely(i, j);
                tile2.ClearTile();
                int fallType = (int)(typeT - 481 + 736);
                if (Main.netMode == NetmodeID.SinglePlayer)
                {
                    Projectile.NewProjectile(null, (float)(i * 16 + 8), (float)(j * 16 + 8), 0f, 0.41f, fallType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
                }
                else if (Main.netMode == NetmodeID.Server)
                {
                    int num24 = Projectile.NewProjectile(null, (float)(i * 16 + 8), (float)(j * 16 + 8), 0f, 0.41f, fallType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
                    Main.projectile[num24].netUpdate = true;
                }

                for (int nearbyCracked = 0; nearbyCracked < 8; nearbyCracked++)
                {
                    int nearbyCrackedX = i;
                    int nearbyCrackedY = j;
                    if (nearbyCracked == 0)
                    {
                        nearbyCrackedX--;
                    }
                    else if (nearbyCracked == 1)
                    {
                        nearbyCrackedX++;
                    }
                    else if (nearbyCracked == 2)
                    {
                        nearbyCrackedY--;
                    }
                    else if (nearbyCracked == 3)
                    {
                        nearbyCrackedY++;
                    }
                    else if (nearbyCracked == 4)
                    {
                        nearbyCrackedX--;
                        nearbyCrackedY--;
                    }
                    else if (nearbyCracked == 5)
                    {
                        nearbyCrackedX++;
                        nearbyCrackedY--;
                    }
                    else if (nearbyCracked == 6)
                    {
                        nearbyCrackedX--;
                        nearbyCrackedY++;
                    }
                    else if (nearbyCracked == 7)
                    {
                        nearbyCrackedX++;
                        nearbyCrackedY++;
                    }
                    Tile tile3 = Framing.GetTileSafely(nearbyCrackedX, nearbyCrackedY);
                    
                    if (TileID.Sets.CrackedBricks[tile3.TileType])
                    {
                        WorldGen.KillTile(nearbyCrackedX, nearbyCrackedY, false, false, true);
                    }
                }
            }
        }
	}
}

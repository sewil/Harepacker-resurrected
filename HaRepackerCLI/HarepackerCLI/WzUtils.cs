using MapleLib;
using MapleLib.WzLib;
using MapleLib.WzLib.Serializer;
using System.Runtime.CompilerServices;

namespace HarepackerCLI
{
    internal class WzUtils
    {
        public enum ItemTypes
        {
            ArmorHelm = 100,
            AccessoryFace = 101,
            AccessoryEye = 102,
            AccessoryEarring = 103,
            ArmorTop = 104,
            ArmorOverall = 105,
            ArmorBottom = 106,
            ArmorShoe = 107,
            ArmorGlove = 108,
            ArmorShield = 109,
            ArmorCape = 110,
            ArmorRing = 111,
            ArmorPendant = 112,
            Medal = 114,
            Weapon1hSword = 130,
            Weapon1hAxe = 131,
            Weapon1hMace = 132,
            WeaponDagger = 133,
            WeaponWand = 137,
            WeaponStaff = 138,
            Weapon2hSword = 140,
            Weapon2hAxe = 141,
            Weapon2hMace = 142,
            WeaponSpear = 143,
            WeaponPolearm = 144,
            WeaponBow = 145,
            WeaponCrossbow = 146,
            WeaponClaw = 147,
            WeaponSkillFX = 160,
            WeaponCash = 170,
            PetEquip = 180,
            PetSkills = 181,

            ItemPotion = 200,
            ItemSpecialPotion = 201, // Like drakes blood and poisonous mushroom
            ItemFood = 202,
            ItemReturnScroll = 203,
            ItemScroll = 204,
            ItemCure = 205,
            ItemArrow = 206,
            ItemStar = 207,
            ItemMegaPhone = 208,
            ItemWeather = 209,
            ItemSummonBag = 210,
            ItemPetTag = 211,
            ItemPetFood = 212,
            ItemMessageBox = 213,
            ItemMesoSack = 214,
            ItemJukebox = 215,
            ItemNote = 216,
            ItemTeleportRock = 217,
            ItemAPSPReset = 218,
            ItemMonsterBook = 238,

            Pet = 500,
            Cash = 501,
            SetupEventItem = 399,
            EtcMetal = 401,
            EtcMineral = 402,
            EtcEmote = 404,
            EtcCoupon = 405,
            EtcStorePermit = 406,
            EtcWaterOfLife = 407,
            EtcOmokSet = 408,
            EtcChocolate = 409,
            EtcEXPCoupon = 410,
            EtcGachaponTicket = 411,
            EtcSafetyCharm = 412,
            EtcForging = 413,
        }
        public static byte GetInventory(int itemid) => (byte)(itemid / 1000000);
        public static ItemTypes GetItemType(int itemid) => (ItemTypes)(itemid / 10000);
        public static string GetItemPath(int itemID, bool includeID = true)
        {
            string path = "";
            switch (GetInventory(itemID))
            {
                case 1:
                    switch (GetItemType(itemID))
                    {
                        case ItemTypes.ArmorHelm:
                            path = "Cap";
                            break;
                        case ItemTypes.AccessoryFace:
                        case ItemTypes.AccessoryEye:
                        case ItemTypes.AccessoryEarring:
                            path = "Accessory";
                            break;
                        case ItemTypes.ArmorTop:
                            path = "Coat";
                            break;
                        case ItemTypes.ArmorOverall:
                            path = "Longcoat";
                            break;
                        case ItemTypes.ArmorBottom:
                            path = "Pants";
                            break;
                        case ItemTypes.ArmorShoe:
                            path = "Shoes";
                            break;
                        case ItemTypes.ArmorGlove:
                            path = "Glove";
                            break;
                        case ItemTypes.ArmorShield:
                            path = "Shield";
                            break;
                        case ItemTypes.ArmorCape:
                            path = "Cape";
                            break;
                        case ItemTypes.ArmorRing:
                            path = "Ring";
                            break;
                        case ItemTypes.Weapon1hSword:
                        case ItemTypes.Weapon1hAxe:
                        case ItemTypes.Weapon1hMace:
                        case ItemTypes.WeaponDagger:
                        case ItemTypes.WeaponWand:
                        case ItemTypes.WeaponStaff:
                        case ItemTypes.Weapon2hSword:
                        case ItemTypes.Weapon2hAxe:
                        case ItemTypes.Weapon2hMace:
                        case ItemTypes.WeaponSpear:
                        case ItemTypes.WeaponPolearm:
                        case ItemTypes.WeaponBow:
                        case ItemTypes.WeaponCrossbow:
                        case ItemTypes.WeaponClaw:
                        case ItemTypes.WeaponSkillFX:
                        case ItemTypes.WeaponCash:
                            path = "Weapon";
                            break;
                        case ItemTypes.PetEquip:
                            path = "PetEquip";
                            break;
                        default:
                            break;
                    }
                    if (includeID) path += $"/{itemID.ToString().PadLeft(8, '0')}.img";
                    break;
                case 2:
                    path = $"Consume/{itemID.ToString().Substring(0, 3).PadLeft(4, '0')}.img";
                    if (includeID) path += $"/{itemID.ToString().PadLeft(8, '0')}";
                    break;
                case 3:
                    path = $"Install/{itemID.ToString().Substring(0, 3).PadLeft(4, '0')}.img";
                    if (includeID) path += $"/{itemID.ToString().PadLeft(8, '0')}";
                    break;
                case 4:
                    path = $"Etc/{itemID.ToString().Substring(0, 3).PadLeft(4, '0')}.img";
                    if (includeID) path += $"/{itemID.ToString().PadLeft(8, '0')}";
                    break;
                case 5:
                    path = $"Pet";
                    if (includeID) path += $"/{itemID}.img";
                    break;
                default:
                    break;
            }
            return path;
        }
        public static string GetItemStringDir(int itemID)
        {
            string path = "";
            switch (GetItemType(itemID))
            {
                case ItemTypes.ArmorHelm:
                    path = "Eqp/Cap";
                    break;
                case ItemTypes.AccessoryFace:
                case ItemTypes.AccessoryEye:
                case ItemTypes.AccessoryEarring:
                    path = "Eqp/Accessory";
                    break;
                case ItemTypes.ArmorTop:
                    path = "Eqp/Coat";
                    break;
                case ItemTypes.ArmorOverall:
                    path = "Eqp/Longcoat";
                    break;
                case ItemTypes.ArmorBottom:
                    path = "Eqp/Pants";
                    break;
                case ItemTypes.ArmorShoe:
                    path = "Eqp/Shoes";
                    break;
                case ItemTypes.ArmorGlove:
                    path = "Eqp/Glove";
                    break;
                case ItemTypes.ArmorShield:
                    path = "Eqp/Shield";
                    break;
                case ItemTypes.ArmorCape:
                    path = "Eqp/Cape";
                    break;
                case ItemTypes.ArmorRing:
                    path = "Eqp/Ring";
                    break;
                case ItemTypes.Weapon1hSword:
                case ItemTypes.Weapon1hAxe:
                case ItemTypes.Weapon1hMace:
                case ItemTypes.WeaponDagger:
                case ItemTypes.WeaponWand:
                case ItemTypes.WeaponStaff:
                case ItemTypes.Weapon2hSword:
                case ItemTypes.Weapon2hAxe:
                case ItemTypes.Weapon2hMace:
                case ItemTypes.WeaponSpear:
                case ItemTypes.WeaponPolearm:
                case ItemTypes.WeaponBow:
                case ItemTypes.WeaponCrossbow:
                case ItemTypes.WeaponClaw:
                case ItemTypes.WeaponSkillFX:
                case ItemTypes.WeaponCash:
                    path = "Eqp/Weapon";
                    break;
                case ItemTypes.PetEquip:
                    path = "Eqp/PetEquip";
                    break;
                case ItemTypes.Pet:
                    path = "Pet";
                    break;
                default:
                    switch (GetInventory(itemID))
                    {
                        case 2:
                            path = "Con";
                            break;
                        case 3:
                            path = "Ins";
                            break;
                        case 4:
                            path = "Etc";
                            break;
                        case 5:
                            path = "Cash";
                            break;
                        default:
                            break;
                    }
                    break;
            }
            return path;
        }
        public static void ParseWzFile(WzFile wzFile)
        {
            WzFileParseStatus parseStatus = wzFile.ParseWzFile();
            if (parseStatus != WzFileParseStatus.Success)
            {
                Console.WriteLine("Wz file parse error \"" + parseStatus.GetErrorDescription() + "\" at " + wzFile.FilePath);
                Environment.Exit(1);
            }
        }
    }
    public static class WzExtensions
    {
        public static WzObject GetNodeFromPath(this WzFileManager fm, string baseName, string path)
        {
            if (fm.IsPreBBDataWzFormat)
            {
                var wzf = fm.WzFileList.FirstOrDefault(i => i.Name == "Data.wz");
                if (wzf == null) return null;
                if (path.Contains(".img"))
                {
                    // Load img from file tree rather than from Data.wz
                    var des = new WzImgDeserializer(true);
                    string dataDir = Path.GetDirectoryName(wzf.FilePath) + "/" + baseName;
                    var imgPath = Path.Join((dataDir + "/" + path.Substring(0, path.IndexOf(".img") + 4)).Split('/'));
                    if (!File.Exists(imgPath)) return null;
                    var img = des.WzImageFromIMGFile(imgPath, wzf.WzIv, Path.GetFileName(imgPath), out bool spi);
                    if (!spi) return null;
                    if (!path.EndsWith(".img"))
                    {
                        string restPath = path.Substring(path.IndexOf(".img") + 5);
                        return img.GetNodeFromPath(restPath);
                    }
                    else return img;
                }
                else
                {
                    // Load directories and stuff from Data.wz
                    return wzf.GetNodeFromPath(path);
                }
            }
            else
            {
                var wzf = fm.WzFileList.FirstOrDefault(i => i.Name == baseName + ".wz");
                if (wzf == null) return null;
                return wzf.GetNodeFromPath(path);
            }
        }
        public static WzObject GetNodeFromPath(this WzObject obj, string path)
        {
            foreach (var subpath in path.Split("/"))
            {
                if (obj == null) return null;
                obj = obj[subpath];
            }
            return obj;
        }

        public static WzObject GetItem(this WzFileManager fm, int itemID)
        {
            byte inv = WzUtils.GetInventory(itemID);
            string itemPath = WzUtils.GetItemPath(itemID, true);
            if (inv == 1)
                return fm.GetNodeFromPath("Character", itemPath);
            else
                return fm.GetNodeFromPath("Item", itemPath);
        }

        public static string ToFilePath(string path)
        {
            return Path.Join(path.Split('/'));
        }

        public static string Pad4(this int id)
        {
            return id.ToString().PadLeft(4, '0');
        }
        public static string Pad8(this int id)
        {
            return id.ToString().PadLeft(8, '0');
        }
    }
}

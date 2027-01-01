using MapleLib;
using MapleLib.WzLib;
using MapleLib.WzLib.Serializer;
using MapleLib.WzLib.WzProperties;
using System.Xml.Linq;

namespace HarepackerCLI.Converters
{
    internal class ItemConverter
    {
        int _srcItemID, _dstItemID;
        WzFileManager _srcManager, _dstManager;
        WzFile _dstDataWz;
        WzImgSerializer _imgSerializer;
        byte _itemInv;
        public ItemConverter(string srcDirectory, string dstDirectory, string gameVersion, int srcItemID, int dstItemID)
        {
            _srcManager = new WzFileManager(srcDirectory, false);
            _srcManager.BuildWzFileList();
            _srcItemID = srcItemID;

            _dstManager = new WzFileManager(dstDirectory, false);
            _dstManager.BuildWzFileList();
            _dstDataWz = _dstManager.LoadWzFile("Data", WzMapleVersion.CLASSIC, gameVersion);
            _dstItemID = dstItemID;

            _imgSerializer = new WzImgSerializer();
            _itemInv = WzUtils.GetInventory(_srcItemID);
        }

        public static void Convert(string[] args)
        {
            if (args.Length < 6)
            {
                Console.WriteLine("Usage: HarepackerCLI.exe convert item <dst-directory> <game-version> <src-directory> <src-item-id> [dst-item-id]");
                Environment.Exit(1);
            }
            else
            {
                string dstDirectory = args[2];
                string gameVersion = args[3];
                string srcDirectory = args[4];
                int srcItemID = int.Parse(args[5]);
                int dstItemID;
                if (args.Length >= 7) dstItemID = int.Parse(args[6]);
                else dstItemID = srcItemID;

                var con = new ItemConverter(srcDirectory, dstDirectory, gameVersion, srcItemID, dstItemID);
                con.ConvertItem();
                con.ConvertString();
                con.ConvertSound();
            }
        }

        void ConvertString()
        {
            var srcStrWz = _srcManager.LoadWzFile("String", WzMapleVersion.GMS, null);

            Console.WriteLine("Converting string");

            // String.wz
            WzSubProperty? srcNode = null;
            string srcNodePath = "";
            if (_itemInv == 1)
            {
                srcNodePath = "Eqp.img/" + WzUtils.GetItemStringDir(_srcItemID);
            }
            else if (_itemInv == 2)
            {
                srcNodePath = "Consume.img/" + _srcItemID;
            }
            else if (_itemInv == 3) // Setup
            {
                srcNodePath = "Ins.img/" + _srcItemID;
            }
            else if (_itemInv == 4)
            {
                srcNodePath = "Etc.img/Etc/" + _srcItemID;
            }
            else if (_itemInv == 5)
            {
                srcNodePath = "Cash.img/" + _srcItemID;
            }

            srcNode = (WzSubProperty)FindNode(srcStrWz, srcNodePath);
            if (srcNode == null)
            {
                return;
            }

            //var dstImg = 
            var dstDir = (WzSubProperty)_dstDataWz.GetNodeFromPath("String/Item.img/" + WzUtils.GetItemStringDir(_dstItemID));

            if (dstDir.WzProperties.FirstOrDefault(p => p.Name == _dstItemID.ToString()) != null)
            {
                Console.WriteLine($"Item string {_dstItemID} already exists! Skipping.");
                return;
            }

            srcNode.Name = _dstItemID.ToString();
            dstDir.AddProperty(srcNode);
            Console.WriteLine("Added prop " + srcNode.Name + " to " + dstDir.FullPath);

            var dstImg = dstDir.ParentImage;
            SerializeImg(dstImg, "String/" + dstImg.Name);
        }
        void ConvertSound()
        {
            if (_itemInv != 2) return; // Only consumables have sound

            var srcSoundWz = _srcManager.LoadWzFile("Sound", WzMapleVersion.GMS, null);

            Console.WriteLine("Converting sound");

            var srcNode = (WzSubProperty)FindNode(srcSoundWz, "Item.img/" + _srcItemID.Pad8());
            if (srcNode == null) return;

            var dstImg = (WzImage)_dstDataWz.GetNodeFromPath("Sound/Item.img");
            if (dstImg.WzProperties.FirstOrDefault(p => p.Name == _dstItemID.Pad8()) != null)
            {
                Console.WriteLine($"Item string {_dstItemID} already exists! Skipping.");
                return;
            }

            srcNode.Name = _dstItemID.Pad8();
            dstImg.AddProperty(srcNode);
            Console.WriteLine("Added prop " + srcNode.Name + " to " + dstImg.FullPath);

            SerializeImg(dstImg, "Sound/Item.img");
        }
        void ConvertItem()
        {
            Console.WriteLine("Converting item");
            if (_itemInv == 1)
            {
                if (WzUtils.GetInventory(_dstItemID) != 1)
                {
                    Console.WriteLine("DstItemId not equip. Can't convert from Equip to Non-Equip. Skipping.");
                    return;
                }

                var srcCharacterWz = _srcManager.LoadWzFile("Character", WzMapleVersion.GMS, null);
                var srcImg = (WzImage)FindNode(srcCharacterWz, WzUtils.GetItemPath(_srcItemID, true));
                if (srcImg == null) return;

                var dstDir = (WzDirectory)_dstDataWz.GetNodeFromPath(WzUtils.GetItemPath(_dstItemID, false));
                if (dstDir.WzImages.FirstOrDefault(i => i.Name == _dstItemID.Pad8()) != null)
                {
                    Console.WriteLine($"Item at {dstDir.FullPath}/{_dstItemID} already exists! Skipping.");
                    return;
                }

                srcImg.Name = _dstItemID.Pad8();
                dstDir.AddImage(srcImg);

                SerializeImg(srcImg, dstDir.FullPath + "/" + srcImg.Name);
            }
            else
            {
                if (WzUtils.GetInventory(_dstItemID) == 1)
                {
                    Console.WriteLine("DstItemId is equip. Can't convert from Non-Equip to Equip. Skipping.");
                    return;
                }

                var srcItemWz = _srcManager.LoadWzFile("Item", WzMapleVersion.GMS, null);
                var srcNode = (WzSubProperty)FindNode(srcItemWz, WzUtils.GetItemPath(_srcItemID, true));
                if (srcNode == null) return;
                srcNode.Name = _dstItemID.Pad8();

                var dstImgPath = "Item/" + WzUtils.GetItemPath(_dstItemID, false);
                var dstImg = (WzImage)_dstDataWz.GetNodeFromPath(dstImgPath);
                if (dstImg == null)
                {
                    Console.WriteLine("Destination img not found at " + dstImgPath + "! Creating it...");
                    var dstImgParentPath = string.Join('/', dstImgPath.Split('/').SkipLast(1).ToArray());
                    var dstImgParent = (WzDirectory)_dstDataWz.GetNodeFromPath(dstImgParentPath);
                    dstImg = new WzImage((_dstItemID / 10000).Pad4() + ".img");
                    dstImgParent.AddImage(dstImg);
                }

                if (dstImg.WzProperties.FirstOrDefault(p => p.Name == srcNode.Name) != null)
                {
                    Console.WriteLine($"Item at {dstImg.FullPath}/{_dstItemID} already exists! Skipping.");
                    return;
                }

                dstImg.AddProperty(srcNode);
                SerializeImg(dstImg, dstImgPath);
            }
        }

        private WzObject? FindNode(WzFile wz, string path)
        {
            var node = wz.GetNodeFromPath(path);
            if (node == null)
            {
                Console.WriteLine("Source node not found at " + path + "! Skipping.");
            }
            return node;
        }

        private void SerializeImg(WzImage dstImg, string imgPath)
        {
            string dstImgFilePath = Path.Combine(new[] { Path.GetDirectoryName(_dstDataWz.FilePath) }.Concat(imgPath.Split("/")).ToArray()); // Cancer
            if (File.Exists(dstImgFilePath))
            {
                Console.WriteLine("Updated img " + dstImgFilePath);
                File.Copy(dstImgFilePath, dstImgFilePath + ".bak", true);
            }
            else
            {
                Console.WriteLine("Added img " + dstImgFilePath);
            }
            dstImg.Changed = true;
            _imgSerializer.SerializeImage(dstImg, dstImgFilePath);
            Console.WriteLine();
        }
    }
}

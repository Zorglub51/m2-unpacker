using GMWare.M2.MArchive;
using System;
using System.Collections.Generic;

namespace m2_unpacker
{
    internal class Program
    {
        internal enum KeyTypes { SegaGenesisMini }

        internal class AllDataFile
        {
            public byte[] KeyHash { get; set; }

            public int KeyLength { get; set; }
            public Func<IMArchiveCodec> CodecConstructor { get; set; }
        }

        public static readonly IReadOnlyDictionary<KeyTypes, AllDataFile> knownFiles = new Dictionary<KeyTypes, AllDataFile>()
        {
            {
                KeyTypes.SegaGenesisMini, new AllDataFile()
                {
                    KeyHash = new byte[] { 0xC7, 0x54, 0xF9, 0x22, 0x59, 0x6D, 0xDB, 0x68, 0x0A, 0x9D, 0xA4, 0xB2, 0xA0, 0x28, 0x03, 0x38 },
                    KeyLength = 64,
                    CodecConstructor = () =>
                    {
                        return new ZStandardCodec();
                    }
                }
            }
        };

        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
            System.Windows.Forms.Application.Run(new MainForm());
        }
    }
}

namespace Buddy.Windows
{
    public static class Global
    {
        public const int GWL_STYLE          = -16;
        public const int GWL_EXSTYLE        = -20;

		public const uint SWP_NOSIZE        = 0x0001;
		public const uint SWP_NOMOVE        = 0x0002;
		public const uint SWP_NOACTIVE      = 0x0010;
		public const uint SWP_SHOWWINDOW    = 0x0040;

		public const uint WS_EX_LEFT        = 0x00000000;
		public const uint WS_EX_TRANSPARENT = 0x00000020;
		public const uint WS_EX_TOOLWINDOW  = 0x00000080;
		public const uint WS_EX_APPWINDOW   = 0x00040000;
		public const uint WS_EX_LAYERED     = 0x00080000;
        public const uint WS_POPUP          = 0x80000000;

        public struct Margins
		{
			public int xWidthL;
			public int xWidthR;
			public int yHeightT;
			public int yHeightB;
		}
    }
}
namespace DocSharp.Binary.DocFileFormat
{
    public class Global
	{
        public enum JustificationCode
        {
            left = 0,
            center,
            right,
            both,
            distribute,
            mediumKashida,
            numTab,
            highKashida,
            lowKashida,
            thaiDistribute,
        }

        public enum ColorIdentifier
        {
            auto = 0,
            black,
            blue,
            cyan,
            green,
            magenta,
            red,
            yellow,
            white,
            darkBlue,
            darkCyan,
            darkGreen,
            darkMagenta,
            darkRed,
            darkYellow,
            darkGray,
            lightGray,
        }

        public enum TextAnimation
        {
            none,
            lights,
            blinkBackground,
            sparkle,
            antsBlack,
            antsRed,
            shimmer
        }

        public enum FarEastLayout
        { 
            none,
            tatenakayoko,
            warichu,
            kumimoji,
            all
        }

        public enum WarichuBracket
        {
            none,
            parentheses,
            squareBrackets,
            angledBrackets,
            braces
        }

        public enum HyphenationRule
        { 
            none,
            normal,
            addLetterBefore,
            changeLetterBefore,
            deleteLetterBefore,
            changeLetterAfter,
            deleteAndChange
        }

        /// <summary>The Kul values ([MS-DOC] 2.9.133): the codes are not consecutive after wave. Each
        /// name, first letter lowered, is its ST_Underline value.</summary>
        public enum UnderlineCode
        {
            none = 0,
            single = 1,
            words = 2,
            Double = 3,
            dotted = 4,
            notUsed1 = 5,
            thick = 6,
            dash = 7,
            notUsed2 = 8,
            dotDash = 9,
            dotDotDash = 10,
            wave = 11,
            dottedHeavy = 20,
            dashedHeavy = 23,
            dashDotHeavy = 25,
            dashDotDotHeavy = 26,
            wavyHeavy = 27,
            dashLong = 39,
            wavyDouble = 43,
            dashLongHeavy = 55
        }

        public enum TabLeader
        {
            none = 0,
            dot,
            hyphen,
            underscore,
            heavy,
            middleDot
        }

        public enum DashStyle
        {
            solid,
            shortdash,
            shortdot,
            shortdashdot,
            shortdashdotdot,
            dot,
            dash,
            longdash,
            dashdot,
            longdashdot,
            longdashdotdot
        }

        public enum TextFlow
        {
            lrTb = 0,
            tbRl = 1,
            btLr = 3,
            lrTbV = 4,
            tbRlV = 5,
        }

        public enum VerticalMergeFlag
        {
            fvmClear = 0,
            fvmMerge = 1,
            fvmRestart = 3
        }

        public enum VerticalAlign
        { 
            top,
            center,
            bottom
        }

        public enum CellWidthType
        {
            nil,
            auto,
            pct,
            dxa
        }

        public enum VerticalPositionCode
        {
            margin = 0,
            page,
            text,
            none
        }

        public enum HorizontalPositionCode
        {
            text = 0,
            margin,
            page,
            none
        }

        public enum TextFrameWrapping
        {
            auto,
            notBeside,
            around,
            none,
            tight,
            through
        }
	}
}

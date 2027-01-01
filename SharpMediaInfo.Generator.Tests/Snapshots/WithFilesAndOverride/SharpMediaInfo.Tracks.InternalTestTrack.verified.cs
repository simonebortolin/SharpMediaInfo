using System;
using System.Numerics;
using SharpMediaInfo.Types;

namespace SharpMediaInfo.Tracks
{
    public partial class InternalTestTrack
    {
        /// <summary>
        /// Whether this stream is -2D
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MinusTwoD { get; init; } //-2D

        /// <summary>
        /// Bits divided by Pixel multiplied by Frame
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public double BitsPixelFrame { get; init; } //Bits-(Pixel*Frame)

        /// <summary>
        /// Empty name
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string  { get; init; } //

        /// <summary>
        /// Whether this stream is 3D (e.g. SBS, TAB, etc.)
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string ThreeD { get; init; } //3D

        /// <summary>
        /// Whether this stream is 4D
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FourD { get; init; } //4D

        /// <summary>
        /// Whether this stream is 5D
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FiveD { get; init; } //5D

        /// <summary>
        /// Whether this stream is 10bit
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TenBit { get; init; } //10bit

        /// <summary>
        /// Whether this stream is 100bit
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string OneHundredBit { get; init; } //100bit

        /// <summary>
        /// Whether this stream is 1000bit
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string N1000Bit { get; init; } //1000bit

        /// <summary>
        /// Whether this stream is 99bit
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string NinetynineBit { get; init; } //99bit

        /// <summary>
        /// Whether this stream is 5.1
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string FiveDotOne { get; init; } //5.1

        /// <summary>
        /// Whether this stream is 2.1
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TwoDotOne { get; init; } //2.1

        /// <summary>
        /// Whether this stream is 2.1.3
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string TwoDotOneDotThree { get; init; } //2.1.3

        /// <summary>
        /// Whether this stream is 5.1
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MinusFiveDotOneMinus { get; init; } //-5.-1

        /// <summary>
        /// Whether this stream is 2.1
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MinusTwoDotOneMinus { get; init; } //-2.-1

        /// <summary>
        /// Whether this stream is 2.1.3
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string MinusTwoDotOneMinusDotThreeMinus { get; init; } //-2.-1.-3

        /// <summary>
        /// Date and time of the file creation
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public DateTimeOffset? DateTime { get; init; } //DateTime

        /// <summary>
        /// Infos encoded in BASE64
        /// </summary>
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public string Base64 { get; init; } //BASE64

    }
}

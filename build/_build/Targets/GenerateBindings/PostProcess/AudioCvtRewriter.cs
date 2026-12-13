using System.Globalization;
using Cake.Core.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Build.Targets.GenerateBindings.PostProcess;

/// <summary>Keep the native pointer distinct from both caller storage and a borrowed view.</summary>
internal sealed class AudioCvtRewriter(bool modern) : CSharpSyntaxRewriter
{
    private const string ModernCheck = "System.OperatingSystem.IsWindows()";
    private const string CompatCheck = "RuntimeInformation.IsOSPlatform(OSPlatform.Windows)";
    private readonly SyntaxList<MemberDeclarationSyntax> _declarations = SyntaxFactory.ParseCompilationUnit(
        Representation.Replace("WINDOWS_CHECK", modern ? ModernCheck : CompatCheck, StringComparison.Ordinal)).Members;
    private bool _changed;
    private bool _found;

    public static async Task ApplyAsync(GeneratedSyntaxFiles files, DirectoryPath directory)
    {
        var rewriter = new AudioCvtRewriter(directory.GetDirectoryName() == "Modern");
        await files.RewriteAsync(directory, directory, rewriter, () => rewriter._changed, () => rewriter._changed = false);

        if (!rewriter._found)
        {
            throw new InvalidOperationException("audio-cvt: missing SDL_AudioCVT declaration.");
        }
    }

    public override SyntaxNode VisitCompilationUnit(CompilationUnitSyntax node)
    {
        var root = (CompilationUnitSyntax)base.VisitCompilationUnit(node)!;
        var records = root.DescendantNodes().OfType<StructDeclarationSyntax>().Where(type => type.Identifier.ValueText == "SDL_AudioCVT").ToArray();

        if (records.Length == 0)
        {
            return root;
        }

        if (_found || records.Length != 1)
        {
            throw new InvalidOperationException("audio-cvt: duplicate SDL_AudioCVT declaration.");
        }

        _found = true;

        if (records[0].IsEquivalentTo(_declarations[2]))
        {
            return root;
        }

        ValidateRecord(records[0]);
        _changed = true;
        root = root.ReplaceNode(records[0], _declarations);

        if (root.Usings.All(directive => directive.Name?.ToString() != "System.Runtime.CompilerServices"))
        {
            var directive = SyntaxFactory.UsingDirective(SyntaxFactory.ParseName("System.Runtime.CompilerServices"))
                .NormalizeWhitespace()
                .WithTrailingTrivia(SyntaxFactory.LineFeed);
            root = root.AddUsings(directive);
        }

        return root;
    }

    public override SyntaxNode? VisitStructDeclaration(StructDeclarationSyntax node) =>
        node.Identifier.ValueText == "SDL_AudioCVT" ? node : base.VisitStructDeclaration(node);

    private static void ValidateRecord(StructDeclarationSyntax record)
    {
        string[] expected =
        [
            "int needed", "ushort src_format", "ushort dst_format", "double rate_incr", "byte* buf", "int len",
            "int len_cvt", "int len_mult", "double len_ratio", "_filters_e__FixedBuffer filters", "int filter_index"
        ];
        var fields = Fields(record);
        var nested = record.Members.OfType<StructDeclarationSyntax>().ToArray();

        if (!fields.SequenceEqual(expected, StringComparer.Ordinal) || nested.Length != 1 ||
            nested[0].Identifier.ValueText != "_filters_e__FixedBuffer")
        {
            throw new InvalidOperationException($"audio-cvt: unexpected SDL_AudioCVT fields: {string.Join(", ", fields)}.");
        }

        var slots = Fields(nested[0]);

        var expectedSlots = Enumerable.Range(0, 10).Select(index => "SDL_AudioFilter e" + index.ToString(CultureInfo.InvariantCulture));

        if (!slots.SequenceEqual(expectedSlots, StringComparer.Ordinal))
        {
            throw new InvalidOperationException($"audio-cvt: unexpected SDL_AudioCVT.filters slots: {string.Join(", ", slots)}.");
        }

        static string[] Fields(StructDeclarationSyntax type) =>
            [.. type.Members.OfType<FieldDeclarationSyntax>().Select(field => field.Declaration.ToString())];
    }

    public override SyntaxNode VisitIdentifierName(IdentifierNameSyntax node)
    {
        if (node.Identifier.ValueText != "SDL_AudioCVT")
        {
            return node;
        }

        if (node.Parent is not PointerTypeSyntax)
        {
            throw new InvalidOperationException($"audio-cvt: unexpected SDL_AudioCVT use in {node.Parent}.");
        }

        _changed = true;
        return SyntaxFactory.IdentifierName("SDL_AudioCVTNative").WithTriviaFrom(node);
    }

    private const string Representation = """

            /// <summary>Pointer target only. Never allocate, dereference or index this marker.</summary>
            [StructLayout(LayoutKind.Sequential)]
            public struct SDL_AudioCVTNative
            {
            }

            /// <summary>Aligned capacity for one conversion. Its size is not the native array stride.</summary>
            [StructLayout(LayoutKind.Sequential, Size = 136)]
            public struct SDL_AudioCVTStorage
            {
                private nint _alignment;
            }

            /// <summary>Borrowed access to one native record. Keep the record and its buffer alive and stationary.</summary>
            [StructLayout(LayoutKind.Sequential)]
            public readonly unsafe ref struct SDL_AudioCVT
            {
                private readonly byte* _address;
                private static readonly bool Windows = WINDOWS_CHECK;
                private static int LengthOffset => 16 + sizeof(nint);
                private static int RatioOffset => sizeof(nint) == 4 ? 32 : Windows ? 40 : 36;
                private static int FiltersOffset => RatioOffset + sizeof(double);

                public static int NativeSize => sizeof(nint) == 4 ? 84 : Windows ? 136 : 128;
                public static int NativeAlignment => Windows ? sizeof(nint) : 1;
                public const int FilterCount = 10;

                /// <summary>Borrow a native pointer, including a filter argument, only while it is valid.</summary>
                public SDL_AudioCVT(SDL_AudioCVTNative* address)
                {
                    if (address == null)
                    {
                        throw new System.ArgumentNullException(nameof(address));
                    }

                    _address = (byte*)address;
                }

                /// <summary>Keep managed storage pinned for the entire borrow, including nested callbacks.</summary>
                public static SDL_AudioCVT FromStorage(SDL_AudioCVTStorage* storage) => new SDL_AudioCVT((SDL_AudioCVTNative*)storage);

                private byte* Address => _address != null ? _address : throw new System.InvalidOperationException("Uninitialized SDL_AudioCVT view.");
                public SDL_AudioCVTNative* Pointer => (SDL_AudioCVTNative*)Address;

                public int needed
                {
                    get => Unsafe.ReadUnaligned<int>(Address);
                    set => Unsafe.WriteUnaligned(Address, value);
                }

                [NativeTypeName("SDL_AudioFormat")]
                public ushort src_format
                {
                    get => Unsafe.ReadUnaligned<ushort>(Address + 4);
                    set => Unsafe.WriteUnaligned(Address + 4, value);
                }

                [NativeTypeName("SDL_AudioFormat")]
                public ushort dst_format
                {
                    get => Unsafe.ReadUnaligned<ushort>(Address + 6);
                    set => Unsafe.WriteUnaligned(Address + 6, value);
                }

                public double rate_incr
                {
                    get => Unsafe.ReadUnaligned<double>(Address + 8);
                    set => Unsafe.WriteUnaligned(Address + 8, value);
                }

                [NativeTypeName("Uint8 *")]
                public byte* buf
                {
                    get => (byte*)Unsafe.ReadUnaligned<nint>(Address + 16);
                    set => Unsafe.WriteUnaligned(Address + 16, (nint)value);
                }

                public int len
                {
                    get => Unsafe.ReadUnaligned<int>(Address + LengthOffset);
                    set => Unsafe.WriteUnaligned(Address + LengthOffset, value);
                }

                public int len_cvt
                {
                    get => Unsafe.ReadUnaligned<int>(Address + LengthOffset + 4);
                    set => Unsafe.WriteUnaligned(Address + LengthOffset + 4, value);
                }

                public int len_mult
                {
                    get => Unsafe.ReadUnaligned<int>(Address + LengthOffset + 8);
                    set => Unsafe.WriteUnaligned(Address + LengthOffset + 8, value);
                }

                public double len_ratio
                {
                    get => Unsafe.ReadUnaligned<double>(Address + RatioOffset);
                    set => Unsafe.WriteUnaligned(Address + RatioOffset, value);
                }

                public int filter_index
                {
                    get => Unsafe.ReadUnaligned<int>(Address + FiltersOffset + FilterCount * sizeof(nint));
                    set => Unsafe.WriteUnaligned(Address + FiltersOffset + FilterCount * sizeof(nint), value);
                }

                /// <summary>All ten slots, including non-callable rate payloads after the terminator.</summary>
                [NativeTypeName("SDL_AudioFilter[10]")]
                public SDL_AudioFilter this[int slot]
                {
                    get => Unsafe.ReadUnaligned<SDL_AudioFilter>(Slot(slot));
                    set => Unsafe.WriteUnaligned(Slot(slot), value);
                }

                private byte* Slot(int slot) => (uint)slot < FilterCount
                    ? Address + FiltersOffset + slot * sizeof(nint)
                    : throw new System.ArgumentOutOfRangeException(nameof(slot));
            }

        """;
}

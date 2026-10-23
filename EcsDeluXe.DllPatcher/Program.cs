using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

namespace EcsDeluXe.DllPatcher;

internal class Program
{
    private const string _dllName = "EcsDeluXe.dll";
    private const string _patchedDllName = "EcsDeluXe.dll.tmp";
    private const string _pdbName = "EcsDeluXe.pdb";
    private const string _patchedPdbName = "EcsDeluXe.pdb.tmp";

    private const string _ecsGameClassName = "EcsDeluXe.EcsGame";
    private const string _registerComponentsMethodName = "RegisterComponents";
    private const string _signatureBlocksStructName = "EcsDeluXe.Components.SignatureBlocks";
    private const string _signatureBlockSizeFieldName = "BlockSize";

    private static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine($"Wrong argument length: {args.Length}");
            return;
        }

        string projectPath = args[0];
        string appDllName = args[1];

        string appDllFilePath = Path.Combine(projectPath, appDllName);
        string dllFilePath = Path.Combine(projectPath, _dllName);
        string patchedDllFilePath = Path.Combine(projectPath, _patchedDllName);
        string pdbFilePath = Path.Combine(projectPath, _pdbName);
        string patchedPdbFilePath = Path.Combine(projectPath, _patchedPdbName);

        bool hasSymbols = File.Exists(pdbFilePath);

        int componentCount;
        int defaultBlockSize;
        int blockSize;

        using (AssemblyDefinition assembly = AssemblyDefinition.ReadAssembly(appDllFilePath))
        {
            ModuleDefinition module = assembly.MainModule;
            TypeDefinition game = module.GetTypes().First(type => !type.IsAbstract && InheritsFrom(type, _ecsGameClassName));
            MethodDefinition registerMethod = game.Methods.First(method => method.Name == _registerComponentsMethodName);

            Collection<Instruction> instructions = registerMethod.Body.Instructions;

            Instruction? newArrayInstruction = instructions.FirstOrDefault(instruction =>
                instruction.OpCode == OpCodes.Newarr &&
                instruction.Operand is TypeReference type &&
                type.FullName == "System.Type") ?? throw new InvalidOperationException("Could not locate the generated System.Type[] allocation.");

            Instruction previous = newArrayInstruction.Previous ?? throw new InvalidOperationException("Expected an ldc.i4 instruction before newarr.");

            componentCount = ReadInt32Constant(previous);
            blockSize = Math.Max(1, (componentCount + 63) / 64);
        }

        using (AssemblyDefinition assembly = AssemblyDefinition.ReadAssembly(dllFilePath,
            new ReaderParameters
            {
                ReadSymbols = hasSymbols,
            }))
        {
            ModuleDefinition module = assembly.MainModule;
            TypeDefinition signatureBlocks = module.Types.First(type => type.FullName == _signatureBlocksStructName);
            CustomAttribute inlineArrayAttribute = signatureBlocks.CustomAttributes.First(attribute => attribute.AttributeType.Name == "InlineArrayAttribute");

            inlineArrayAttribute.ConstructorArguments[0] = new CustomAttributeArgument(module.TypeSystem.Int32, blockSize);

            MethodDefinition cctor = signatureBlocks.Methods.First(method => method.Name == ".cctor");
            Collection<Instruction> instructions = cctor.Body.Instructions;

            Instruction? staticFieldInstruction = instructions.FirstOrDefault(instruction =>
                instruction.OpCode == OpCodes.Stsfld &&
                instruction.Operand is FieldReference field &&
                field.Name == _signatureBlockSizeFieldName) ?? throw new InvalidOperationException($"Could not locate the static field \"{_signatureBlockSizeFieldName}\"");

            Instruction previous = staticFieldInstruction.Previous ?? throw new InvalidOperationException("Expected an ldc.i4 instruction before stsfld.");

            defaultBlockSize = ReadInt32Constant(previous);

            previous.OpCode = OpCodes.Ldc_I4;
            previous.Operand = blockSize;

            if (hasSymbols)
            {
                using FileStream pdbStream = new(patchedPdbFilePath, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);

                WriterParameters writerParameters = new()
                {
                    WriteSymbols = true,
                    SymbolWriterProvider = new PortablePdbWriterProvider(),
                    SymbolStream = pdbStream,
                };

                assembly.Write(patchedDllFilePath, writerParameters);
            }
            else
            {
                assembly.Write(patchedDllFilePath);
            }
        }

        File.Move(patchedDllFilePath, dllFilePath, true);

        if (hasSymbols)
        {
            File.Move(patchedPdbFilePath, pdbFilePath, true);
        }

        Console.WriteLine("DLL successfully patched.");
        Console.WriteLine($"    Default block size: {defaultBlockSize}");
        Console.WriteLine($"    Actual component count: {componentCount}");
        Console.WriteLine($"    New block size: {blockSize}");
        Console.WriteLine($"    Symbols: {(hasSymbols ? "patched" : "not found, skipped")}");
    }

    private static bool InheritsFrom(TypeDefinition type, string fullName)
    {
        while (type.BaseType != null)
        {
            if (type.BaseType.FullName == fullName)
            {
                return true;
            }

            type = type.BaseType.Resolve();
            if (type == null)
            {
                break;
            }
        }

        return false;
    }

    private static int ReadInt32Constant(Instruction instruction)
    {
        return instruction.OpCode.Code switch
        {
            Code.Ldc_I4_M1 => -1,
            Code.Ldc_I4_0 => 0,
            Code.Ldc_I4_1 => 1,
            Code.Ldc_I4_2 => 2,
            Code.Ldc_I4_3 => 3,
            Code.Ldc_I4_4 => 4,
            Code.Ldc_I4_5 => 5,
            Code.Ldc_I4_6 => 6,
            Code.Ldc_I4_7 => 7,
            Code.Ldc_I4_8 => 8,

            Code.Ldc_I4_S => (sbyte)instruction.Operand,
            Code.Ldc_I4 => (int)instruction.Operand,

            _ => throw new InvalidOperationException($"Expected ldc.i4 instruction but found {instruction.OpCode}.")
        };
    }
}

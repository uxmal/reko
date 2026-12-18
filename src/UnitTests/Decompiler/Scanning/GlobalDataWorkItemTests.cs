#region License
/* 
 * Copyright (C) 1999-2026 John Källén.
 *
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2, or (at your option)
 * any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program; see the file COPYING.  If not, write to
 * the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA.
 */
#endregion

using Moq;
using NUnit.Framework;
using Reko.Core;
using Reko.Core.Expressions;
using Reko.Core.Loading;
using Reko.Core.Memory;
using Reko.Core.Serialization;
using Reko.Core.Types;
using Reko.Scanning;
using System;

namespace Reko.UnitTests.Decompiler.Scanning
{
    [TestFixture]
    public class GlobalDataWorkItemTests
    {
        private Mock<IScannerServices> scanner;
        private Mock<IProcessorArchitecture> arch;
        private Mock<IPlatform> platform;
        private Program program;

        [SetUp]
        public void Setup()
        {
            this.scanner = new Mock<IScannerServices>();
            this.arch = new Mock<IProcessorArchitecture>();
            this.platform = new Mock<IPlatform>();
            arch.Setup(a => a.Name).Returns("FakeArch");
            arch.Setup(a => a.Endianness).Returns(EndianServices.Little);
            arch.Setup(a => a.TryCreateImageReader(
                It.IsAny<IMemory>(),
                It.IsAny<Address>(),
                out It.Ref<EndianImageReader>.IsAny))
                .Callback(new CreateReaderDelegate((IMemory m, Address a, out EndianImageReader r) =>
                {
                    m.TryCreateLeReader(a, out var rdr);
                    r = rdr;
                }))
                .Returns(true);

            platform.Setup(p => p.Architecture).Returns(arch.Object);
            scanner.Setup(s => s.Error(
                It.IsAny<Address>(),
                It.IsAny<string>(),
                It.IsAny<object[]>()))
                .Callback((Address a, string s, object[] args) => { Assert.Fail(string.Format("{0}: {1}", a, string.Format(s, args))); });
        }

        private void Given_Program(Address address, byte[] bytes)
        {
            var mem = new ByteMemoryArea(address, bytes);
            var segmentMap = new SegmentMap(address, new ImageSegment(".text", mem, AccessMode.ReadExecute));
            var imageMap = segmentMap.CreateImageMap();
            this.program = new Program
            {
                Architecture = arch.Object,
                Memory = new ByteProgramMemory(segmentMap),
                SegmentMap = segmentMap,
                ImageMap = imageMap,
                Platform = platform.Object
            };
        }


        [Test]
        public void Gdwi_GlobalData()
        {
            var bytes = new byte[] {
                0x48, 0x00, 0x21, 0x43,  0x00, 0x00, 0x00, 0x01,  0x53, 0x00, 0x21, 0x43,
                0x28, 0x00, 0x21, 0x43,  0x00, 0x00, 0x00, 0x02,  0x63, 0x00, 0x21, 0x43,
                0x38, 0x00, 0x21, 0x43,  0x00, 0x00, 0x00, 0x03,  0x73, 0x00, 0x21, 0x43,
                0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,  0x00, 0x00, 0x00, 0x00,
            };
            Given_Program(Address.Ptr32(0x43210000), bytes);
            var project = new Project { Programs = { program } };

            var sSig2 = new SerializedSignature()
            {
                ReturnValue = new Argument_v1(null, new PrimitiveType_v1(Domain.Character, 1), null, false),
            };
            var ft1 = FunctionType.Create(
                new Identifier("", PrimitiveType.Int32, null));
            var ft2 = FunctionType.Create(
                new Identifier("", PrimitiveType.Char, null));
            var str = new StructureType();
            var fields = new StructureField[] {
                new StructureField(0, new PointerType(ft1, 32), "A"),
                new StructureField(4, PrimitiveType.Int32, "B"),
                new StructureField(8, new PointerType(ft2, 32), "C"),
            };
            str.Fields.AddRange(fields);
            var elementType = new TypeReference("test", str);
            var arrayType = new ArrayType(elementType, 3);

            Expect_ScannerGlobalData(0x43210048, ft1);
            Expect_ScannerGlobalData(0x43210053, ft2);
            Expect_ScannerGlobalData(0x43210028, ft1);
            Expect_ScannerGlobalData(0x43210063, ft2);
            Expect_ScannerGlobalData(0x43210038, ft1);
            Expect_ScannerGlobalData(0x43210073, ft2);

            var gdwi = Given_GlobalDataWorkItem(scanner, program, arrayType);
            gdwi.Process();

            scanner.Verify();
        }

        private GlobalDataWorkItem Given_GlobalDataWorkItem(Mock<IScannerServices> scanner, Program program, DataType arrayType)
        {
            var addr = program.ImageMap.BaseAddress;
            program.TryCreateImageReader(addr, out var rdr);
            Assert.IsNotNull(rdr);
            return new GlobalDataWorkItem(scanner.Object, program, addr, rdr, arrayType, null);
        }

        private void Expect_ScannerGlobalData(uint addrExp, DataType dtExp)
        {
            scanner.Setup(s => s.EnqueueUserGlobalData(
                Address.Ptr32(addrExp),
                dtExp,
                It.IsAny<string>()))
                .Verifiable();
        }

        [Test]
        public void Gdwi_GlobalDataRecursiveStructs()
        {
            var bytes = new byte[] {
                0x17, 0x00, 0x21, 0x43, 0x00, 0x00, 0x21, 0x43,
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
            };
            Given_Program(Address.Ptr32(0x43210000), bytes);

            var ft = FunctionType.Create(
                new Identifier("", PrimitiveType.Real32, null),
                Array.Empty<Identifier>());
            var str = new StructureType("str", 0);
            var fields = new StructureField[] {
                new StructureField(0, new PointerType(ft,  32), "func"),
                new StructureField(4, new PointerType(str, 32), "next"),
            };
            str.Fields.AddRange(fields);
            Expect_ScannerGlobalData(0x43210017, ft);
            Expect_ScannerGlobalData(0x43210000, str);

            var gdwi = Given_GlobalDataWorkItem(scanner, program, str);
            gdwi.Process();

            scanner.Verify();
        }

        [Test(Description = "Scanner should be able to handle structures with padding 'holes'")]
        public void Gdwi_StructWithPadding()
        {
            var bytes = new byte[]
            {
                0x03, 0x00,             // Type field (halfword)
                0x00, 0x00,             // ...alignment padding

                0x08, 0x0, 0x21, 0x43,  // pointer to function

                0xC3,                   // function code.
            };
            Given_Program(Address.Ptr32(0x43210000), bytes);

            var ft = FunctionType.Create(
                new Identifier("", PrimitiveType.Real32, null),
                Array.Empty<Identifier>());
            var str = new StructureType();
            str.Fields.AddRange(new StructureField[]
            {
                new StructureField(0, PrimitiveType.Word16, "typeField"),
                // two-byte gap here.
                new StructureField(4, new PointerType(ft, 32), "pfn")
            });
            Expect_ScannerGlobalData(0x43210008, ft);

            var gdwi = Given_GlobalDataWorkItem(scanner, program, str);
            gdwi.Process();

            scanner.Verify();
        }

        [Test]
        public void Gdwi_FunctionType()
        {
            var addr = Address.Ptr32(0x12340000);
            Given_Program(addr, new byte[4]);
            var ft = FunctionType.Create(
               new Identifier("", PrimitiveType.Real32, null),
               Array.Empty<Identifier>());
            scanner.Setup(s => s.EnqueueUserProcedure(
                It.IsNotNull<IProcessorArchitecture>(),
                addr,
                It.IsNotNull<FunctionType>(),
                It.IsAny<string>()))
                .Verifiable();

            var gdwi = Given_GlobalDataWorkItem(scanner, program, ft);
            gdwi.Process();

            scanner.Verify();
        }

        [Test(Description = "Null pointers must not be followed, even if address 0 is mapped.")]
        public void Gdwi_NullPointer_NotFollowed()
        {
            Given_Program(Address.Ptr32(0), new byte[16]);
            var node = new StructureType("node", 8);
            node.Fields.Add(0, new PointerType(node, 32), "next");
            node.Fields.Add(4, PrimitiveType.Int32, "value");

            var gdwi = Given_GlobalDataWorkItem(scanner, program, node);
            gdwi.Process();

            scanner.Verify(s => s.EnqueueUserGlobalData(
                It.IsAny<Address>(), It.IsAny<DataType>(), It.IsAny<string>()), Times.Never);
        }

        [Test(Description = "The contents of unions can't be traced, so they are skipped.")]
        public void Gdwi_Union_Skipped()
        {
            Given_Program(Address.Ptr32(0x1000), new byte[] {
                0x10, 0x10, 0x00, 0x00,     // Would be a pointer to 0x1010 in the first alternative.
                0x0C, 0x10, 0x00, 0x00,     // Pointer to 0x100C.
                0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,
            });
            var ut = new UnionType("point", null,
                new PointerType(PrimitiveType.Int32, 32),
                PrimitiveType.Int32);
            var str = new StructureType("s", 8);
            str.Fields.Add(0, ut, "u");
            str.Fields.Add(4, new PointerType(PrimitiveType.Int32, 32), "p");
            Expect_ScannerGlobalData(0x100C, PrimitiveType.Int32);

            var gdwi = Given_GlobalDataWorkItem(scanner, program, str);
            gdwi.Process();

            scanner.Verify();
            scanner.Verify(s => s.EnqueueUserGlobalData(
                Address.Ptr32(0x1010), It.IsAny<DataType>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void Gdwi_PascalString()
        {
            Given_Program(Address.Ptr32(0x1000), new byte[] {
                0x05, 0x68, 0x65, 0x6C, 0x6C, 0x6F, 0x00, 0x00,   // "hello"
            });
            var str = StringType.LengthPrefixedStringType(PrimitiveType.Char, PrimitiveType.Byte);

            var gdwi = Given_GlobalDataWorkItem(scanner, program, str);
            gdwi.Process();

            Assert.IsTrue(program.ImageMap.TryFindItemExact(Address.Ptr32(0x1000), out var item));
            Assert.AreEqual(6u, item.Size);
            Assert.AreSame(str, item.DataType);
        }
    }
}

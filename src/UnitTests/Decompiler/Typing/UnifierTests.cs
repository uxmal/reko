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

using Reko.Core;
using Reko.Core.Types;
using Reko.Typing;
using NUnit.Framework;
using System;
using Reko.Core.Expressions;

namespace Reko.UnitTests.Decompiler.Typing
{
	[TestFixture]
	public class UnifierTests
	{
		private Unifier un;
		private TypeFactory factory;

		[SetUp]
		public void Setup()
		{
			factory = new TypeFactory();
			un = new Unifier(factory, null);
		}

        private Identifier Id(string name, int regno)
        {
            return new Identifier(name, PrimitiveType.Word32, RegisterStorage.Reg32(name, regno));
        }

		[Test]
		public void UnifyInt32()
		{
			DataType d = un.Unify(PrimitiveType.Word32, PrimitiveType.Word32);
			PrimitiveType p = (PrimitiveType) d;
			Assert.AreEqual(PrimitiveType.Word32, p);
		}

		[Test]
		public void UnifyIntShort()
		{
			DataType d = un.Unify(PrimitiveType.Word16, PrimitiveType.Word32);
			UnionType u = (UnionType) d;
			Assert.AreEqual(2, u.Alternatives.Count);
		}

		[Test]
		public void UnifyIntReal()
		{
			DataType d = un.Unify(PrimitiveType.Real32, PrimitiveType.Word32);
			PrimitiveType p = (PrimitiveType) d;
			Assert.AreEqual(PrimitiveType.Real32, p);

			d = un.Unify(PrimitiveType.Real64, PrimitiveType.Word32);
			UnionType u = (UnionType) d;
			Assert.AreEqual(2, u.Alternatives.Count);
		}

		[Test]
		public void UnifyStructs()
		{
            StructureType m1 = new StructureType { Fields = { { 4, PrimitiveType.Word32 } } };
            StructureType m2 = new StructureType { Fields = { { 8, PrimitiveType.Word32 } } };

			StructureType m = (StructureType) un.Unify(m1, m2);
			Assert.AreEqual(2, m.Fields.Count);
		}

		[Test]
		public void UnifyStructsSameSize()
		{
			StructureType s1 = new StructureType(null, 20);
			StructureType s2 = new StructureType(null, 20);
			StructureType m = (StructureType) un.Unify(s1, s2);
			Assert.AreEqual(20, m.Size);
		}

		[Test]
		public void UnifyStructTypevars()
		{
            StructureType m1 = new StructureType(null, 0) { Fields = { { 4, factory.CreateTypeVariable() } } };
            StructureType m2 = new StructureType(null, 0) { Fields = { { 4, factory.CreateTypeVariable() } } };

			StructureType m = (StructureType) un.Unify(m1, m2);
			Assert.AreEqual(1, m.Fields.Count);
			UnionType u = (UnionType) m.Fields[0].DataType;
			Assert.AreEqual(2, u.Alternatives.Count);
		}

		[Test]
		public void UnifyNull()
		{
			PrimitiveType p = PrimitiveType.Word32;
			DataType d = un.Unify(null, p);
			Assert.AreSame(d, p);

			d = un.Unify(p, null);
			Assert.AreEqual(d, p);
		}

		[Test]
		public void UnifyEmptyStruct()
		{
            StructureType m1 = new StructureType(null, 0) { Fields = { { 4, PrimitiveType.Word32 } } };
			StructureType m2 = new StructureType(null, 0);

			StructureType m = (StructureType) un.Unify(m1, m2);
			Assert.AreEqual(1, m.Fields.Count);
		}

		[Test]
		public void UnifyTypeVars()
		{
			TypeVariable tv1 = new TypeVariable(1);
			TypeVariable tv2 = new TypeVariable(2);

			UnionType u = (UnionType) un.Unify(tv1, tv2);
			Assert.AreEqual(2, u.Alternatives.Count);

			TypeVariable tv3 = new TypeVariable(3);
			TypeVariable tv = (TypeVariable) un.Unify(tv3, tv3);
			Assert.AreEqual(3, tv.Number);
		}

		[Test]
		public void UnifySameOffsets()
		{
			StructureType m1 = new StructureType(null, 0);
			m1.Fields.Add(new StructureField(4, PrimitiveType.Word32));
			m1.Fields.Add(new StructureField(8, PrimitiveType.Int32));
			m1.Fields.Add(new StructureField(0x0C, PrimitiveType.Int32));

			StructureType m2 = new StructureType(null, 0);
			m2.Fields.Add(new StructureField(4, PrimitiveType.Word32));
			m2.Fields.Add(new StructureField(8, PrimitiveType.Int32));
			m2.Fields.Add(new StructureField(0x0C, PrimitiveType.Real32));

			StructureType m = (StructureType) un.Unify(m1, m2);
			Assert.AreEqual(3, m.Fields.Count);

			StructureField f = m.Fields[0];
			PrimitiveType p = (PrimitiveType) f.DataType;
			Assert.AreEqual(PrimitiveType.Word32, p);

			f = m.Fields[1];
			p = (PrimitiveType) f.DataType;
			Assert.AreEqual(PrimitiveType.Int32, p);

			f = m.Fields[2];
			UnionType u = (UnionType) f.DataType;
			Assert.AreEqual(2, u.Alternatives.Count);
		}

		[Test]
		public void UnifyUnion()
		{
			PrimitiveType p1 = PrimitiveType.Real32;
			PrimitiveType p2 = PrimitiveType.UInt32;
			UnionType u1 = (UnionType) un.Unify(p1, p2);
			PrimitiveType p3 = PrimitiveType.Bool;
			UnionType u2 = (UnionType) un.Unify(u1, p3);
			Assert.AreEqual(3, u2.Alternatives.Count);
			Assert.AreEqual("bool", u2.Alternatives.Values[0].DataType.ToString());
			Assert.AreEqual("uint32", u2.Alternatives.Values[1].DataType.ToString());
			Assert.AreEqual("real32", u2.Alternatives.Values[2].DataType.ToString());
		}

		[Test]
		public void UnifyUnionMem()
		{
			TypeVariable tv1 = new TypeVariable(1);
			TypeVariable tv2 = new TypeVariable(2);
            DataType dt = un.Unify(
                new StructureType { Fields = { { 0, tv1 } } },
                new StructureType { Fields = { { 4, tv1 } } });

			StructureType mem = (StructureType) dt;
			Assert.AreEqual(2, mem.Fields.Count);
			Assert.IsNotNull((TypeVariable) mem.Fields[0].DataType);
			Assert.IsNotNull((TypeVariable) mem.Fields[1].DataType);
            dt = un.Unify(
                dt,
                new StructureType { Fields = { { 0, PrimitiveType.Word32 } } });

			mem = (StructureType) dt;
			Assert.AreEqual("(struct (0 word32 dw0000) (4 T_1 t0004))", mem.ToString());
		}

		[Test]
		public void UnifyUnknownInt()
		{
			DataType dt = un.Unify(PrimitiveType.Int32, factory.CreateUnknown());
			Assert.AreEqual("int32", dt.ToString());
		}

		[Test]
		public void UnifyPtrWord()
		{
			PointerType ptr = factory.CreatePointer(PrimitiveType.Word32, 32);
			DataType dt = un.Unify(ptr, PrimitiveType.Word32);
			Assert.AreEqual("(ptr32 word32)", dt.ToString());
			Assert.IsFalse(Object.ReferenceEquals(ptr, dt), "Should be different");
		}

		// Ensures that if a named but sizeless structure is unified with an unnamed one,
        // the resulting structure keeps the name.
		[Test]
		public void UnifyStructNamedStruct()
		{
			StructureType st1 = new StructureType("foo", 0);
            StructureType st2 = new StructureType { Fields = { { 0, PrimitiveType.Word32, "bar" } } };
			StructureType st = (StructureType) un.Unify(st1, st2);
			Assert.AreEqual("foo", st.Name);
		}

        [Test]
        public void UnifyStructNamedStruct_DifferentNames()
        {
            var st1 = new StructureType("foo", 8, true)
            {
                Fields =
                {
                    { 0, PrimitiveType.Int32, "foo_00" },
                    { 4, PrimitiveType.Real32, "foo_04" },
                }
            };
            var st2 = new StructureType("bar", 8, true)
            {
                Fields =
                {
                    { 0, PrimitiveType.Real32, "bar_00" },
                    { 4, PrimitiveType.Int32, "bar_04" },
                }
            };
            var dt = un.Unify(st1, st2);
            Assert.AreEqual(
                "(union " +
                "((struct \"foo\" 0008 (0 int32 foo_00) (4 real32 foo_04)) u0) " +
                "((struct \"bar\" 0008 (0 real32 bar_00) (4 int32 bar_04)) u1))",
                dt.ToString());
        }

        // Ensures that if a named field of structure is unified with an unnamed one, the resulting structure keeps the field name.
        [Test]
        public void UnifyStructNamedField()
        {
            StructureType st1 = new StructureType { Fields = { { 8, PrimitiveType.Word32 } } };
            StructureType st2 = new StructureType { Fields = { { 8, PrimitiveType.Word32, "bar89" } } };
            StructureType st = (StructureType)un.Unify(st1, st2);
            Assert.AreEqual(1, st.Fields.Count);
            Assert.AreEqual("bar89", st.Fields[0].Name);
        }

        [Test]
        public void UnifyStructNamedField_SameNames()
        {
            StructureType st1 = new StructureType { Fields = { { 8, PrimitiveType.Word32, "bar89" } } };
            StructureType st2 = new StructureType { Fields = { { 8, PrimitiveType.Word32, "bar89" } } };
            StructureType st = (StructureType)un.Unify(st1, st2);
            Assert.AreEqual(1, st.Fields.Count);
            Assert.AreEqual("bar89", st.Fields[0].Name);
        }

        [Test]
        public void UnifyStructNamedField_DifferentNames()
        {
            StructureType st1 = new StructureType { Fields = { { 8, PrimitiveType.Word32, "bar89" } } };
            StructureType st2 = new StructureType { Fields = { { 8, PrimitiveType.Word32, "foo89" } } };
            try
            {
                un.Unify(st1, st2);
            }
            catch (NotSupportedException ex)
            {
                Assert.AreEqual(
                    "Failed to unify field 'bar89' in structure '(struct (8 word32 bar89))' with field 'foo89' in structure '(struct (8 word32 foo89))'.",
                    ex.Message);
                return;
            }
            Assert.Fail("Should throw NotSupportedException");
        }

        [Test]
        public void UnifyNestedStruct()
        {
            var inner = new StructureType
            {
                Fields = {
                    { 0, PrimitiveType.Int32 },
                    { 4, PrimitiveType.Word32 },
                }
            };
            var s1 = new StructureType {
                Fields = {
                    { 0, PrimitiveType.Word32 },
                    { 4, inner },
                }
            };
            var s2 = new StructureType
            {
                Fields = {
                    { 0, PrimitiveType.Ptr32 },
                    { 4, PrimitiveType.Word32 },
                    { 8, PrimitiveType.Real32 },
                }
            };

            var dt = un.Unify(s1, s2);

            Assert.AreEqual(
                "(struct (0 ptr32 ptr0000) " +
                "(4 (struct (0 int32 dw0000) (4 real32 r0004)) t0004))",
                dt.ToString());
        }

        // Arrays with the same sized elements should unify just fine.
        [Test]
		public void UnifyArrays()
		{
			ArrayType a1 = new ArrayType(PrimitiveType.Word32, 0);
			ArrayType a2 = new ArrayType(PrimitiveType.Word32, 0);
			DataType dt = un.Unify(a1, a2);
			Assert.AreEqual("(arr word32)", dt.ToString());
		}

		// Arrays with struct fields should unify too.
		[Test]
		public void UnifyArrays2()
		{
            ArrayType a1 = new ArrayType(new StructureType(null, 10) { Fields = { { 0, new TypeVariable(1), "t1" } } }, 0);
            ArrayType a2 = new ArrayType(new StructureType(null, 10) { Fields = { { 4, new TypeVariable(2), "t2" } } }, 0);
			DataType dt = un.Unify(a1, a2);
			Assert.AreEqual("(arr (struct 000A (0 T_1 t1) (4 T_2 t2)))", dt.ToString());
		}

		// If an array has a size but the other one doesn't, the one with a size wins.
		[Test]
		public void UnifySizedArrays()
		{
			ArrayType a1 = new ArrayType(PrimitiveType.Word32, 10);
			ArrayType a2 = new ArrayType(PrimitiveType.Word32, 0);
			DataType dt = un.Unify(a1, a2);
			Assert.AreEqual("(arr word32 10)", dt.ToString());
		}

        [Test]
        public void UnifyPrimitiveTypeSegPointerWithPointer()
        {
            var ptr = PrimitiveType.Ptr32;
            var segptr = PrimitiveType.SegPtr32;
            DataType dt = un.Unify(ptr, segptr);
            Assert.AreEqual("segptr32", dt.ToString());
            dt = un.Unify(segptr, ptr);
            Assert.AreEqual("segptr32", dt.ToString());
        }

        [Test]
        public void UnifySegptrWithPointer()
        {
            var ptr = new PointerType(PrimitiveType.Int16, 32);
            var segptr = PrimitiveType.SegPtr32;
            DataType dt = un.Unify(ptr, segptr);
            Assert.AreEqual("(ptr32 int16)", dt.ToString());
            dt = un.Unify(segptr, ptr);
            Assert.AreEqual("(ptr32 int16)", dt.ToString());
        }

        [Test]
		public void UnifyStructInt()
		{
			StructureType s1 = new StructureType(null, 30);
			PrimitiveType p = PrimitiveType.Int32;
			DataType dt = un.Unify(s1, p);
			Assert.AreEqual("(struct 001E (0 int32 dw0000))", dt.ToString());
		}

		[Test]
		public void UnifyArrayInt()
		{
			ArrayType a = new ArrayType(PrimitiveType.Word32, 0);
			PrimitiveType p = PrimitiveType.Int32;
			DataType dt = un.Unify(a, p);
			Assert.AreEqual("(arr int32)", dt.ToString());
		}

		[Test]
		public void UnifyWordMembptr()
		{
			MemberPointer mp = new MemberPointer(new StructureType("foo", 4), PrimitiveType.Int32, 2);
			DataType dt = un.Unify(mp, PrimitiveType.Word16);
			Assert.AreEqual("(memptr (struct \"foo\" 0004) int32)", dt.ToString());
		}

		[Test]
		public void UnifyPointerStructSegment()
		{
			PointerType p = new PointerType(new StructureType{ Fields = { { 4, PrimitiveType.UInt32} } }, 16);
			DataType dt = un.Unify(p, PrimitiveType.SegmentSelector);
			Assert.AreEqual("(ptr16 (struct (4 uint32 dw0004)))", dt.ToString());
		}

		[Test]
		public void UnifyWordMemptr()
		{
			TypeVariable tv = new TypeVariable(1);
			TypeVariable tv2 = new TypeVariable(2);
			TypeVariable tv3 = new TypeVariable(3);
			MemberPointer mp2 = new MemberPointer(tv, tv2, 16);
			MemberPointer mp3 = new MemberPointer(tv, tv3, 16);
			UnionType ut = new UnionType(null, null);
			un.UnifyIntoUnion(ut, mp2);
			un.UnifyIntoUnion(ut, mp3);
			un.UnifyIntoUnion(ut, PrimitiveType.Word16);

			Assert.AreEqual("(union ((memptr T_1 T_2) u0) ((memptr T_1 T_3) u1))", ut.ToString());
		}

		[Test]
		public void UnifyPtrHybrid()
		{
			PointerType p = new PointerType(new StructureType(null, 32), 32);
			PrimitiveType hybrid = PrimitiveType.Create(Domain.SignedInt|Domain.UnsignedInt|Domain.Pointer, 32);
			DataType dt = un.Unify(p, hybrid);
			Assert.AreEqual("(ptr32 (struct 0020))", dt.ToString());
		}

		[Test]
		public void CompatibleWord32()
		{
			Assert.IsTrue(un.AreCompatible(PrimitiveType.Word32, PrimitiveType.Word32));
		}

		[Test]
		public void CompatibleReal32Word32()
		{
			Assert.IsTrue(un.AreCompatible(PrimitiveType.Real32, PrimitiveType.Word32));
		}

		[Test]
		public void CompatibleReal32Int32()
		{
			Assert.IsFalse(un.AreCompatible(PrimitiveType.Real32, PrimitiveType.Int32));
		}

		[Test]
		public void CompatibleInt32Uint32()
		{
			Assert.IsFalse(un.AreCompatible(PrimitiveType.UInt16, PrimitiveType.Int16));
		}

		[Test]
		public void CompatibleTv1Tv1()
		{
			Assert.IsTrue(un.AreCompatible(new TypeVariable(1), new TypeVariable(1)));
		}

		[Test]
		public void CompatibleTv1Tv2()
		{
			Assert.IsFalse(un.AreCompatible(new TypeVariable(1), new TypeVariable(2)));
		}

		[Test]
		public void CompatiblePointers()
		{
			TypeVariable tv1 = new TypeVariable(1);
			PointerType p1 = new PointerType(tv1, 32);
			PointerType p2 = new PointerType(tv1, 32);
			Assert.IsTrue(un.AreCompatible(p1, p2));
		}

		[Test]
		public void IncompatiblePointers()
		{
			TypeVariable tv1 = new TypeVariable(1);
			TypeVariable tv2 = new TypeVariable(2);
			Assert.IsFalse(un.AreCompatible(new PointerType(tv1, 32), new PointerType(tv2, 32)));
		}

		[Test]
		public void CompatibleArrays()
		{
			ArrayType a1 = new ArrayType(new StructureType(null, 4), 0);
			ArrayType a2 = new ArrayType(new StructureType(null, 4), 0);
			Assert.IsTrue(un.AreCompatible(a1, a2));
		}

		[Test]
		public void CompatibleFunctions()
		{
			FunctionType f1 = FunctionType.Action(new Identifier("", PrimitiveType.Int16, null));
			FunctionType f2 = FunctionType.Action(new Identifier("", PrimitiveType.Int32, null));
			Assert.IsTrue(un.AreCompatible(f1, f2));
		}

		[Test]
		public void CompatibleMemberPointers()
		{
			MemberPointer mp1 = new MemberPointer(new TypeVariable(1), PrimitiveType.Word16, 0);
			MemberPointer mp2 = new MemberPointer(new TypeVariable(1), PrimitiveType.Word16, 0);
			Assert.IsTrue(un.AreCompatible(mp1, mp2));
		}

        [Test]
        public void CompatiblePtrToArray()
        {
            var eq = new EquivalenceClass(new TypeVariable(3));
            var a = new ArrayType(eq, 0);
            var p1 = new PointerType(eq, 32);
            var p2 = new PointerType(a, 32);
            Assert.IsTrue(un.AreCompatible(p1, p2));
        }

        [Test]
        public void CompatiblePtrToCode()
        {
            var code = new CodeType();
            var p1 = new PointerType(code, 32);
            var p2 = new PointerType(code, 32);
            Assert.IsTrue(un.AreCompatible(p1, p2));
        }

        [Test]
        public void CompatibleTypeReference()
        {
            var t1 = new TypeReference("CHAR", PrimitiveType.Char);
            var t2 = PrimitiveType.Char;
            Assert.IsTrue(un.AreCompatible(t1, t2));
        }

        [Test]
        public void UnifyTypeReferences()
        {
            var t1 = new TypeReference("CHAR", PrimitiveType.Char);
            var t2 = PrimitiveType.Char;
            Assert.AreEqual("CHAR", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void UnifyDoubleWithFieldAt0OffsetOfTypeReferenceToStruct()
        {
            var t1 = new TypeReference("STR", new StructureType
            {
                Fields = { { 0, PrimitiveType.Real64 } }
            });
            var t2 = PrimitiveType.Real64;
            Assert.AreEqual("STR", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_AreUnknownCompatible()
        {
            var t1 = new StructureType("FOO", 3);
            var t2 = new UnknownType();
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("(struct \"FOO\" 0003)", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_MemberPointer()
        {
            var t1 = PrimitiveType.Create(Domain.Offset, 16);
            var t2 = new MemberPointer(
                new PointerType(new StructureType { IsSegment = true }, 16),
                PrimitiveType.Word16,
                16);
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("(memptr (ptr16 (segment)) word16)", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_CodeFn()
        {
            var t1 = new PointerType(new CodeType(), 32);
            var t2 = new PointerType(new FunctionType(
                    [ Id("r1", 1), Id("r2", 2) ],
                    [ Id("r0", 0)]),
                32);
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("(ptr32 (fn word32 (word32, word32)))", un.Unify(t1, t2).ToString());
        }

        [Test(Description = "This happens when dealing with fs:[xxxxxxxx] on Win32")]
        public void Unify_MemberPointer_Word32()
        {
            var t1 = PrimitiveType.Word32;
            var t2 = new MemberPointer(
                new PointerType(new StructureType { IsSegment = true }, 16),
                PrimitiveType.Int32,
                32);
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("(memptr (ptr16 (segment)) int32)", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_Ptr32_up32()
        {
            var t1 = PrimitiveType.Create(Domain.Pointer | Domain.UnsignedInt, 32);
            var t2 = new PointerType(PrimitiveType.Int32, 32);
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("(ptr32 int32)", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_Unknowns_ZeroSized()
        {
            var t1 = new UnknownType();
            var t2 = new UnknownType();
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("<unknown>", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_Unknowns_One_Sized1()
        {
            var t1 = new UnknownType();
            var t2 = new UnknownType(4);
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("<unknown32>", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_Unknowns_One_Sized2()
        {
            var t1 = new UnknownType(4);
            var t2 = new UnknownType();
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("<unknown32>", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_Unknowns_SameSized()
        {
            var t1 = new UnknownType(4);
            var t2 = new UnknownType(4);
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("<unknown32>", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_Unknowns_DifferentSized()
        {
            var t1 = new UnknownType(4);
            var t2 = new UnknownType(8);
            Assert.IsFalse(un.AreCompatible(t1, t2));
            Assert.AreEqual("(union (<unknown32> u0) (<unknown64> u1))", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_Array_Bitvector()
        {
            var t1 = PrimitiveType.Word128;
            var t2 = new ArrayType(PrimitiveType.Word32, 4);
            Assert.IsTrue(un.AreCompatible(t1, t2));
            Assert.AreEqual("(arr word32 4)", un.Unify(t1, t2).ToString());
        }

        [Test]
        public void Unify_Regression1()
        {
            var t1 = PrimitiveType.Create(Domain.Integer | Domain.Real | Domain.Pointer, 32);
            var t2 = PrimitiveType.SegPtr32;
        }

        [Test]
        public void Unify_Array_With_FlexibleStructContainingSameStrideArray()
        {
            var arr = new ArrayType(PrimitiveType.Word32, 0);
            var str = new StructureType
            {
                Fields = { { 0, new ArrayType(PrimitiveType.Int32, 0) } }
            };
            Assert.AreEqual("(struct (0 (arr int32) a0000))", un.Unify(arr, str).ToString());
            Assert.AreEqual("(struct (0 (arr int32) a0000))", un.Unify(str, arr).ToString());
        }

        [Test]
        public void Unify_TypeVariableArray_With_FlexibleStructContainingArray()
        {
            var store = new TypeStore();
            var dbu = new DataTypeBuilderUnifier(factory, store);

            var tvElem1 = store.CreateTypeVariable(factory);
            var dtElem1 = new StructureType(null, 4) { Fields = { { 0, PrimitiveType.Word32 } } };
            tvElem1.DataType = tvElem1.OriginalDataType = dtElem1;
            tvElem1.Class.DataType = dtElem1;

            var tvArr1 = store.CreateTypeVariable(factory);
            var dtArr1 = new ArrayType(tvElem1, 0);
            tvArr1.DataType = tvArr1.OriginalDataType = dtArr1;
            tvArr1.Class.DataType = dtArr1;

            var tvElem2 = store.CreateTypeVariable(factory);
            var dtElem2 = new StructureType(null, 4) { Fields = { { 0, PrimitiveType.UInt32 } } };
            tvElem2.DataType = tvElem2.OriginalDataType = dtElem2;
            tvElem2.Class.DataType = dtElem2;

            var tvArr2 = store.CreateTypeVariable(factory);
            var dtArr2 = new ArrayType(tvElem2, 0);
            tvArr2.DataType = tvArr2.OriginalDataType = dtArr2;
            tvArr2.Class.DataType = dtArr2;

            var str = new StructureType { Fields = { { 0, tvArr2 } } };

            var dt = dbu.Unify(tvArr1, str);
            Assert.AreEqual("(struct (0 (arr T_1) a0000))", dt.ToString());
            Assert.AreSame(tvElem1, dtArr1.ElementType, "Should not mutate original ArrayType in place");
            Assert.AreSame(tvElem1.Class, tvElem2.Class);
            Assert.AreEqual("(struct 0004 (0 uint32 dw0000))", tvElem1.Class.DataType.ToString());
        }

        [Test]
        public void Unify_Array_With_FlexibleStructContainingArrayAndExtraField()
        {
            var arr = new ArrayType(PrimitiveType.Word32, 0);
            var str = new StructureType
            {
                Fields =
                {
                    { -4, PrimitiveType.Word32 },
                    { 0, new ArrayType(PrimitiveType.Int32, 0) }
                }
            };
            Assert.AreEqual(
                "(struct (-4 word32 dwFFFC) (0 (arr int32) a0000))",
                un.Unify(arr, str).ToString());
            Assert.AreEqual(
                "(struct (-4 word32 dwFFFC) (0 (arr int32) a0000))",
                un.Unify(str, arr).ToString());
        }

        [Test]
        public void Unify_Array_With_FlexibleStructContainingSmallerNestedArray()
        {
            var arr = new ArrayType(new StructureType(null, 16), 0);
            var strBounded = new StructureType
            {
                Fields = { { 0, new ArrayType(PrimitiveType.Word32, 4) } }
            };
            Assert.AreEqual(
                "(arr (struct 0010 (0 (arr word32 4) a0000)))",
                un.Unify(arr, strBounded).ToString());

            var arr2 = new ArrayType(new StructureType(null, 16), 0);
            var strUnbounded = new StructureType
            {
                Fields = { { 0, new ArrayType(PrimitiveType.Word32, 0) } }
            };
            Assert.AreEqual(
                "(arr (struct 0010 (0 (arr word32) a0000)))",
                un.Unify(arr2, strUnbounded).ToString());
        }

        [Test]
        public void Unify_Array_With_FlexibleStructContainingLargerStrideArray()
        {
            var arr = new ArrayType(PrimitiveType.Byte, 0);
            var str = new StructureType
            {
                Fields = { { 0, new ArrayType(PrimitiveType.Word32, 0) } }
            };
            Assert.AreEqual(
                "(struct (0 (union ((arr byte) u0) ((arr word32) u1)) u0000))",
                un.Unify(arr, str).ToString());
        }

        [Test]
        public void Unify_TypeVariableArray_With_FlexibleStructDoesNotMutateArray()
        {
            var store = new TypeStore();
            var dbu = new DataTypeBuilderUnifier(factory, store);

            var tvElem = store.CreateTypeVariable(factory);
            var dtElem = PrimitiveType.Word32;
            tvElem.DataType = tvElem.OriginalDataType = dtElem;
            tvElem.Class.DataType = dtElem;

            var tvArr = store.CreateTypeVariable(factory);
            var dtArr = new ArrayType(tvElem, 0);
            tvArr.DataType = tvArr.OriginalDataType = dtArr;
            tvArr.Class.DataType = dtArr;

            var str = new StructureType { Fields = { { 0, PrimitiveType.Int32 } } };

            var dt = dbu.Unify(tvArr, str);
            Assert.AreEqual("(struct (0 (arr int32) a0000))", dt.ToString());
            Assert.AreSame(tvElem, dtArr.ElementType, "Should not mutate resolved ArrayType in place");
        }
    }
}
